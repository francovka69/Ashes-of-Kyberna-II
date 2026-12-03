using System.Collections.Generic;
using UnityEngine;

public class SandevistanTrail : MonoBehaviour
{
    public SpriteRenderer source;          // auto-found if empty
    public Material ghostMaterial;         // optional, assign an unlit sprite material
    public float minDistance = 0.25f;      // distance between ghosts
    public float lifetime = 0.45f;
    public Color color = new Color(0.25f, 0.75f, 1f, 0.7f);

    class Ghost { public SpriteRenderer sr; public float age; }

    Sandevistan sand;
    readonly List<Ghost> ghosts = new List<Ghost>();
    Vector3 lastSpawnPos;

    void Awake()
    {
        sand = GetComponent<Sandevistan>();
        if (source == null) source = GetComponentInChildren<SpriteRenderer>();
    }

    void Start()
    {
        if (source != null) lastSpawnPos = source.transform.position;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;

        if (sand != null && source != null && sand.IsActive &&
            (source.transform.position - lastSpawnPos).sqrMagnitude >= minDistance * minDistance)
        {
            Spawn();
            lastSpawnPos = source.transform.position;
        }

        for (int i = ghosts.Count - 1; i >= 0; i--)
        {
            Ghost g = ghosts[i];
            g.age += dt;
            float k = g.age / lifetime;

            if (k >= 1f)
            {
                Destroy(g.sr.gameObject);
                ghosts.RemoveAt(i);
                continue;
            }

            Color c = color;
            c.a = color.a * (1f - k);
            g.sr.color = c;
        }
    }

    void Spawn()
    {
        var go = new GameObject("Ghost");
        go.transform.SetPositionAndRotation(source.transform.position, source.transform.rotation);
        go.transform.localScale = source.transform.lossyScale;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = source.sprite;
        sr.flipX = source.flipX;
        sr.flipY = source.flipY;
        sr.sortingLayerID = source.sortingLayerID;
        sr.sortingOrder = source.sortingOrder - 1;
        sr.color = color;
        if (ghostMaterial != null) sr.sharedMaterial = ghostMaterial;

        ghosts.Add(new Ghost { sr = sr });
    }
}