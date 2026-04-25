using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public enum ObstacleType
    {
        Destroyable,
        Moving,
        Fake,
        River
    }

    public ObstacleType type;

    private Renderer rend;
    private bool destroyed = false;
    private bool isDangerous = false;

    [Header("Materials")]
    public Material destroyMaterial;
    public Material movingMaterial;
    public Material fakeMaterial;
    public Material riverMaterial;

    [Header("Spikes")]
    public GameObject spikesA;
    public GameObject spikesB;

    void Start()
    {
        rend = GetComponent<Renderer>();
        Collider col = GetComponent<Collider>();

        if (rend != null)
        {
            switch (type)
            {
                case ObstacleType.Destroyable:
                    if (destroyMaterial != null)
                        rend.material = destroyMaterial;
                    break;

                case ObstacleType.Moving:
                    if (movingMaterial != null)
                        rend.material = movingMaterial;
                    break;

                case ObstacleType.Fake:
                    if (fakeMaterial != null)
                        rend.material = fakeMaterial;
                    break;

                case ObstacleType.River:
                    if (riverMaterial != null)
                        rend.material = riverMaterial;
                    break;
            }
        }

        if (type == ObstacleType.Fake)
        {
            isDangerous = Random.value > 0.7f;

            if (col != null)
                col.isTrigger = true;
        }
        else
        {
            if (col != null)
                col.isTrigger = false;
        }

        if (type == ObstacleType.Moving)
        {
            if (spikesA != null) spikesA.SetActive(true);
            if (spikesB != null) spikesB.SetActive(true);
        }
        else
        {
            if (spikesA != null) spikesA.SetActive(false);
            if (spikesB != null) spikesB.SetActive(false);
        }

        if (type == ObstacleType.River)
        {
            transform.position += new Vector3(0, -0.4f, 0);
            transform.localScale = new Vector3(2f, 0.2f, 5f);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (destroyed) return;

        if (type == ObstacleType.Destroyable ||
            type == ObstacleType.Moving ||
            type == ObstacleType.River)
        {
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
                gm.FailGame();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (type == ObstacleType.Fake)
        {
            if (!isDangerous)
                return;

            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
                gm.FailGame();
        }
    }

    public void DestroyObstacle()
    {
        if (type == ObstacleType.Destroyable || type == ObstacleType.Moving)
        {
            destroyed = true;
            StartCoroutine(DestroyEffect());
        }
    }

    System.Collections.IEnumerator DestroyEffect()
    {
        float duration = 0.2f;
        float timer = 0f;

        Vector3 startScale = transform.localScale;
        Vector3 endScale = startScale * 1.5f;

        Color startColor = rend.material.color;

        while (timer < duration)
        {
            float t = timer / duration;

            transform.localScale = Vector3.Lerp(startScale, endScale, t);

            Color c = startColor;
            c.a = Mathf.Lerp(1f, 0f, t);
            rend.material.color = c;

            timer += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }

    public void SetHighlight(bool active)
    {
        if (rend == null) return;

        if (active)
        {
            rend.material.color = Color.yellow;
        }
        else
        {
            ResetMaterial(); 
        }
    }

    void ResetMaterial()
    {
        if (rend == null) return;

        switch (type)
        {
            case ObstacleType.Destroyable:
                if (destroyMaterial != null)
                    rend.material = destroyMaterial;
                break;

            case ObstacleType.Moving:
                if (movingMaterial != null)
                    rend.material = movingMaterial;
                break;

            case ObstacleType.Fake:
                if (fakeMaterial != null)
                    rend.material = fakeMaterial;
                break;

            case ObstacleType.River:
                if (riverMaterial != null)
                    rend.material = riverMaterial;
                break;
        }
    }
    void OnDestroy()
    {
        ObstacleSpawner spawner = FindFirstObjectByType<ObstacleSpawner>();
        if (spawner != null)
        {
            spawner.currentObstacles--;
        }
    }
}