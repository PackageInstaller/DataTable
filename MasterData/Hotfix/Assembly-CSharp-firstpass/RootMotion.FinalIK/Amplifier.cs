using System;
using UnityEngine;

namespace RootMotion.FinalIK;

public class Amplifier : OffsetModifier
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

		[Tooltip("The Transform that's motion we are reading.")]
		public Transform transform;

		[Tooltip("Amplify the 'transform's' position relative to this Transform.")]
		public Transform relativeTo;

		[Tooltip("Linking the body to effectors. One Body can be used to offset more than one effector.")]
		public EffectorLink[] effectorLinks;

		[Tooltip("Amplification magnitude along the up axis of the character.")]
		public float verticalWeight = 1f;

		[Tooltip("Amplification magnitude along the horizontal axes of the character.")]
		public float horizontalWeight = 1f;

		[Tooltip("Speed of the amplifier. 0 means instant.")]
		public float speed = 3f;

		private Vector3 lastRelativePos;

		private Vector3 smoothDelta;

		private bool firstUpdate;

		private static Vector3 FBAEBGJNMOO(Vector3 GFJLEDIDCNG, Vector3 AOFBMHNMJHP)
		{
			GFJLEDIDCNG.x *= AOFBMHNMJHP.x;
			GFJLEDIDCNG.y *= AOFBMHNMJHP.y;
			GFJLEDIDCNG.z *= AOFBMHNMJHP.z;
			return GFJLEDIDCNG;
		}

		public void Update(IKSolverFullBodyBiped NJJAAKBPFPF, float IEPEBCKJHKF, float PHLIBECGKMO)
		{
			if (!(transform == null) && !(relativeTo == null))
			{
				Vector3 vector = relativeTo.InverseTransformDirection(transform.position - relativeTo.position);
				if (firstUpdate)
				{
					lastRelativePos = vector;
					firstUpdate = false;
				}
				Vector3 vector2 = (vector - lastRelativePos) / PHLIBECGKMO;
				smoothDelta = ((speed <= 0f) ? vector2 : Vector3.Lerp(smoothDelta, vector2, PHLIBECGKMO * speed));
				Vector3 nECKPKCEBJM = relativeTo.TransformDirection(smoothDelta);
				Vector3 vector3 = GABLKEBLHNF.KGPBPOKPDNF(nECKPKCEBJM, NJJAAKBPFPF.PJAAFIACCHN().up, verticalWeight) + GABLKEBLHNF.LJFPOOKIIOM(nECKPKCEBJM, NJJAAKBPFPF.PJAAFIACCHN().up, horizontalWeight);
				for (int i = 0; i < effectorLinks.Length; i++)
				{
					NJJAAKBPFPF.MFLOGMKLINF(effectorLinks[i].effector).positionOffset += vector3 * IEPEBCKJHKF * effectorLinks[i].weight;
				}
				lastRelativePos = vector;
			}
		}
	}

	[Tooltip("The amplified bodies.")]
	public Body[] bodies;

	protected override void KHGICOIJGPG()
	{
		if (!ik.fixTransforms)
		{
			if (!FBGGNGGLJNB.CLKMPNNGKDJ)
			{
				FBGGNGGLJNB.CMHFCBLMKEL("Amplifier needs the Fix Transforms option of the FBBIK to be set to true. Otherwise it might amplify to infinity, should the animator of the character stop because of culling.", transform);
			}
			return;
		}
		Body[] array = bodies;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Update(ik.solver, weight, PHLIBECGKMO);
		}
	}
}
