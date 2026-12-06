using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class SimpleAimingSystem : MonoBehaviour
{
	[Tooltip("AimPoser is a tool that returns an animation name based on direction.")]
	public AimPoser aimPoser;

	[Tooltip("Reference to the AimIK component.")]
	public AimIK aim;

	[Tooltip("Reference to the LookAt component (only used for the head in this instance).")]
	public LookAtIK lookAt;

	[Tooltip("Reference to the Animator component.")]
	public Animator animator;

	[Tooltip("Time of cross-fading from pose to pose.")]
	public float crossfadeTime = 0.2f;

	[Tooltip("Will keep the aim target at a distance.")]
	public float minAimDistance = 0.5f;

	private AimPoser.Pose JNFDOHGALNI;

	private AimPoser.Pose MOJAKPKLLIJ;

	private void LateUpdate()
	{
		if (aim.solver.target == null)
		{
			Debug.LogWarning("AimIK and LookAtIK need to have their 'Target' value assigned.", transform);
		}
		DCBEAOKJBOP();
		aim.solver.Update();
		if (lookAt != null)
		{
			lookAt.solver.Update();
		}
	}

	private void IMOKPOPCCNO(string DCNCKLOKFJM, float IEELGIJIDAL)
	{
		float value = Mathf.MoveTowards(animator.GetFloat(DCNCKLOKFJM), IEELGIJIDAL, Time.deltaTime * (1f / crossfadeTime));
		animator.SetFloat(DCNCKLOKFJM, value);
	}

	private void Start()
	{
		aim.enabled = false;
		lookAt.enabled = false;
	}

	private void PGDGCEMMHNK()
	{
		Vector3 position = aim.solver.bones[0].transform.position;
		Vector3 vector = aim.solver.target.position - position;
		vector = vector.normalized * Mathf.Max(vector.magnitude, minAimDistance);
		aim.solver.target.position = position + vector;
	}

	private void DCBEAOKJBOP()
	{
		PGDGCEMMHNK();
		Vector3 direction = aim.solver.target.position - aim.solver.bones[0].transform.position;
		Vector3 oPEOLLLGCAL = transform.InverseTransformDirection(direction);
		JNFDOHGALNI = aimPoser.JLFEJCKPBAK(oPEOLLLGCAL);
		if (JNFDOHGALNI != MOJAKPKLLIJ)
		{
			aimPoser.MKHNAILOMPB(JNFDOHGALNI);
			MOJAKPKLLIJ = JNFDOHGALNI;
		}
		AimPoser.Pose[] poses = aimPoser.poses;
		foreach (AimPoser.Pose pose in poses)
		{
			if (pose == JNFDOHGALNI)
			{
				IMOKPOPCCNO(pose.name, 1f);
			}
			else
			{
				IMOKPOPCCNO(pose.name, 0f);
			}
		}
	}
}
