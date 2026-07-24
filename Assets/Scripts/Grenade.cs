using UnityEngine;

public class Grenade : MonoBehaviour
{
    public GameObject explosionPrefab;
    public AudioClip explosionSound;
    public float baseExplosionRadius = 3f;
    public float baseExplosionForce = 500f;

    private bool hasExploded = false;

    private void OnCollisionEnter(Collision collision)
    {
        Explode();
    }

    void Explode()
    {
        if (hasExploded) return;
        hasExploded = true;

        float multiplier = UIButtonHandler.ExplosionMultiplier;
        float radius = baseExplosionRadius * multiplier;
        float force = baseExplosionForce * multiplier;

        // Spawn VFX with scale based on multiplier
        GameObject vfx = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        vfx.transform.localScale = Vector3.one * multiplier;

        // Apply explosive force to nearby objects
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius);
        foreach (Collider hit in colliders)
        {
            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddExplosionForce(force, transform.position, radius);
            }
        }

        // Play sound
        AudioSource.PlayClipAtPoint(explosionSound, transform.position);

        // Destroy grenade
        Destroy(gameObject);
    }
}