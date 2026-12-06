using System;
using UnityEngine;

namespace RootMotion.FinalIK;

public class Inertia : OffsetModifier
{
	[Serializable]
	public class Body
	{
		[Serializable]
		public class EffectorLink
		{
			[Tooltip("Type of the FBBIK effector to use")]
			public FullBodyBipedEffector effector;

			[Tooltip("Weight of using this effector")]
			public float weight;

			public EffectorLink()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
			}
		}

		[Tooltip("The Transform to follow, can be any bone of the character")]
		public Transform transform;

		[Tooltip("Linking the body to effectors. One Body can be used to offset more than one effector")]
		public EffectorLink[] effectorLinks;

		[Tooltip("The speed to follow the Transform")]
		public float speed = 10f;

		[Tooltip("The acceleration, smaller values means lazyer following")]
		public float acceleration = 3f;

		[Tooltip("Matching target velocity")]
		[Range(0f, 1f)]
		public float matchVelocity;

		[Tooltip("gravity applied to the Body")]
		public float gravity;

		private Vector3 delta;

		private Vector3 lazyPoint;

		private Vector3 direction;

		private Vector3 lastPosition;

		private bool firstUpdate = true;

		public void Update(IKSolverFullBodyBiped NJJAAKBPFPF, float HKBKMKOIBMD, float PHLIBECGKMO)
		{
			if (!(transform == null))
			{
				if (firstUpdate)
				{
					GGMBBFPLMHH();
					firstUpdate = false;
				}
				direction = Vector3.Lerp(direction, (transform.position - lazyPoint) / PHLIBECGKMO * 0.01f, PHLIBECGKMO * acceleration);
				lazyPoint += direction * PHLIBECGKMO * speed;
				delta = transform.position - lastPosition;
				lazyPoint += delta * matchVelocity;
				lazyPoint.y += gravity * PHLIBECGKMO;
				EffectorLink[] array = effectorLinks;
				foreach (EffectorLink effectorLink in array)
				{
					NJJAAKBPFPF.MFLOGMKLINF(effectorLink.effector).positionOffset += (lazyPoint - transform.position) * effectorLink.weight * HKBKMKOIBMD;
				}
				lastPosition = transform.position;
			}
		}

		public void GGMBBFPLMHH()
		{
			if (!(transform == null))
			{
				lazyPoint = transform.position;
				lastPosition = transform.position;
				direction = Vector3.zero;
			}
		}
	}

	[Tooltip("The array of Bodies")]
	public Body[] bodies;

	[Tooltip("The array of OffsetLimits")]
	public OffsetLimits[] limits;

	public void AKJKEBPLEHL()
	{
		BILAIJGNGMJ = Time.time;
		Body[] array = bodies;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].GGMBBFPLMHH();
		}
	}

	protected override void KHGICOIJGPG()
	{
		Body[] array = bodies;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Update(ik.solver, weight, PHLIBECGKMO);
		}
		GCGMOBFPCKD(limits);
	}
}
