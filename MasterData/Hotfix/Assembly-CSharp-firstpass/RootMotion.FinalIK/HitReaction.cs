using System;
using UnityEngine;

namespace RootMotion.FinalIK;

public class HitReaction : OffsetModifier
{
	[Serializable]
	public abstract class HitPoint
	{
		[Tooltip("Just for visual clarity, not used at all")]
		public string name;

		[Tooltip("Linking this hit point to a collider")]
		public Collider collider;

		[Tooltip("Only used if this hit point gets hit when already processing another hit")]
		[SerializeField]
		private float crossFadeTime = 0.1f;

		private float length;

		private float crossFadeSpeed;

		private float lastTime;

		public bool inProgress => timer < length;

		protected float crossFader { get; private set; }

		protected float timer { get; private set; }

		protected Vector3 force { get; private set; }

		protected Vector3 point { get; private set; }

		public void KHHAIAPMDAF(IKSolverFullBodyBiped NJJAAKBPFPF, float HKBKMKOIBMD)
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
				BFJHKBFAKIE(NJJAAKBPFPF, HKBKMKOIBMD);
			}
		}

		protected abstract void MEHAFPNLHHH();

		public void NHMNKCHKFHM(Vector3 KOIOGLNOFPH, Vector3 PLBJLNMMDCI)
		{
			if (length == 0f)
			{
				length = OBLHCKDDDBP();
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

		protected abstract void BFJHKBFAKIE(IKSolverFullBodyBiped NJJAAKBPFPF, float HKBKMKOIBMD);

		protected abstract float OBLHCKDDDBP();
	}

	[Serializable]
	public class HitPointEffector : HitPoint
	{
		[Serializable]
		public class EffectorLink
		{
			[Tooltip("The FBBIK effector type")]
			public FullBodyBipedEffector effector;

			[Tooltip("The weight of this effector (could also be negative)")]
			public float weight;

			private Vector3 lastValue;

			private Vector3 current;

			public void MEHAFPNLHHH()
			{
				lastValue = current;
			}

			public EffectorLink()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
			}

			public void KHHAIAPMDAF(IKSolverFullBodyBiped NJJAAKBPFPF, Vector3 MKEMAJFGGCH, float ALFFJDKOCMN)
			{
				current = Vector3.Lerp(lastValue, MKEMAJFGGCH * weight, ALFFJDKOCMN);
				NJJAAKBPFPF.MFLOGMKLINF(effector).positionOffset += current;
			}
		}

		[Tooltip("Offset magnitude in the direction of the hit force")]
		public AnimationCurve offsetInForceDirection;

		[Tooltip("Offset magnitude in the direction of character.up")]
		public AnimationCurve offsetInUpDirection;

		[Tooltip("Linking this offset to the FBBIK effectors")]
		public EffectorLink[] effectorLinks;

		public HitPointEffector()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF2*/;
		}

		protected override void MEHAFPNLHHH()
		{
			EffectorLink[] array = effectorLinks;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].MEHAFPNLHHH();
			}
		}

		protected override void BFJHKBFAKIE(IKSolverFullBodyBiped NJJAAKBPFPF, float HKBKMKOIBMD)
		{
			Vector3 vector = NJJAAKBPFPF.PJAAFIACCHN().up * force.magnitude;
			Vector3 mKEMAJFGGCH = offsetInForceDirection.Evaluate(timer) * force + offsetInUpDirection.Evaluate(timer) * vector;
			mKEMAJFGGCH *= HKBKMKOIBMD;
			EffectorLink[] array = effectorLinks;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].KHHAIAPMDAF(NJJAAKBPFPF, mKEMAJFGGCH, crossFader);
			}
		}

		protected override float OBLHCKDDDBP()
		{
			float num = ((offsetInForceDirection.keys.Length != 0) ? offsetInForceDirection.keys[offsetInForceDirection.length - 1].time : 0f);
			float min = ((offsetInUpDirection.keys.Length != 0) ? offsetInUpDirection.keys[offsetInUpDirection.length - 1].time : 0f);
			return Mathf.Clamp(num, min, num);
		}
	}

	[Serializable]
	public class HitPointBone : HitPoint
	{
		[Serializable]
		public class BoneLink
		{
			[Tooltip("Reference to the bone that this hit point rotates")]
			public Transform bone;

			[Tooltip("Weight of rotating the bone")]
			[Range(0f, 1f)]
			public float weight;

			private Quaternion lastValue = Quaternion.identity;

			private Quaternion current = Quaternion.identity;

			public void MEHAFPNLHHH()
			{
				lastValue = current;
			}

			public void KHHAIAPMDAF(IKSolverFullBodyBiped NJJAAKBPFPF, Quaternion MKEMAJFGGCH, float ALFFJDKOCMN)
			{
				current = Quaternion.Lerp(lastValue, Quaternion.Lerp(Quaternion.identity, MKEMAJFGGCH, weight), ALFFJDKOCMN);
				bone.rotation = current * bone.rotation;
			}
		}

		[Tooltip("The angle to rotate the bone around it's rigidbody's world center of mass")]
		public AnimationCurve aroundCenterOfMass;

		[Tooltip("Linking this hit point to bone(s)")]
		public BoneLink[] boneLinks;

		private Rigidbody rigidbody;

		protected override void MEHAFPNLHHH()
		{
			BoneLink[] array = boneLinks;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].MEHAFPNLHHH();
			}
		}

		protected override float OBLHCKDDDBP()
		{
			if (aroundCenterOfMass.keys.Length == 0)
			{
				return 0f;
			}
			return aroundCenterOfMass.keys[aroundCenterOfMass.length - 1].time;
		}

		protected override void BFJHKBFAKIE(IKSolverFullBodyBiped NJJAAKBPFPF, float HKBKMKOIBMD)
		{
			if (rigidbody == null)
			{
				rigidbody = collider.GetComponent<Rigidbody>();
			}
			if (rigidbody != null)
			{
				Vector3 axis = Vector3.Cross(force, point - rigidbody.worldCenterOfMass);
				Quaternion mKEMAJFGGCH = Quaternion.AngleAxis(aroundCenterOfMass.Evaluate(timer) * HKBKMKOIBMD, axis);
				BoneLink[] array = boneLinks;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].KHHAIAPMDAF(NJJAAKBPFPF, mKEMAJFGGCH, crossFader);
				}
			}
		}

		public HitPointBone()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF2*/;
		}
	}

	[Tooltip("Hit points for the FBBIK effectors")]
	public HitPointEffector[] effectorHitPoints;

	[Tooltip(" Hit points for bones without an effector, such as the head")]
	public HitPointBone[] boneHitPoints;

	public bool GAOIDDBHNHJ
	{
		get
		{
			HitPointEffector[] array = effectorHitPoints;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].inProgress)
				{
					return true;
				}
			}
			HitPointBone[] array2 = boneHitPoints;
			for (int i = 0; i < array2.Length; i++)
			{
				if (array2[i].inProgress)
				{
					return true;
				}
			}
			return false;
		}
	}

	protected override void KHGICOIJGPG()
	{
		HitPointEffector[] array = effectorHitPoints;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].KHHAIAPMDAF(ik.solver, weight);
		}
		HitPointBone[] array2 = boneHitPoints;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].KHHAIAPMDAF(ik.solver, weight);
		}
	}

	public void NHMNKCHKFHM(Collider KILFPECINGN, Vector3 KOIOGLNOFPH, Vector3 PLBJLNMMDCI)
	{
		if (ik == null)
		{
			Debug.LogError("No IK assigned in HitReaction");
			return;
		}
		HitPointEffector[] array = effectorHitPoints;
		foreach (HitPointEffector hitPointEffector in array)
		{
			if (hitPointEffector.collider == KILFPECINGN)
			{
				hitPointEffector.NHMNKCHKFHM(KOIOGLNOFPH, PLBJLNMMDCI);
			}
		}
		HitPointBone[] array2 = boneHitPoints;
		foreach (HitPointBone hitPointBone in array2)
		{
			if (hitPointBone.collider == KILFPECINGN)
			{
				hitPointBone.NHMNKCHKFHM(KOIOGLNOFPH, PLBJLNMMDCI);
			}
		}
	}
}
