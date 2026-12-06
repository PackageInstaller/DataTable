using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class OffsetEffector : OffsetModifier
{
	[Serializable]
	public class EffectorLink
	{
		public FullBodyBipedEffector effectorType;

		public float weightMultiplier = 1f;

		[HideInInspector]
		public Vector3 localPosition;
	}

	public EffectorLink[] effectorLinks;

	protected override void Start()
	{
		base.Start();
		EffectorLink[] array = effectorLinks;
		foreach (EffectorLink effectorLink in array)
		{
			effectorLink.localPosition = transform.InverseTransformPoint(ik.solver.MFLOGMKLINF(effectorLink.effectorType).bone.position);
			if (effectorLink.effectorType == FullBodyBipedEffector.Body)
			{
				ik.solver.bodyEffector.effectChildNodes = false;
			}
		}
	}

	protected override void KHGICOIJGPG()
	{
		EffectorLink[] array = effectorLinks;
		foreach (EffectorLink effectorLink in array)
		{
			Vector3 vector = transform.TransformPoint(effectorLink.localPosition);
			ik.solver.MFLOGMKLINF(effectorLink.effectorType).positionOffset += (vector - (ik.solver.MFLOGMKLINF(effectorLink.effectorType).bone.position + ik.solver.MFLOGMKLINF(effectorLink.effectorType).positionOffset)) * weight * effectorLink.weightMultiplier;
		}
	}
}
