using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace RootMotion.FinalIK;

[HelpURL("https://www.youtube.com/watch?v=r5jiZnsDH3M")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Interaction System/Interaction Object")]
public class InteractionObject : MonoBehaviour
{
	[Serializable]
	public class InteractionEvent
	{
		[Tooltip("The time of the event since interaction start.")]
		public float time;

		[Tooltip("If true, the interaction will be paused on this event. The interaction can be resumed by InteractionSystem.ResumeInteraction() or InteractionSystem.ResumeAll;")]
		public bool pause;

		[Tooltip("If true, the object will be parented to the effector bone on this event. Note that picking up like this can be done by only a single effector at a time. If you wish to pick up an object with both hands, see the Interaction PickUp2Handed demo scene.")]
		public bool pickUp;

		[Tooltip("The animations called on this event.")]
		public AnimatorEvent[] animations;

		[Tooltip("The messages sent on this event using GameObject.SendMessage().")]
		public Message[] messages;

		[Tooltip("The UnityEvent to invoke on this event.")]
		public UnityEvent unityEvent;

		public void GPIJEPMACPH(Transform GIANBBJADPH)
		{
			unityEvent.Invoke();
			AnimatorEvent[] array = animations;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].GPIJEPMACPH(pickUp);
			}
			Message[] array2 = messages;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].LOICCCNFFCA(GIANBBJADPH);
			}
		}

		public InteractionEvent()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}
	}

	[Serializable]
	public class Message
	{
		[Tooltip("The name of the function called.")]
		public string function;

		[Tooltip("The recipient game object.")]
		public GameObject recipient;

		private const string empty = "";

		public Message()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		public void LOICCCNFFCA(Transform GIANBBJADPH)
		{
			if (!(recipient == null) && !(function == string.Empty) && !(function == ""))
			{
				recipient.SendMessage(function, GIANBBJADPH, SendMessageOptions.RequireReceiver);
			}
		}
	}

	[Serializable]
	public class AnimatorEvent
	{
		[Tooltip("The Animator component that will receive the AnimatorEvents.")]
		public Animator animator;

		[Tooltip("The Animation component that will receive the AnimatorEvents (Legacy).")]
		public Animation animation;

		[Tooltip("The name of the animation state.")]
		public string animationState;

		[Tooltip("The crossfading time.")]
		public float crossfadeTime = 0.3f;

		[Tooltip("The layer of the animation state (if using Legacy, the animation state will be forced to this layer).")]
		public int layer;

		[Tooltip("Should the animation always start from 0 normalized time?")]
		public bool resetNormalizedTime;

		private const string empty = "";

		public void GPIJEPMACPH(bool CMCCLMMPLGI)
		{
			if (animator != null)
			{
				if (CMCCLMMPLGI)
				{
					animator.applyRootMotion = false;
				}
				GPIJEPMACPH(animator);
			}
			if (animation != null)
			{
				GPIJEPMACPH(animation);
			}
		}

		private void GPIJEPMACPH(Animation NGGAGLCLPCC)
		{
			if (!(animationState == ""))
			{
				if (resetNormalizedTime)
				{
					NGGAGLCLPCC.get_Item(animationState).normalizedTime = 0f;
				}
				NGGAGLCLPCC.get_Item(animationState).layer = layer;
				NGGAGLCLPCC.CrossFade(animationState, crossfadeTime);
			}
		}

		private void GPIJEPMACPH(Animator JODIKCJCEIP)
		{
			if (!(animationState == ""))
			{
				if (resetNormalizedTime)
				{
					JODIKCJCEIP.CrossFade(animationState, crossfadeTime, layer, 0f);
				}
				else
				{
					JODIKCJCEIP.CrossFade(animationState, crossfadeTime, layer);
				}
			}
		}
	}

	[Serializable]
	public class WeightCurve
	{
		[Serializable]
		public enum Type
		{
			PositionWeight,
			RotationWeight,
			PositionOffsetX,
			PositionOffsetY,
			PositionOffsetZ,
			Pull,
			Reach,
			RotateBoneWeight,
			Push,
			PushParent,
			PoserWeight,
			BendGoalWeight
		}

		[Tooltip("The type of the curve (InteractionObject.WeightCurve.Type).")]
		public Type type;

		[Tooltip("The weight curve.")]
		public AnimationCurve curve;

		public float BDCJABPHONE(float IGGJIGCDGHA)
		{
			return curve.Evaluate(IGGJIGCDGHA);
		}

		public WeightCurve()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}
	}

	[Serializable]
	public class Multiplier
	{
		[Tooltip("The curve type to multiply.")]
		public WeightCurve.Type curve;

		[Tooltip("The multiplier of the curve's value.")]
		public float multiplier = 1f;

		[Tooltip("The resulting value will be applied to this channel.")]
		public WeightCurve.Type result;

		public float BDCJABPHONE(WeightCurve DPOEKPCDNOM, float IGGJIGCDGHA)
		{
			return DPOEKPCDNOM.BDCJABPHONE(IGGJIGCDGHA) * multiplier;
		}
	}

	[Tooltip("If the Interaction System has a 'Look At' LookAtIK component assigned, will use it to make the character look at the specified Transform. If unassigned, will look at this GameObject.")]
	public Transform otherLookAtTarget;

	[Tooltip("The root Transform of the InteractionTargets. If null, will use this GameObject. GetComponentsInChildren<InteractionTarget>() will be used at initiation to find all InteractionTargets associated with this InteractionObject.")]
	public Transform otherTargetsRoot;

	[Tooltip("If assigned, all PositionOffset channels will be applied in the rotation space of this Transform. If not, they will be in the rotation space of the character.")]
	public Transform positionOffsetSpace;

	public WeightCurve[] weightCurves;

	public Multiplier[] multipliers;

	public InteractionEvent[] events;

	[CompilerGenerated]
	private float JBMLLDGENEF__BackingField;

	[CompilerGenerated]
	private InteractionSystem LOHHDLOIPAA__BackingField;

	private InteractionTarget[] FCCLKAPJDNH = new InteractionTarget[0];

	public float JKGKBGCPPDN
	{
		[CompilerGenerated]
		get
		{
			return JBMLLDGENEF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JBMLLDGENEF__BackingField = value;
		}
	}

	public InteractionSystem GNCCACPDHJM
	{
		[CompilerGenerated]
		get
		{
			return LOHHDLOIPAA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LOHHDLOIPAA__BackingField = value;
		}
	}

	public Transform CFGDGCENDIO
	{
		get
		{
			if (otherLookAtTarget != null)
			{
				return otherLookAtTarget;
			}
			return transform;
		}
	}

	public Transform EFIIBMACMDD
	{
		get
		{
			if (otherTargetsRoot != null)
			{
				return otherTargetsRoot;
			}
			return transform;
		}
	}

	private void GKCENPBOLHC()
	{
		Application.OpenURL("https://www.youtube.com/watch?v=r5jiZnsDH3M");
	}

	private void Start()
	{
		DIJEBFFMCGA();
	}

	public void KHHAIAPMDAF(IKSolverFullBodyBiped NJJAAKBPFPF, FullBodyBipedEffector EFOLGKFBGPC, InteractionTarget IEELGIJIDAL, float IGGJIGCDGHA, float HKBKMKOIBMD)
	{
		for (int i = 0; i < weightCurves.Length; i++)
		{
			float num = ((IEELGIJIDAL == null) ? 1f : IEELGIJIDAL.BDCJABPHONE(weightCurves[i].type));
			KHHAIAPMDAF(NJJAAKBPFPF, EFOLGKFBGPC, weightCurves[i].type, weightCurves[i].BDCJABPHONE(IGGJIGCDGHA), HKBKMKOIBMD * num);
		}
		for (int j = 0; j < multipliers.Length; j++)
		{
			if (multipliers[j].curve == multipliers[j].result && !FBGGNGGLJNB.CLKMPNNGKDJ)
			{
				FBGGNGGLJNB.CMHFCBLMKEL("InteractionObject Multiplier 'Curve' " + multipliers[j].curve.ToString() + "and 'Result' are the same.", transform);
			}
			int num2 = FAMEBEIKNNH(multipliers[j].curve);
			if (num2 != -1)
			{
				float num3 = ((IEELGIJIDAL == null) ? 1f : IEELGIJIDAL.BDCJABPHONE(multipliers[j].result));
				KHHAIAPMDAF(NJJAAKBPFPF, EFOLGKFBGPC, multipliers[j].result, multipliers[j].BDCJABPHONE(weightCurves[num2], IGGJIGCDGHA), HKBKMKOIBMD * num3);
			}
			else if (!FBGGNGGLJNB.CLKMPNNGKDJ)
			{
				FBGGNGGLJNB.CMHFCBLMKEL("InteractionObject Multiplier curve " + multipliers[j].curve.ToString() + "does not exist.", transform);
			}
		}
	}

	public InteractionTarget JOIDHDMLHHC(FullBodyBipedEffector HPPGPPIBCAA, InteractionSystem JKPDMCKIHCL)
	{
		InteractionTarget[] fCCLKAPJDNH;
		if (JKPDMCKIHCL.CompareTag(string.Empty) || JKPDMCKIHCL.CompareTag(""))
		{
			fCCLKAPJDNH = FCCLKAPJDNH;
			foreach (InteractionTarget interactionTarget in fCCLKAPJDNH)
			{
				if (interactionTarget.effectorType == HPPGPPIBCAA)
				{
					return interactionTarget;
				}
			}
			return null;
		}
		fCCLKAPJDNH = FCCLKAPJDNH;
		foreach (InteractionTarget interactionTarget2 in fCCLKAPJDNH)
		{
			if (interactionTarget2.effectorType == HPPGPPIBCAA && interactionTarget2.CompareTag(JKPDMCKIHCL.tag))
			{
				return interactionTarget2;
			}
		}
		return null;
	}

	private int MMDBKDLBLNH(WeightCurve.Type JOHEABLHIMD)
	{
		for (int i = 0; i < multipliers.Length; i++)
		{
			if (multipliers[i].result == JOHEABLHIMD)
			{
				return i;
			}
		}
		return -1;
	}

	private void AKOCGPOFNOJ()
	{
		Application.OpenURL("https://www.youtube.com/watch?v=eP9-zycoHLk");
	}

	public void DIJEBFFMCGA()
	{
		for (int i = 0; i < weightCurves.Length; i++)
		{
			if (weightCurves[i].curve.length > 0)
			{
				float time = weightCurves[i].curve.keys[weightCurves[i].curve.length - 1].time;
				JKGKBGCPPDN = Mathf.Clamp(JKGKBGCPPDN, time, JKGKBGCPPDN);
			}
		}
		for (int j = 0; j < events.Length; j++)
		{
			JKGKBGCPPDN = Mathf.Clamp(JKGKBGCPPDN, events[j].time, JKGKBGCPPDN);
		}
		FCCLKAPJDNH = EFIIBMACMDD.GetComponentsInChildren<InteractionTarget>();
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

	public void OEJAMLCPNBF(InteractionSystem JKPDMCKIHCL)
	{
		GNCCACPDHJM = JKPDMCKIHCL;
	}

	private int FAMEBEIKNNH(WeightCurve.Type JOHEABLHIMD)
	{
		for (int i = 0; i < weightCurves.Length; i++)
		{
			if (weightCurves[i].type == JOHEABLHIMD)
			{
				return i;
			}
		}
		return -1;
	}

	public InteractionTarget[] NBCBCLEGCAN()
	{
		return FCCLKAPJDNH;
	}

	private void KHHAIAPMDAF(IKSolverFullBodyBiped NJJAAKBPFPF, FullBodyBipedEffector EFOLGKFBGPC, WeightCurve.Type PAPJDGEPNMB, float IMBDBDFDNLH, float HKBKMKOIBMD)
	{
		switch (PAPJDGEPNMB)
		{
		case WeightCurve.Type.PositionWeight:
			NJJAAKBPFPF.MFLOGMKLINF(EFOLGKFBGPC).positionWeight = Mathf.Lerp(NJJAAKBPFPF.MFLOGMKLINF(EFOLGKFBGPC).positionWeight, IMBDBDFDNLH, HKBKMKOIBMD);
			break;
		case WeightCurve.Type.RotationWeight:
			NJJAAKBPFPF.MFLOGMKLINF(EFOLGKFBGPC).rotationWeight = Mathf.Lerp(NJJAAKBPFPF.MFLOGMKLINF(EFOLGKFBGPC).rotationWeight, IMBDBDFDNLH, HKBKMKOIBMD);
			break;
		case WeightCurve.Type.PositionOffsetX:
			NJJAAKBPFPF.MFLOGMKLINF(EFOLGKFBGPC).position += ((positionOffsetSpace != null) ? positionOffsetSpace.rotation : NJJAAKBPFPF.PJAAFIACCHN().rotation) * Vector3.right * IMBDBDFDNLH * HKBKMKOIBMD;
			break;
		case WeightCurve.Type.PositionOffsetY:
			NJJAAKBPFPF.MFLOGMKLINF(EFOLGKFBGPC).position += ((positionOffsetSpace != null) ? positionOffsetSpace.rotation : NJJAAKBPFPF.PJAAFIACCHN().rotation) * Vector3.up * IMBDBDFDNLH * HKBKMKOIBMD;
			break;
		case WeightCurve.Type.PositionOffsetZ:
			NJJAAKBPFPF.MFLOGMKLINF(EFOLGKFBGPC).position += ((positionOffsetSpace != null) ? positionOffsetSpace.rotation : NJJAAKBPFPF.PJAAFIACCHN().rotation) * Vector3.forward * IMBDBDFDNLH * HKBKMKOIBMD;
			break;
		case WeightCurve.Type.Pull:
			NJJAAKBPFPF.KGDIFAOBBJA(EFOLGKFBGPC).pull = Mathf.Lerp(NJJAAKBPFPF.KGDIFAOBBJA(EFOLGKFBGPC).pull, IMBDBDFDNLH, HKBKMKOIBMD);
			break;
		case WeightCurve.Type.Reach:
			NJJAAKBPFPF.KGDIFAOBBJA(EFOLGKFBGPC).reach = Mathf.Lerp(NJJAAKBPFPF.KGDIFAOBBJA(EFOLGKFBGPC).reach, IMBDBDFDNLH, HKBKMKOIBMD);
			break;
		case WeightCurve.Type.Push:
			NJJAAKBPFPF.KGDIFAOBBJA(EFOLGKFBGPC).push = Mathf.Lerp(NJJAAKBPFPF.KGDIFAOBBJA(EFOLGKFBGPC).push, IMBDBDFDNLH, HKBKMKOIBMD);
			break;
		case WeightCurve.Type.PushParent:
			NJJAAKBPFPF.KGDIFAOBBJA(EFOLGKFBGPC).pushParent = Mathf.Lerp(NJJAAKBPFPF.KGDIFAOBBJA(EFOLGKFBGPC).pushParent, IMBDBDFDNLH, HKBKMKOIBMD);
			break;
		case WeightCurve.Type.BendGoalWeight:
			NJJAAKBPFPF.KGDIFAOBBJA(EFOLGKFBGPC).bendConstraint.weight = Mathf.Lerp(NJJAAKBPFPF.KGDIFAOBBJA(EFOLGKFBGPC).bendConstraint.weight, IMBDBDFDNLH, HKBKMKOIBMD);
			break;
		case WeightCurve.Type.RotateBoneWeight:
		case WeightCurve.Type.PoserWeight:
			break;
		}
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

	private void NBIJGMAGKOP()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_interaction_object.html");
	}

	public bool KOKDJLMCCBG(WeightCurve.Type PAPJDGEPNMB)
	{
		WeightCurve[] array = weightCurves;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].type == PAPJDGEPNMB)
			{
				return true;
			}
		}
		Multiplier[] array2 = multipliers;
		for (int i = 0; i < array2.Length; i++)
		{
			if (array2[i].result == PAPJDGEPNMB)
			{
				return true;
			}
		}
		return false;
	}

	private void NGIJNJMLNGK()
	{
		Application.OpenURL("https://www.youtube.com/watch?v=sQfB2RcT1T4&index=14&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
	}

	private Transform JOIDHDMLHHC(FullBodyBipedEffector HPPGPPIBCAA)
	{
		for (int i = 0; i < FCCLKAPJDNH.Length; i++)
		{
			if (FCCLKAPJDNH[i].effectorType == HPPGPPIBCAA)
			{
				return FCCLKAPJDNH[i].transform;
			}
		}
		return transform;
	}

	public float BDCJABPHONE(WeightCurve.Type JOHEABLHIMD, InteractionTarget IEELGIJIDAL, float IGGJIGCDGHA)
	{
		int num = FAMEBEIKNNH(JOHEABLHIMD);
		if (num != -1)
		{
			float num2 = ((IEELGIJIDAL == null) ? 1f : IEELGIJIDAL.BDCJABPHONE(JOHEABLHIMD));
			return weightCurves[num].BDCJABPHONE(IGGJIGCDGHA) * num2;
		}
		for (int i = 0; i < multipliers.Length; i++)
		{
			if (multipliers[i].result == JOHEABLHIMD)
			{
				int num3 = FAMEBEIKNNH(multipliers[i].curve);
				if (num3 != -1)
				{
					float num4 = ((IEELGIJIDAL == null) ? 1f : IEELGIJIDAL.BDCJABPHONE(multipliers[i].result));
					return multipliers[i].BDCJABPHONE(weightCurves[num3], IGGJIGCDGHA) * num4;
				}
			}
		}
		return 0f;
	}

	public Transform JOIDHDMLHHC(FullBodyBipedEffector HPPGPPIBCAA, string LCHEENAAGGA)
	{
		if (LCHEENAAGGA == string.Empty || LCHEENAAGGA == "")
		{
			return JOIDHDMLHHC(HPPGPPIBCAA);
		}
		for (int i = 0; i < FCCLKAPJDNH.Length; i++)
		{
			if (FCCLKAPJDNH[i].effectorType == HPPGPPIBCAA && FCCLKAPJDNH[i].CompareTag(LCHEENAAGGA))
			{
				return FCCLKAPJDNH[i].transform;
			}
		}
		return transform;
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
}
