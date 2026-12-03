Shader "Hidden/SandevistanFullscreen"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        ZWrite Off Cull Off ZTest Always

        Pass
        {
            Name "Sandevistan"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            // Set globally by Sandevistan.cs
            float _SandIntensity;
            float _SandFlash;
            float _SandTime;

            // Tweak the look here
            static const float INNER_RADIUS = 0.20; // sharp center (0.5 = screen edge)
            static const float OUTER_RADIUS = 0.62; // fully distorted from here out
            static const float WARP_AMOUNT  = 0.012;
            static const float BLUR_AMOUNT  = 0.06;
            static const float CHROMA       = 0.6;

            float3 SampleScene(float2 uv)
            {
                return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;

                float I = saturate(_SandIntensity);
                float F = saturate(_SandFlash);

                if (I < 0.001 && F < 0.001)
                    return float4(SampleScene(uv), 1);

                float t = _SandTime;
                float aspect = _ScreenParams.x / _ScreenParams.y;

                // Activation zoom punch
                uv = 0.5 + (uv - 0.5) * (1.0 - F * 0.06);

                float2 radial = uv - 0.5;
                float2 p = radial * float2(aspect, 1.0);
                float r = length(p);
                float ang = atan2(p.y, p.x);

                // Wobbly, circle-ish sharp zone
                float wobble = 0.025 * sin(ang * 3.0 + t * 1.3)
                             + 0.015 * sin(ang * 5.0 - t * 2.1);
                float edge = smoothstep(INNER_RADIUS + wobble, OUTER_RADIUS + wobble, r);

                float strength = edge * I;
                strength = saturate(strength + F * smoothstep(0.05, 0.4, r));

                // Moving wavy distortion at the edges
                float2 warp;
                warp.x = sin(uv.y * 22.0 + t * 3.1) + 0.5 * sin(uv.y * 47.0 - t * 6.3);
                warp.y = cos(uv.x * 19.0 - t * 2.7) + 0.5 * sin(uv.x * 41.0 + t * 5.7);
                uv += warp * WARP_AMOUNT * strength;

                // Radial blur + chromatic aberration (zero in the center)
                float2 rdir = radial / max(length(radial), 1e-4);
                float blur = BLUR_AMOUNT * strength;
                float ca = CHROMA * strength;

                float3 col = 0;
                const int N = 8;
                [unroll]
                for (int i = 0; i < N; i++)
                {
                    float k = (float)i / (N - 1);
                    float2 o = rdir * blur * k;
                    col.r += SampleScene(uv - o * (1.0 + ca)).r;
                    col.g += SampleScene(uv - o).g;
                    col.b += SampleScene(uv - o * (1.0 - ca)).b;
                }
                col /= N;

                // Light sensitivity: highlights overexpose and glow cyan
                float lum = dot(col, float3(0.299, 0.587, 0.114));
                float hi = smoothstep(0.55, 1.0, lum);
                col += col * hi * 1.2 * I;
                col += float3(0.25, 0.7, 1.0) * hi * 0.35 * I;

                // Blue grade, stronger at the edges, plus edge darkening
                float gray = dot(col, float3(0.299, 0.587, 0.114));
                col = lerp(col, gray * float3(0.35, 0.65, 1.15) * 1.4, 0.45 * I);
                col = lerp(col, col * float3(0.4, 0.7, 1.3), strength * 0.6);
                col *= 1.0 - strength * 0.55;

                // Activation flash
                col = lerp(col, float3(0.8, 0.95, 1.0), F * 0.85);

                return float4(col, 1);
            }
            ENDHLSL
        }
    }
}