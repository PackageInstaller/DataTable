using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace RootMotion.Dynamics;

public abstract class BehaviourBase : MonoBehaviour
{
	public delegate void LGHNHAHMOJC();

	public delegate void IMDJDFFDLEP(float PHLIBECGKMO);

	public delegate void AAKNDCNPEPD(CJIOMPGICEN HCAMKFEPJJI);

	public delegate void EPHANOOLLCO(JBOBCMHHCCC BMALJDGNHOM);

	[Serializable]
	public struct PuppetEvent
	{
		[Tooltip("Another Puppet Behaviour to switch to on this event. This must be the exact Type of the the Behaviour, careful with spelling.")]
		public string switchToBehaviour;

		[Tooltip("Animations to cross-fade to on this event. This is separate from the UnityEvent below because UnityEvents can't handle calls with more than one parameter such as Animator.CrossFade.")]
		public AnimatorEvent[] animations;

		[Tooltip("The UnityEvent to invoke on this event.")]
		public UnityEvent unityEvent;

		private const string empty = "";

		public bool switchBehaviour
		{
			get
			{
				if (switchToBehaviour != string.Empty)
				{
					return switchToBehaviour != "";
				}
				return false;
			}
		}

		public void BHJJHABHLIL(PuppetMaster IODHGLEDMGI, bool EFJIGNPNAIG = true)
		{
			unityEvent.Invoke();
			AnimatorEvent[] array = animations;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].GPIJEPMACPH(IODHGLEDMGI.DPKKOIOBJKH, IODHGLEDMGI.NNKJLPFEGCO);
			}
			if (!switchBehaviour)
			{
				return;
			}
			bool flag = false;
			BehaviourBase[] behaviours = IODHGLEDMGI.behaviours;
			foreach (BehaviourBase behaviourBase in behaviours)
			{
				if (behaviourBase != null && behaviourBase.KGNDJEHCNCC() == switchToBehaviour)
				{
					flag = true;
					behaviourBase.GPIJEPMACPH();
					break;
				}
			}
			if (!flag)
			{
				Debug.LogError("No Puppet Behaviour of type '" + switchToBehaviour + "' was found. Can not switch to the behaviour, please check the spelling (also for empty spaces).");
			}
		}
	}

	[Serializable]
	public class AnimatorEvent
	{
		public string animationState;

		public float crossfadeTime = 0.3f;

		public int layer;

		public bool resetNormalizedTime;

		private const string empty = "";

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

		public void GPIJEPMACPH(Animator JODIKCJCEIP, Animation NGGAGLCLPCC)
		{
			if (JODIKCJCEIP != null)
			{
				GPIJEPMACPH(JODIKCJCEIP);
			}
			if (NGGAGLCLPCC != null)
			{
				GPIJEPMACPH(NGGAGLCLPCC);
			}
		}

		private void GPIJEPMACPH(Animator JODIKCJCEIP)
		{
			if (animationState == "")
			{
				return;
			}
			if (resetNormalizedTime)
			{
				if (crossfadeTime > 0f)
				{
					JODIKCJCEIP.CrossFadeInFixedTime(animationState, crossfadeTime, layer, 0f);
				}
				else
				{
					JODIKCJCEIP.Play(animationState, layer, 0f);
				}
			}
			else if (crossfadeTime > 0f)
			{
				JODIKCJCEIP.CrossFadeInFixedTime(animationState, crossfadeTime, layer);
			}
			else
			{
				JODIKCJCEIP.Play(animationState, layer);
			}
		}
	}

	[HideInInspector]
	public PuppetMaster puppetMaster;

	public LGHNHAHMOJC OnPreActivate;

	public LGHNHAHMOJC OnPreInitiate;

	public IMDJDFFDLEP OnPreFixedUpdate;

	public IMDJDFFDLEP OnPreUpdate;

	public IMDJDFFDLEP OnPreLateUpdate;

	public IMDJDFFDLEP OnPreRead;

	public IMDJDFFDLEP OnPreWrite;

	public LGHNHAHMOJC OnPreDeactivate;

	public LGHNHAHMOJC OnPreFixTransforms;

	public AAKNDCNPEPD OnPreMuscleHit;

	public EPHANOOLLCO OnPreMuscleCollision;

	public EPHANOOLLCO OnPreMuscleCollisionExit;

	public LGHNHAHMOJC OnHierarchyChanged;

	public LGHNHAHMOJC OnPostActivate;

	public LGHNHAHMOJC OnPostInitiate;

	public IMDJDFFDLEP OnPostFixedUpdate;

	public IMDJDFFDLEP OnPostUpdate;

	public IMDJDFFDLEP OnPostLateUpdate;

	public IMDJDFFDLEP OnPostRead;

	public IMDJDFFDLEP OnPostWrite;

	public LGHNHAHMOJC OnPostDeactivate;

	public LGHNHAHMOJC OnPostDrawGizmos;

	public LGHNHAHMOJC OnPostFixTransforms;

	public AAKNDCNPEPD OnPostMuscleHit;

	public EPHANOOLLCO OnPostMuscleCollision;

	public EPHANOOLLCO OnPostMuscleCollisionExit;

	[HideInInspector]
	public bool deactivated;

	[CompilerGenerated]
	private bool LMJLOIBMPFD__BackingField;

	private bool JOHCLJKEGLP;

	private const string ICLCCNCIGGE = "BehaviourBase";

	public bool APEGKGDLNBF
	{
		[CompilerGenerated]
		get
		{
			return LMJLOIBMPFD__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			LMJLOIBMPFD__BackingField = value;
		}
	}

	public virtual void CNGKDLMDFFH(Muscle GGJHPICOAOI)
	{
	}

	public virtual void DDLMGGJMJMH()
	{
	}

	protected virtual void PNKJEPEFJMJ(JBOBCMHHCCC BMALJDGNHOM)
	{
	}

	protected virtual void LKOLLIOIEBI(float PHLIBECGKMO)
	{
	}

	protected virtual void GENKHADAPCB(CJIOMPGICEN HCAMKFEPJJI)
	{
	}

	public virtual void JECFPPBGIOL(Muscle GGJHPICOAOI)
	{
	}

	protected virtual void LCJFGKEAGAM(float PHLIBECGKMO)
	{
	}

	protected virtual void OnDrawGizmos()
	{
		if (JOHCLJKEGLP)
		{
			FJNNGAFLGIG();
			if (OnPostDrawGizmos != null)
			{
				OnPostDrawGizmos();
			}
		}
	}

	protected virtual void IFEOEGOLKAI(float PHLIBECGKMO)
	{
	}

	public void LPLEDKMLCDE(float PHLIBECGKMO)
	{
		if (JOHCLJKEGLP && enabled)
		{
			if (OnPreRead != null)
			{
				OnPreRead(PHLIBECGKMO);
			}
			LCJFGKEAGAM(PHLIBECGKMO);
			if (OnPostRead != null)
			{
				OnPostRead(PHLIBECGKMO);
			}
		}
	}

	public unsafe virtual void BPNHPGBLOIF(Muscle GGJHPICOAOI)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(long*)(nint)/*Error near IL_000a: Stack underflow*/;
		/*Error near IL_000a: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	protected virtual void BEJHMENJOAC(float PHLIBECGKMO)
	{
	}

	protected bool IBIGOIJJIAO()
	{
		Muscle[] muscles = puppetMaster.muscles;
		foreach (Muscle muscle in muscles)
		{
			if (muscle.props.group == Muscle.Group.Prop && !muscle.isPropMuscle)
			{
				return true;
			}
		}
		return false;
	}

	public void OIJHAILMHKG(JBOBCMHHCCC BMALJDGNHOM)
	{
		if (JOHCLJKEGLP)
		{
			if (OnPreMuscleCollisionExit != null)
			{
				OnPreMuscleCollisionExit(BMALJDGNHOM);
			}
			FLOMFAEMAEH(BMALJDGNHOM);
			if (OnPostMuscleCollisionExit != null)
			{
				OnPostMuscleCollisionExit(BMALJDGNHOM);
			}
		}
	}

	public virtual void DJGFJEHENDC(Quaternion KNAPLIAGEJJ, Vector3 APFNHKFLFMG, Vector3 MOMKFFADDKH, bool BJLMHLMBNJC)
	{
	}

	public void DIHCPDHPJNP(CJIOMPGICEN HCAMKFEPJJI)
	{
		if (JOHCLJKEGLP)
		{
			if (OnPreMuscleHit != null)
			{
				OnPreMuscleHit(HCAMKFEPJJI);
			}
			GENKHADAPCB(HCAMKFEPJJI);
			if (OnPostMuscleHit != null)
			{
				OnPostMuscleHit(HCAMKFEPJJI);
			}
		}
	}

	public virtual void BMKHCNDHGIL()
	{
	}

	protected virtual void FHJMJKHMPGE()
	{
	}

	private void OnDisable()
	{
		if (JOHCLJKEGLP)
		{
			if (OnPreDeactivate != null)
			{
				OnPreDeactivate();
			}
			EFECIMHADGC();
			if (OnPostDeactivate != null)
			{
				OnPostDeactivate();
			}
		}
	}

	public virtual void PDEJHGJAKKO()
	{
	}

	protected virtual void DFFODAOPDON()
	{
	}

	protected virtual string KGNDJEHCNCC()
	{
		return "BehaviourBase";
	}

	public void DAOBMLKJHPP(float PHLIBECGKMO)
	{
		if (JOHCLJKEGLP && enabled && puppetMaster.muscles.Length != 0)
		{
			if (OnPreUpdate != null && enabled)
			{
				OnPreUpdate(PHLIBECGKMO);
			}
			LKOLLIOIEBI(PHLIBECGKMO);
			if (OnPostUpdate != null && enabled)
			{
				OnPostUpdate(PHLIBECGKMO);
			}
		}
	}

	public void BLMEHBGNNFB(float PHLIBECGKMO)
	{
		if (JOHCLJKEGLP && enabled && puppetMaster.muscles.Length != 0)
		{
			if (OnPreFixedUpdate != null && enabled)
			{
				OnPreFixedUpdate(PHLIBECGKMO);
			}
			PAEMALJELEO(PHLIBECGKMO);
			if (OnPostFixedUpdate != null && enabled)
			{
				OnPostFixedUpdate(PHLIBECGKMO);
			}
		}
	}

	protected void OOPPFJEIKMJ()
	{
		while (IBIGOIJJIAO())
		{
			for (int i = 0; i < puppetMaster.muscles.Length; i++)
			{
				if (puppetMaster.muscles[i].props.group == Muscle.Group.Prop && !puppetMaster.muscles[i].isPropMuscle)
				{
					puppetMaster.FKDIINGDGJM(puppetMaster.muscles[i].joint, HLLJKAGFILA: true);
					break;
				}
			}
		}
	}

	public void MHNBAGFBICG()
	{
		if (JOHCLJKEGLP && enabled)
		{
			if (OnPreFixTransforms != null)
			{
				OnPreFixTransforms();
			}
			FHJMJKHMPGE();
			if (OnPostFixTransforms != null)
			{
				OnPostFixTransforms();
			}
		}
	}

	protected virtual void FLOMFAEMAEH(JBOBCMHHCCC BMALJDGNHOM)
	{
	}

	public void KPNFEDAMEAH(float PHLIBECGKMO)
	{
		if (JOHCLJKEGLP && enabled)
		{
			if (OnPreWrite != null)
			{
				OnPreWrite(PHLIBECGKMO);
			}
			BEJHMENJOAC(PHLIBECGKMO);
			if (OnPostWrite != null)
			{
				OnPostWrite(PHLIBECGKMO);
			}
		}
	}

	protected virtual void PAEMALJELEO(float PHLIBECGKMO)
	{
	}

	protected virtual void HJBGILGCHND()
	{
	}

	protected virtual void FJNNGAFLGIG()
	{
	}

	public void DIJEBFFMCGA()
	{
		JOHCLJKEGLP = true;
		if (OnPreInitiate != null)
		{
			OnPreInitiate();
		}
		DFFODAOPDON();
		if (OnPostInitiate != null)
		{
			OnPostInitiate();
		}
	}

	public void PIDBCAOANON(JBOBCMHHCCC BMALJDGNHOM)
	{
		if (JOHCLJKEGLP)
		{
			if (OnPreMuscleCollision != null)
			{
				OnPreMuscleCollision(BMALJDGNHOM);
			}
			PNKJEPEFJMJ(BMALJDGNHOM);
			if (OnPostMuscleCollision != null)
			{
				OnPostMuscleCollision(BMALJDGNHOM);
			}
		}
	}

	public virtual void KFKADENNJKO()
	{
	}

	protected void IIIFBDJKBKK()
	{
		Vector3 vector = Quaternion.Inverse(puppetMaster.muscles[0].target.rotation) * puppetMaster.targetRoot.forward;
		Vector3 forward = puppetMaster.muscles[0].rigidbody.rotation * vector;
		forward.y = 0f;
		puppetMaster.targetRoot.rotation = Quaternion.LookRotation(forward);
	}

	public abstract void ICECPBCCPFM();

	public void DPJNLBCDLNA(float PHLIBECGKMO)
	{
		if (JOHCLJKEGLP && enabled && puppetMaster.muscles.Length != 0)
		{
			if (OnPreLateUpdate != null && enabled)
			{
				OnPreLateUpdate(PHLIBECGKMO);
			}
			IFEOEGOLKAI(PHLIBECGKMO);
			if (OnPostLateUpdate != null && enabled)
			{
				OnPostLateUpdate(PHLIBECGKMO);
			}
		}
	}

	protected virtual void BBFLGPDAIAP(LayerMask AKPDMDMOEBL)
	{
		if (Physics.Raycast(new Ray(puppetMaster.targetRoot.position + puppetMaster.targetRoot.up, -puppetMaster.targetRoot.up), out var hitInfo, 4f, AKPDMDMOEBL))
		{
			if (!float.IsNaN(hitInfo.point.x) && !float.IsNaN(hitInfo.point.y) && !float.IsNaN(hitInfo.point.z))
			{
				puppetMaster.targetRoot.position = hitInfo.point;
			}
			else
			{
				Debug.LogWarning("Raycasting against a large collider has produced a NaN hit point.", transform);
			}
		}
	}

	protected virtual void EFECIMHADGC()
	{
	}

	protected void PIKDNLJLLLN(float IKCDABOAFDA)
	{
		puppetMaster.muscles[0].target.position = new Vector3(puppetMaster.muscles[0].transform.position.x, Mathf.Lerp(puppetMaster.muscles[0].transform.position.y, puppetMaster.muscles[0].target.position.y, IKCDABOAFDA), puppetMaster.muscles[0].transform.position.z);
	}

	public unsafe virtual void AHLEJGHEMKM(Muscle GGJHPICOAOI)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(long*)(nint)/*Error near IL_000a: Stack underflow*/;
		/*Error near IL_000a: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public virtual void HIKGHJEEFCA()
	{
	}

	public void GPIJEPMACPH()
	{
		BehaviourBase[] behaviours = puppetMaster.behaviours;
		foreach (BehaviourBase obj in behaviours)
		{
			obj.enabled = obj == this;
		}
		if (OnPreActivate != null)
		{
			OnPreActivate();
		}
		HJBGILGCHND();
		if (OnPostActivate != null)
		{
			OnPostActivate();
		}
	}
}
