using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DustTrail : MonoBehaviour
{
    [SerializeField] ParticleSystem dustEffect;

    private const string GROUND_TAG = "Ground";

    void OnCollisionEnter2D(Collision2D other)
    {
        if (!IsGroundSurface(other.gameObject)) return;
        
        ActivateDustParticles();
    }

    void OnCollisionExit2D(Collision2D other)
    {
        if (!IsGroundSurface(other.gameObject)) return;
        
        DeactivateDustParticles();
    }

    private bool IsGroundSurface(GameObject obj)
    {
        return obj.CompareTag(GROUND_TAG);
    }

    private void ActivateDustParticles()
    {
        if (!IsEffectValid()) return;
        
        dustEffect.Play();
    }

    private void DeactivateDustParticles()
    {
        if (!IsEffectValid()) return;
        
        dustEffect.Stop();
    }

    private bool IsEffectValid()
    {
        return dustEffect != null;
    }
}
