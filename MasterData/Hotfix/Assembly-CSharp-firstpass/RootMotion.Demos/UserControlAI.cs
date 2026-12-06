using UnityEngine;

namespace RootMotion.Demos;

public class UserControlAI : UserControlThirdPerson
{
	public Transform moveTarget;

	public float stoppingDistance = 0.5f;

	public float stoppingThreshold = 1.5f;

	public Navigator navigator;

	protected override void Start()
	{
		base.Start();
		navigator.DIJEBFFMCGA(transform);
	}

	protected override void Update()
	{
		float num = (walkByDefault ? 0.5f : 1f);
		if (navigator.activeTargetSeeking)
		{
			navigator.Update(moveTarget.position);
			state.ONJABLODIBF = navigator.normalizedDeltaPosition * num;
			return;
		}
		Vector3 tangent = moveTarget.position - transform.position;
		float magnitude = tangent.magnitude;
		Vector3 normal = transform.up;
		Vector3.OrthoNormalize(ref normal, ref tangent);
		float num2 = ((state.ONJABLODIBF != Vector3.zero) ? stoppingDistance : (stoppingDistance * stoppingThreshold));
		state.ONJABLODIBF = ((magnitude > num2) ? (tangent * num) : Vector3.zero);
		state.GOPFBEDLKJI = moveTarget.position;
	}

	private void OnDrawGizmos()
	{
		if (navigator.activeTargetSeeking)
		{
			navigator.EHFLFMAAHCL();
		}
	}
}
