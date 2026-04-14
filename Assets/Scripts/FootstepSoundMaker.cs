using UnityEngine;

public class FootstepSoundMaker : MonoBehaviour
{


    public ParticleSystem stepParticles; // <- this is set in the inspector.
    public int particleAmount;
    public AudioClip footstepNoise;




    void Update()
    {

            if (stepParticles.particleCount > particleAmount) // This plays a sound whenver a new particle is spawned from the particle system
            {

                GetComponent<AudioSource>().pitch = Random.Range(0.8f, 1.1f);
                GetComponent<AudioSource>().PlayOneShot(footstepNoise);
            }
            particleAmount = stepParticles.particleCount;
        
        


    }

}
