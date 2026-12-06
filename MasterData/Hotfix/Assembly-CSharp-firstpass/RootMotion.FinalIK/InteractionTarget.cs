using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[AddComponentMenu("Scripts/RootMotion.FinalIK/Interaction System/Interaction Target")]
[HelpURL("https://www.youtube.com/watch?v=r5jiZnsDH3M")]
public class InteractionTarget : MonoBehaviour
{
	[Serializable]
	public enum RotationMode
	{
		TwoDOF,
		ThreeDOF
	}

	[Serializable]
	public class Multiplier
	{
		[Tooltip("The curve type (InteractionObject.WeightCurve.Type).")]
		public InteractionObject.WeightCurve.Type curve;

		[Tooltip("Multiplier of the curve's value.")]
		public float multiplier;

		public Multiplier()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}
	}

	[Tooltip("The type of the FBBIK effector.")]
	public FullBodyBipedEffector effectorType;

	[Tooltip("InteractionObject weight curve multipliers for this effector target.")]
	public Multiplier[] multipliers;

	[Tooltip("The interaction speed multiplier for this effector. This can be used to make interactions faster/slower for specific effectors.")]
	public float interactionSpeedMlp = 1f;

	[Tooltip("The pivot to twist/swing this interaction target about. For symmetric objects that can be interacted with from a certain angular range.")]
	public Transform pivot;

	[Tooltip("2 or 3 degrees of freedom to match this InteractionTarget's rotation to the effector bone rotation.")]
	public RotationMode rotationMode;

	[Tooltip("The axis of twisting the interaction target (blue line).")]
	public Vector3 twistAxis = Vector3.up;

	[Tooltip("The weight of twisting the interaction target towards the effector bone in the start of the interaction.")]
	public float twistWeight = 1f;

	[Tooltip("The weight of swinging the interaction target towards the effector bone in the start of the interaction. Swing is defined as a 3-DOF rotation around any axis, while twist is only around the twist axis.")]
	public float swingWeight;

	[Tooltip("The weight of rotating this InteractionTarget to the effector bone in the start of the interaction (and during if 'Rotate Once' is disabled")]
	[Range(0f, 1f)]
	public float threeDOFWeight = 1f;

	[Tooltip("If true, will twist/swing around the pivot only once at the start of the interaction. If false, will continue rotating throuout the whole interaction.")]
	public bool rotateOnce = true;

	private Quaternion IMCNHHKAKLE;

	private Transform CDPOCBEMFIJ;

	private void GKCENPBOLHC()
	{
		Application.OpenURL("https://www.youtube.com/watch?v=r5jiZnsDH3M");
	}

	public void BPDALEJBNMO(Transform AJLOLMHNIPN)
	{
		if (pivot == null)
		{
			return;
		}
		if (pivot != CDPOCBEMFIJ)
		{
			IMCNHHKAKLE = pivot.localRotation;
			CDPOCBEMFIJ = pivot;
		}
		pivot.localRotation = IMCNHHKAKLE;
		switch (rotationMode)
		{
		case RotationMode.TwoDOF:
			if (twistWeight > 0f)
			{
				Vector3 tangent = transform.position - pivot.position;
				Vector3 vector = pivot.rotation * twistAxis;
				Vector3 normal = vector;
				Vector3.OrthoNormalize(ref normal, ref tangent);
				normal = vector;
				Vector3 tangent2 = AJLOLMHNIPN.position - pivot.position;
				Vector3.OrthoNormalize(ref normal, ref tangent2);
				Quaternion b = KHMMPHLJJLJ.ILGEPHJIHAB(tangent, tangent2, vector);
				pivot.rotation = Quaternion.Lerp(Quaternion.identity, b, twistWeight) * pivot.rotation;
			}
			if (swingWeight > 0f)
			{
				Quaternion b2 = Quaternion.FromToRotation(transform.position - pivot.position, AJLOLMHNIPN.position - pivot.position);
				pivot.rotation = Quaternion.Lerp(Quaternion.identity, b2, swingWeight) * pivot.rotation;
			}
			break;
		case RotationMode.ThreeDOF:
			if (!(threeDOFWeight <= 0f))
			{
				Quaternion quaternion = KHMMPHLJJLJ.BOBLJGPKCMG(transform.rotation, AJLOLMHNIPN.rotation);
				if (threeDOFWeight >= 1f)
				{
					pivot.rotation = quaternion * pivot.rotation;
				}
				else
				{
					pivot.rotation = Quaternion.Slerp(Quaternion.identity, quaternion, threeDOFWeight) * pivot.rotation;
				}
			}
			break;
		}
	}

	private void HGMJLKIPJEB()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void AKOCGPOFNOJ()
	{
		Application.OpenURL("https://www.youtube.com/watch?v=eP9-zycoHLk");
	}

	public void KDILDDJFJJM()
	{
		if (pivot != null)
		{
			pivot.localRotation = IMCNHHKAKLE;
		}
	}

	private void IAJOOEPBCPK()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void NBIJGMAGKOP()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_interaction_target.html");
	}

	private void FMFIBHAFAHF()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void NGIJNJMLNGK()
	{
		Application.OpenURL("https://www.youtube.com/watch?v=sQfB2RcT1T4&index=14&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
	}

	private void MHLDOJEEPEP()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public float BDCJABPHONE(InteractionObject.WeightCurve.Type BBEFOGGBJBI)
	{
		for (int i = 0; i < multipliers.Length; i++)
		{
			if (multipliers[i].curve == BBEFOGGBJBI)
			{
				return multipliers[i].multiplier;
			}
		}
		return 1f;
	}
}
