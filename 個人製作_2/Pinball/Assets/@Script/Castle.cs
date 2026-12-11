using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CastleEntrance : MonoBehaviour
{
    [SerializeField] private Transform exitPoint;
    [SerializeField] private float holdTime = 1.0f;
    [SerializeField] private Vector3 ejectVelocity = new Vector3();
    [SerializeField] private string ballTag = "Ball";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(ballTag)) return;
        var rb = other.attachedRigidbody;
        if (rb == null) return;
        StartCoroutine(Warp(rb));
    }

    private IEnumerator Warp(Rigidbody rb)
    {
        var hiddenRenderers = new List<Renderer>();
        var hiddenLights = new List<Light>();

        // ‰B‚·
        foreach (var r in rb.GetComponentsInChildren<Renderer>(true))
        {
            if (r.enabled)
            {
                r.enabled = false;
                hiddenRenderers.Add(r);
            }
        }
        foreach (var l in rb.GetComponentsInChildren<Light>(true))
        {
            if (l.enabled)
            {
                l.enabled = false; hiddenLights.Add(l);
            }
        }

        // ’âŽ~
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        yield return new WaitForSeconds(holdTime);

        // ˆÚ“® + •œ‹A
        rb.position = exitPoint.position;
        rb.transform.position = exitPoint.position;
        foreach (var r in hiddenRenderers) if (r) r.enabled = true;
        foreach (var l in hiddenLights) if (l) l.enabled = true;
        rb.isKinematic = false;
        rb.linearVelocity = exitPoint.TransformDirection(ejectVelocity);
    }
}