using System;
using UnityEngine;

namespace RootMotion.FinalIK;

public class HitReactionVRIK : OffsetModifierVRIK
{
	[Serializable]
	public abstract class Offset
	{
		[Tooltip("Just for visual clarity, not used at all")]
		public string name;

		[Tooltip("Linking this hit point to a collider")]
		public Collider collider;

		[SerializeField]
		[Tooltip("Only used if this hit point gets hit when already processing another hit")]
		private float crossFadeTime = 0.1f;

		private float length;

		private float crossFadeSpeed;

		private float lastTime;

		protected float crossFader { get; private set; }

		protected float timer { get; private set; }

		protected Vector3 force { get; private set; }

		protected Vector3 point { get; private set; }

		public void KHHAIAPMDAF(VRIK PLCPKFDFEGJ, AnimationCurve[] NNOMJOAFNCF, float HKBKMKOIBMD)
		{
			float num = Time.time - lastTime;
			lastTime = Time.time;
			if (!(timer >= length))
			{
				timer = Mathf.Clamp(timer + num, 0f, length);
				if (crossFadeSpeed > 0f)
				{
					crossFader = Mathf.Clamp(crossFader + num * crossFadeSpeed, 0f, 1f);
				}
				else
				{
					crossFader = 1f;
				}
				BFJHKBFAKIE(PLCPKFDFEGJ, NNOMJOAFNCF, HKBKMKOIBMD);
			}
		}

		public void NHMNKCHKFHM(Vector3 KOIOGLNOFPH, AnimationCurve[] NNOMJOAFNCF, Vector3 PLBJLNMMDCI)
		{
			if (length == 0f)
			{
				length = OBLHCKDDDBP(NNOMJOAFNCF);
			}
			if (length <= 0f)
			{
				Debug.LogError("Hit Point WeightCurve length is zero.");
				return;
			}
			if (timer < 1f)
			{
				crossFader = 0f;
			}
			crossFadeSpeed = ((crossFadeTime > 0f) ? (1f / crossFadeTime) : 0f);
			MEHAFPNLHHH();
			timer = 0f;
			force = KOIOGLNOFPH;
			point = PLBJLNMMDCI;
		}

		protected abstract float OBLHCKDDDBP(AnimationCurve[] NNOMJOAFNCF);

		protected abstract void BFJHKBFAKIE(VRIK PLCPKFDFEGJ, AnimationCurve[] NNOMJOAFNCF, float HKBKMKOIBMD);

		protected abstract void MEHAFPNLHHH();
	}

	[Serializable]
	public class PositionOffset : Offset
	{
		[Serializable]
		public class PositionOffsetLink
		{
			[Tooltip("The FBBIK effector type")]
			public IKSolverVR.PositionOffset positionOffset;

			[Tooltip("The weight of this effector (could also be negative)")]
			public float weight;

			private Vector3 lastValue;

			private Vector3 current;

			public PositionOffsetLink()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
			}

			public void MEHAFPNLHHH()
			{
				lastValue = current;
			}

			public void KHHAIAPMDAF(VRIK PLCPKFDFEGJ, Vector3 MKEMAJFGGCH, float ALFFJDKOCMN)
			{
				current = Vector3.Lerp(lastValue, MKEMAJFGGCH * weight, ALFFJDKOCMN);
				PLCPKFDFEGJ.solver.NGJIEFNDJEA(positionOffset, current);
			}
		}

		[Tooltip("Offset magnitude in the direction of the hit force")]
		public int forceDirCurveIndex;

		[Tooltip("Offset magnitude in the direction of character.up")]
		public int upDirCurveIndex = 1;

		[Tooltip("Linking this offset to the VRIK position offsets")]
		public PositionOffsetLink[] offsetLinks;

		protected override void MEHAFPNLHHH()
		{
			PositionOffsetLink[] array = offsetLinks;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].MEHAFPNLHHH();
			}
		}

		protected override void BFJHKBFAKIE(VRIK PLCPKFDFEGJ, AnimationCurve[] NNOMJOAFNCF, float HKBKMKOIBMD)
		{
			Vector3 vector = PLCPKFDFEGJ.transform.up * force.magnitude;
			Vector3 mKEMAJFGGCH = NNOMJOAFNCF[forceDirCurveIndex].Evaluate(timer) * force + NNOMJOAFNCF[upDirCurveIndex].Evaluate(timer) * vector;
			mKEMAJFGGCH *= HKBKMKOIBMD;
			PositionOffsetLink[] array = offsetLinks;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].KHHAIAPMDAF(PLCPKFDFEGJ, mKEMAJFGGCH, crossFader);
			}
		}

		protected override float OBLHCKDDDBP(AnimationCurve[] NNOMJOAFNCF)
		{
			float num = ((NNOMJOAFNCF[forceDirCurveIndex].keys.Length != 0) ? NNOMJOAFNCF[forceDirCurveIndex].keys[NNOMJOAFNCF[forceDirCurveIndex].length - 1].time : 0f);
			float min = ((NNOMJOAFNCF[upDirCurveIndex].keys.Length != 0) ? NNOMJOAFNCF[upDirCurveIndex].keys[NNOMJOAFNCF[upDirCurveIndex].length - 1].time : 0f);
			return Mathf.Clamp(num, min, num);
		}
	}

	[Serializable]
	public class RotationOffset : Offset
	{
		[Serializable]
		public class RotationOffsetLink
		{
			[Tooltip("Reference to the bone that this hit point rotates")]
			public IKSolverVR.RotationOffset rotationOffset;

			[Tooltip("Weight of rotating the bone")]
			[Range(0f, 1f)]
			public float weight;

			private Quaternion lastValue = Quaternion.identity;

			private Quaternion current = Quaternion.identity;

			public void MEHAFPNLHHH()
			{
				lastValue = current;
			}

			public void KHHAIAPMDAF(VRIK PLCPKFDFEGJ, Quaternion MKEMAJFGGCH, float ALFFJDKOCMN)
			{
				current = Quaternion.Lerp(lastValue, Quaternion.Lerp(Quaternion.identity, MKEMAJFGGCH, weight), ALFFJDKOCMN);
				PLCPKFDFEGJ.solver.JDAOOOLAIND(rotationOffset, current);
			}
		}

		[Tooltip("The angle to rotate the bone around it's rigidbody's world center of mass")]
		public int curveIndex;

		[Tooltip("Linking this hit point to bone(s)")]
		public RotationOffsetLink[] offsetLinks;

		private Rigidbody rigidbody;

		protected override void MEHAFPNLHHH()
		{
			RotationOffsetLink[] array = offsetLinks;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].MEHAFPNLHHH();
			}
		}

		protected override float OBLHCKDDDBP(AnimationCurve[] NNOMJOAFNCF)
		{
			if (NNOMJOAFNCF[curveIndex].keys.Length == 0)
			{
				return 0f;
			}
			return NNOMJOAFNCF[curveIndex].keys[NNOMJOAFNCF[curveIndex].length - 1].time;
		}

		protected override void BFJHKBFAKIE(VRIK PLCPKFDFEGJ, AnimationCurve[] NNOMJOAFNCF, float HKBKMKOIBMD)
		{
			if (collider == null)
			{
				Debug.LogError("No collider assigned for a HitPointBone in the HitReaction component.");
				return;
			}
			if (rigidbody == null)
			{
				rigidbody = collider.GetComponent<Rigidbody>();
			}
			if (rigidbody != null)
			{
				Vector3 axis = Vector3.Cross(force, point - rigidbody.worldCenterOfMass);
				Quaternion mKEMAJFGGCH = Quaternion.AngleAxis(NNOMJOAFNCF[curveIndex].Evaluate(timer) * HKBKMKOIBMD, axis);
				RotationOffsetLink[] array = offsetLinks;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].KHHAIAPMDAF(PLCPKFDFEGJ, mKEMAJFGGCH, crossFader);
				}
			}
		}
	}

	public AnimationCurve[] offsetCurves;

	[Tooltip("Hit points for the FBBIK effectors")]
	public PositionOffset[] positionOffsets;

	[Tooltip(" Hit points for bones without an effector, such as the head")]
	public RotationOffset[] rotationOffsets;

	protected override void KHGICOIJGPG()
	{
		PositionOffset[] array = positionOffsets;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].KHHAIAPMDAF(ik, offsetCurves, weight);
		}
		RotationOffset[] array2 = rotationOffsets;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].KHHAIAPMDAF(ik, offsetCurves, weight);
		}
	}

	public void NHMNKCHKFHM(Collider KILFPECINGN, Vector3 KOIOGLNOFPH, Vector3 PLBJLNMMDCI)
	{
		if (ik == null)
		{
			Debug.LogError("No IK assigned in HitReaction");
			return;
		}
		PositionOffset[] array = positionOffsets;
		foreach (PositionOffset positionOffset in array)
		{
			if (positionOffset.collider == KILFPECINGN)
			{
				positionOffset.NHMNKCHKFHM(KOIOGLNOFPH, offsetCurves, PLBJLNMMDCI);
			}
		}
		RotationOffset[] array2 = rotationOffsets;
		foreach (RotationOffset rotationOffset in array2)
		{
			if (rotationOffset.collider == KILFPECINGN)
			{
				rotationOffset.NHMNKCHKFHM(KOIOGLNOFPH, offsetCurves, PLBJLNMMDCI);
			}
		}
	}
}
