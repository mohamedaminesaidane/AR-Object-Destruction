using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Aegis.GrenadeSystem.HiEx
{
    public class HiExGrenade : MonoBehaviour
    {
        // Explosion effects
        [Header("Explosion Effects")]
        [SerializeField] GameObject explosionEffectPrefab;
        [SerializeField] Vector3 explosionParticleOffset = new Vector3(0, 1, 0);


        //explosion settings
        [Header("Explosion Settings")]
        [SerializeField] float explosionDelay = 3f;
        [SerializeField] float explosionForce = 1000f;
        [SerializeField] float explosionForceRadius = 5f;

        // Damage settings
        [Header("Damage Settings")]
        [SerializeField] float closeRadius = 1f;
        [SerializeField] float nearRadius = 5f;
        [SerializeField] float farRadius = 7f;

        [SerializeField] float closeDam = 10f;
        [SerializeField] float nearDam = 5f;
        [SerializeField] float farDam = 1f;


        // Audio effects
        [Header("Audio Effects")]
        [SerializeReference] GameObject audioSourcePrefab;
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip impact;
        [SerializeField] AudioClip[] explosionSounds;

        // internal variables
        float countdown;
        bool hasexploded = false;
        
        // Scoring
        [Header("Scoring")]
        [SerializeField] float scoreDelay = 1f;
        [SerializeField] float displacementMultiplier = 10f;

        private void Awake()
        {
            audioSource = gameObject.GetComponent<AudioSource>();
        }


        private void Start()
        {
            // set the timer
            countdown = explosionDelay;
        }

        private void Update()
        {
            // if the grenade hasn't exploded, reduce the timer
            if (!hasexploded)
            {
                countdown -= Time.deltaTime;
                if (countdown <= 0)
                {
                    Explode();
                    hasexploded = true;
                }
            }


        }


        //explode function - what happens when the timer reaches 0
        void Explode()
        {
            float multiplier = UIButtonHandler.ExplosionMultiplier;

            // Track objects for scoring before explosion
            List<TrackableObject> trackedObjects = StartTrackingObjects(multiplier);

            // instantiate explosion effect at this game object with scale based on multiplier
            GameObject explosionEffect = Instantiate(explosionEffectPrefab, transform.position + explosionParticleOffset, Quaternion.identity);
            explosionEffect.transform.localScale = Vector3.one * multiplier;

            Destroy(explosionEffect, 1.9f);

            PlaySoundAtPosition();

            ApplyExplosiveForce(multiplier);

            ApplyDamage(multiplier);

            // Calculate score after physics settles, then destroy
            StartCoroutine(CalculateScoreAndDestroy(trackedObjects, multiplier));
        }

        List<TrackableObject> StartTrackingObjects(float multiplier)
        {
            List<TrackableObject> tracked = new List<TrackableObject>();
            float searchRadius = explosionForceRadius * multiplier * 2f;
            
            Collider[] colliders = Physics.OverlapSphere(transform.position, searchRadius);
            Debug.Log($"[Grenade] Found {colliders.Length} colliders in radius {searchRadius}");
            
            foreach (Collider col in colliders)
            {
                Debug.Log($"[Grenade] Checking collider: {col.gameObject.name}");
                
                // Check on self
                TrackableObject trackable = col.GetComponent<TrackableObject>();
                
                // Check in parent hierarchy (upwards search)
                if (trackable == null)
                    trackable = col.GetComponentInParent<TrackableObject>();
                
                // Check in children hierarchy (downwards search)
                if (trackable == null)
                    trackable = col.GetComponentInChildren<TrackableObject>();
                
                if (trackable != null)
                {
                    // Avoid tracking same object twice
                    if (!tracked.Contains(trackable))
                    {
                        trackable.StartTracking();
                        tracked.Add(trackable);
                        Debug.Log($"[Grenade] ✓ Tracking: {trackable.gameObject.name} (found on {col.gameObject.name})");
                    }
                }
                else
                {
                    Debug.Log($"[Grenade] ✗ No TrackableObject on: {col.gameObject.name} or its parents/children");
                }
            }
            
            Debug.Log($"[Grenade] Total trackable objects: {tracked.Count}");
            return tracked;
        }

        IEnumerator CalculateScoreAndDestroy(List<TrackableObject> trackedObjects, float multiplier)
        {
            yield return new WaitForSeconds(scoreDelay);
            
            float totalDisplacement = 0f;
            foreach (TrackableObject trackable in trackedObjects)
            {
                if (trackable != null)
                {
                    float displacement = trackable.GetDisplacement();
                    float weightedDisplacement = displacement * trackable.ScoreWeight;
                    totalDisplacement += weightedDisplacement;
                    Debug.Log($"[Grenade] Object {trackable.gameObject.name} moved {displacement:F2}m (weight: {trackable.ScoreWeight})");
                    trackable.StopTracking();
                }
            }
            
            // Score formula: explosion multiplier * total displacement * displacement multiplier
            float score = multiplier * totalDisplacement * displacementMultiplier;
            Debug.Log($"[Grenade] Calculated score: {score:F0} (multiplier: {multiplier}, displacement: {totalDisplacement:F2})");
            
            if (ScoreManager.Instance != null)
            {
                if (score > 0)
                {
                    ScoreManager.Instance.AddScore(score);
                    Debug.Log($"[Grenade] Added {score:F0} points to score!");
                }
                else
                {
                    Debug.Log($"[Grenade] Score was 0, nothing added");
                }
            }
            else
            {
                Debug.LogError("[Grenade] ScoreManager.Instance is NULL!");
            }
            
            // Now destroy the grenade after scoring
            Destroy(gameObject);
        }


        //Function to apply damage to the player or to enemies
        void ApplyDamage(float multiplier)
        {
            //There are three radii to apply damage;
            //If a player or enemy is close, near or far from the explosion
            //Damage will be applied to a greater degree the closer the damaged entity is to the blast
            //Adjust the damage output and distance/reach of each radii in the DAMAGE settings above

            float scaledCloseRadius = closeRadius * multiplier;
            float scaledNearRadius = nearRadius * multiplier;
            float scaledFarRadius = farRadius * multiplier;

            //close  objects
            Collider[] closecolliders = Physics.OverlapSphere(transform.position, scaledCloseRadius);

            //near objects
            Collider[] nearbycolliders = Physics.OverlapSphere(transform.position, scaledNearRadius);

            //far objects
            Collider[] farcolliders = Physics.OverlapSphere(transform.position, scaledFarRadius);

            foreach (Collider closeobject in closecolliders)
            {

                //if an Enemy or player is nearby the explosion, apply damage
                if (closeobject.tag == "Player" || closeobject.tag == "Enemy")
                {

                    DamageHandler healthobject = closeobject.GetComponent<DamageHandler>();

                    if (healthobject)
                    {
                        healthobject.ApplyDamage(closeDam);
                    }
                }

            }

            foreach (Collider nearbyobject in nearbycolliders)
            {

                //if an Enemy or player is nearby the explosion, apply damage
                if (nearbyobject.tag == "Player" || nearbyobject.tag == "Enemy")
                {
                    DamageHandler healthobject = nearbyobject.GetComponent<DamageHandler>();

                    if (healthobject)
                    {
                        healthobject.ApplyDamage(nearDam);
                    }
                }



            }

            foreach (Collider farobject in farcolliders)
            {

                //if an Enemy or player is nearby the explosion, apply damage
                if (farobject.tag == "Player" || farobject.tag == "Enemy")
                {
                    DamageHandler healthobject = farobject.GetComponent<DamageHandler>();

                    if (healthobject)
                    {
                        healthobject.ApplyDamage(farDam);
                    }
                }

            }
        }


        //Function to apply physics explosive force to objects near the explosion
        void ApplyExplosiveForce(float multiplier)
        {
            float scaledForce = explosionForce * multiplier;
            float scaledRadius = explosionForceRadius * multiplier;

            //Create a list of all colliders of objects within the radius of the explosion force
            Collider[] colliders = Physics.OverlapSphere(transform.position, scaledRadius);

            //for every collider collected, apply an explosive force originating from the position of the explosion
            foreach (Collider nearbyobject in colliders)
            {
                Rigidbody rb = nearbyobject.GetComponent<Rigidbody>();

                if (rb != null)
                {
                    rb.AddExplosionForce(scaledForce, transform.position, scaledRadius);
                }
            }
        }

        //Function to play explosion sound effect by instantiating a new object to play that sound at the explosion
        void PlaySoundAtPosition()
        {
            GameObject audiosourceObject = Instantiate(audioSourcePrefab, transform.position, Quaternion.identity);

            int rand = Random.Range(0, explosionSounds.Length);

            AudioSource instantiatedAudioSource = audiosourceObject.GetComponent<AudioSource>();

            instantiatedAudioSource.spatialBlend = 1;
            instantiatedAudioSource.clip = explosionSounds[rand];
            instantiatedAudioSource.Play();

            Destroy(audiosourceObject, instantiatedAudioSource.clip.length);


        }

        //Function to play an impact sound effect if the thrown grenade hits something, but has not exploded yet
        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.tag != "Player")
            {
                audioSource.clip = impact;

                audioSource.spatialBlend = 1;

                audioSource.Play();
            }

        }

    }

}
