using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

public class KMJEMIFKOOI : DFGCIEMFOOG
{
	protected Animator OKFLJFIDGIM;

	[CompilerGenerated]
	private long IMGDBPFDCLO__BackingField;

	private bool AAFMDLHMOGA;

	private HashSet<int> DELNBGNGAKB;

	[CompilerGenerated]
	private bool HLOFGGOGDKO__BackingField;

	private PlayableGraph PPKCAHFLBKO;

	public Animator PPLFOJFOEFD => OKFLJFIDGIM;

	public long GPNEDNDNELJ
	{
		[CompilerGenerated]
		get
		{
			return IMGDBPFDCLO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IMGDBPFDCLO__BackingField = value;
		}
	}

	public bool OFELFAJCNEG
	{
		[CompilerGenerated]
		get
		{
			return HLOFGGOGDKO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HLOFGGOGDKO__BackingField = value;
		}
	}

	public float JENMMJFKBCO
	{
		get
		{
			return OKFLJFIDGIM.speed;
		}
		set
		{
			OKFLJFIDGIM.speed = value;
		}
	}

	public AnimatorCullingMode GPAGHEJDHEE
	{
		get
		{
			return OKFLJFIDGIM.cullingMode;
		}
		set
		{
			OKFLJFIDGIM.cullingMode = value;
		}
	}

	public Vector3 BMPKMJAHGJB => OKFLJFIDGIM.transform.position;

	public Vector3 KEDKDBNFCJF => OKFLJFIDGIM.transform.forward;

	public bool NKKFNNPACGH => OKFLJFIDGIM.gameObject.activeInHierarchy;

	public bool JEKKLONAJKK
	{
		get
		{
			return OKFLJFIDGIM.enabled;
		}
		set
		{
			OKFLJFIDGIM.enabled = value;
		}
	}

	public RuntimeAnimatorController BAOFPGPGJPI
	{
		get
		{
			return OKFLJFIDGIM.runtimeAnimatorController;
		}
		set
		{
			OKFLJFIDGIM.runtimeAnimatorController = value;
		}
	}

	public bool GBJJDCJBILI
	{
		get
		{
			return OKFLJFIDGIM.keepAnimatorControllerStateOnDisable;
		}
		set
		{
			OKFLJFIDGIM.keepAnimatorControllerStateOnDisable = value;
		}
	}

	public bool OPKNBLADEIE
	{
		get
		{
			return OKFLJFIDGIM.applyRootMotion;
		}
		set
		{
			OKFLJFIDGIM.applyRootMotion = value;
		}
	}

	public bool AFFJPPPMDLD => AAFMDLHMOGA;

	public AnimatorTransitionInfo BANHLIMPBEM(int DBCJOJGIAGB = 0)
	{
		if (AAFMDLHMOGA && OKFLJFIDGIM.gameObject.activeInHierarchy)
		{
			return OKFLJFIDGIM.GetAnimatorTransitionInfo(DBCJOJGIAGB);
		}
		return default;
	}

	public AnimatorStateInfo KANFNBPGIFB(int DBCJOJGIAGB = 0)
	{
		if (AAFMDLHMOGA && OKFLJFIDGIM.gameObject.activeInHierarchy)
		{
			return OKFLJFIDGIM.GetCurrentAnimatorStateInfo(DBCJOJGIAGB);
		}
		return default;
	}

	public override string ToString()
	{
		if (AAFMDLHMOGA && OKFLJFIDGIM == null)
		{
			LoggerHelper.Error($"AnimatorCtrl状态异常 roleId :{GPNEDNDNELJ}");
			return $"abunator == null, id = <color=#FF8A00>{GPNEDNDNELJ}</color>";
		}
		if (AAFMDLHMOGA)
		{
			return $"<color=#FF8A00>{OKFLJFIDGIM.name}_{GPNEDNDNELJ}</color>{MKIIDABIAGC.LGDFJNKBGKC(OKFLJFIDGIM)}";
		}
		return $"abunator == null, id = <color=#FF8A00>{GPNEDNDNELJ}</color>";
	}

	public virtual bool JMKKFPFHDNP(string LOFOELMBDBM)
	{
		return HMJGALHBBFB(LOFOELMBDBM);
	}

	public bool OIGOFJGGCIM(int MOOIAKONNFG = 0)
	{
		if (AAFMDLHMOGA && OKFLJFIDGIM.gameObject.activeInHierarchy)
		{
			return OKFLJFIDGIM.IsInTransition(MOOIAKONNFG);
		}
		return false;
	}

	public bool KFIFKKDFINP(string BJJOMCGHLOM, int DBCJOJGIAGB = 0)
	{
		if (AAFMDLHMOGA && OKFLJFIDGIM.gameObject.activeInHierarchy && OKFLJFIDGIM.IsInTransition(DBCJOJGIAGB))
		{
			return OKFLJFIDGIM.GetNextAnimatorStateInfo(DBCJOJGIAGB).IsName(BJJOMCGHLOM);
		}
		return false;
	}

	public virtual void EHMDJBPDNHP(string LOFOELMBDBM, int LEPFEOJODJI = 0)
	{
		EJPMKAIDDHG();
		if (!AAFMDLHMOGA)
		{
			return;
		}
		bool flag = HLIGIPEMIHH(LOFOELMBDBM, ref LEPFEOJODJI);
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog))
		{
			if (flag)
			{
				DebugCenter.BMPIGNHANKG(this, $"<color=#FF8A00>{OKFLJFIDGIM.gameObject.name}_{GPNEDNDNELJ}</color> SetTrigger <color=red>{LOFOELMBDBM}</color>");
			}
			else
			{
				DebugCenter.BMPIGNHANKG(this, $"<color=#FF8A00>{OKFLJFIDGIM.gameObject.name}_{GPNEDNDNELJ}</color> SetTrigger <color=red>## {LOFOELMBDBM}</color>");
			}
		}
		if (flag)
		{
			OKFLJFIDGIM.ResetTrigger(LEPFEOJODJI);
		}
	}

	public void DKNCCBKLCMK(Vector3 LLMIPOFIFOC, Vector3 NJOBGBMNBPG, float NMCDPENFLAM = 0f, float BGLEOHHPIFN = 1f)
	{
		if (AAFMDLHMOGA)
		{
			AnimatorStateInfo currentAnimatorStateInfo = OKFLJFIDGIM.GetCurrentAnimatorStateInfo(0);
			float b = currentAnimatorStateInfo.normalizedTime + Time.deltaTime / currentAnimatorStateInfo.length + 1E-05f;
			NMCDPENFLAM = Mathf.Max(NMCDPENFLAM, b);
			OKFLJFIDGIM.MatchTarget(LLMIPOFIFOC, Quaternion.LookRotation(NJOBGBMNBPG), AvatarTarget.Root, new MatchTargetWeightMask(Vector3.one, 1f), NMCDPENFLAM, BGLEOHHPIFN);
		}
	}

	public virtual int ALABHKJBHIF(int LEPFEOJODJI)
	{
		if (!AAFMDLHMOGA)
		{
			return 0;
		}
		if (!DELNBGNGAKB.Contains(LEPFEOJODJI))
		{
			return 0;
		}
		return OKFLJFIDGIM.GetInteger(LEPFEOJODJI);
	}

	public void DKNCCBKLCMK(Vector3 IEELGIJIDAL, Quaternion LLKOLAIIBDB, AvatarTarget FDFKNENFGIJ, MatchTargetWeightMask BCDLGENOHEG, float NMCDPENFLAM, float BGLEOHHPIFN)
	{
		if (AAFMDLHMOGA)
		{
			OKFLJFIDGIM.MatchTarget(IEELGIJIDAL, LLKOLAIIBDB, FDFKNENFGIJ, BCDLGENOHEG, NMCDPENFLAM, BGLEOHHPIFN);
		}
	}

	public virtual float EMNDFIBKDBE(string LOFOELMBDBM)
	{
		return EMNDFIBKDBE(Animator.StringToHash(LOFOELMBDBM));
	}

	protected void EJPMKAIDDHG()
	{
		if (AAFMDLHMOGA)
		{
			_ = OKFLJFIDGIM.gameObject.activeInHierarchy;
		}
	}

	public void KOLGOMADMEO()
	{
		if (AAFMDLHMOGA)
		{
			OKFLJFIDGIM.Update(0f);
			OKFLJFIDGIM.Update(10f);
			OKFLJFIDGIM.Update(0f);
		}
	}

	public void LMJEEKKJPBE()
	{
		if (AAFMDLHMOGA)
		{
			OKFLJFIDGIM.Rebind();
		}
	}

	public T[] DEMELMNGKLD<T>() where T : StateMachineBehaviour
	{
		if (!AAFMDLHMOGA)
		{
			return null;
		}
		return OKFLJFIDGIM.GetBehaviours<T>();
	}

	public virtual void AJCJJBBPHFH(string LOFOELMBDBM, int IMBDBDFDNLH, int LEPFEOJODJI = 0)
	{
		EJPMKAIDDHG();
		if (!AAFMDLHMOGA)
		{
			return;
		}
		bool flag = HLIGIPEMIHH(LOFOELMBDBM, ref LEPFEOJODJI);
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog))
		{
			if (flag)
			{
				DebugCenter.BMPIGNHANKG(this, $"<color=#FF8A00>{OKFLJFIDGIM.gameObject.name}_{GPNEDNDNELJ}</color> SetInteger <color=red>{LOFOELMBDBM}</color>-<color=green>{IMBDBDFDNLH}</color>");
			}
			else
			{
				DebugCenter.BMPIGNHANKG(this, $"<color=#FF8A00>{OKFLJFIDGIM.gameObject.name}_{GPNEDNDNELJ}</color> SetInteger <color=red>## {LOFOELMBDBM}</color>-<color=green>{IMBDBDFDNLH}</color>");
			}
		}
		if (flag)
		{
			OKFLJFIDGIM.SetInteger(LEPFEOJODJI, IMBDBDFDNLH);
		}
	}

	public void DDLAAMLLIBL(bool KGDMDHKDPLK = true)
	{
		if (AAFMDLHMOGA)
		{
			OKFLJFIDGIM.InterruptMatchTarget(KGDMDHKDPLK);
		}
	}

	protected bool HLIGIPEMIHH(string LOFOELMBDBM, ref int LEPFEOJODJI)
	{
		if (LEPFEOJODJI == 0)
		{
			LEPFEOJODJI = Animator.StringToHash(LOFOELMBDBM);
		}
		return DELNBGNGAKB.Contains(LEPFEOJODJI);
	}

	public void PBJGKHMMOLM(AnimationClip LPGLJLFKGKP)
	{
		if ((bool)LPGLJLFKGKP)
		{
			if (PPKCAHFLBKO.IsValid())
			{
				PPKCAHFLBKO.Destroy();
			}
			PPKCAHFLBKO = PlayableGraph.Create();
			AnimationPlayableOutput output = AnimationPlayableOutput.Create(PPKCAHFLBKO, "AnimationClip", OKFLJFIDGIM);
			AnimationClipPlayable value = AnimationClipPlayable.Create(PPKCAHFLBKO, LPGLJLFKGKP);
			output.SetSourcePlayable(value);
			PPKCAHFLBKO.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
			PPKCAHFLBKO.Play();
		}
	}

	public virtual void HOFNHGOGACB(string LOFOELMBDBM, bool IMBDBDFDNLH, int LEPFEOJODJI = 0)
	{
		EJPMKAIDDHG();
		if (!AAFMDLHMOGA)
		{
			return;
		}
		bool flag = HLIGIPEMIHH(LOFOELMBDBM, ref LEPFEOJODJI);
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog))
		{
			if (flag)
			{
				DebugCenter.BMPIGNHANKG(this, $"<color=#FF8A00>{OKFLJFIDGIM.gameObject.name}_{GPNEDNDNELJ}</color> SetBool <color=red>{LOFOELMBDBM}</color>-<color=green>{IMBDBDFDNLH}</color>");
			}
			else
			{
				DebugCenter.BMPIGNHANKG(this, $"<color=#FF8A00>{OKFLJFIDGIM.gameObject.name}_{GPNEDNDNELJ}</color> SetBool <color=red>## {LOFOELMBDBM}</color>-<color=green>{IMBDBDFDNLH}</color>");
			}
		}
		if (flag)
		{
			OKFLJFIDGIM.SetBool(LEPFEOJODJI, IMBDBDFDNLH);
		}
	}

	public void ADGGOOHBDAP(string HIPAOHCBMEM, AnimationClip NHLJMOCANIE)
	{
		if (AAFMDLHMOGA)
		{
			_ = NHLJMOCANIE == null;
			AnimatorOverrideController animatorOverrideController = OKFLJFIDGIM.runtimeAnimatorController as AnimatorOverrideController;
			if (animatorOverrideController != null)
			{
				animatorOverrideController.set_Item(HIPAOHCBMEM, NHLJMOCANIE);
			}
		}
	}

	public virtual void CIAEDPEJOJI(string LOFOELMBDBM, int LEPFEOJODJI = 0)
	{
		EJPMKAIDDHG();
		if (!AAFMDLHMOGA)
		{
			return;
		}
		bool flag = HLIGIPEMIHH(LOFOELMBDBM, ref LEPFEOJODJI);
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog))
		{
			if (flag)
			{
				DebugCenter.BMPIGNHANKG(this, $"<color=#FF8A00>{OKFLJFIDGIM.gameObject.name}_{GPNEDNDNELJ}</color> SetTrigger <color=red>{LOFOELMBDBM}</color>");
			}
			else
			{
				DebugCenter.BMPIGNHANKG(this, $"<color=#FF8A00>{OKFLJFIDGIM.gameObject.name}_{GPNEDNDNELJ}</color> SetTrigger <color=red>## {LOFOELMBDBM}</color>");
			}
		}
		if (flag)
		{
			OKFLJFIDGIM.SetTrigger(LEPFEOJODJI);
		}
	}

	public void Update(float PHLIBECGKMO = 1E-05f)
	{
		if (AAFMDLHMOGA && OKFLJFIDGIM.isInitialized)
		{
			OKFLJFIDGIM.Update(PHLIBECGKMO);
		}
	}

	public virtual bool HMJGALHBBFB(int LEPFEOJODJI)
	{
		if (!AAFMDLHMOGA)
		{
			return false;
		}
		if (!DELNBGNGAKB.Contains(LEPFEOJODJI))
		{
			return false;
		}
		return OKFLJFIDGIM.GetBool(LEPFEOJODJI);
	}

	public AnimatorStateInfo DJPCDDEDMMM(int DBCJOJGIAGB = 0)
	{
		if (AAFMDLHMOGA && OKFLJFIDGIM.gameObject.activeInHierarchy)
		{
			return OKFLJFIDGIM.GetNextAnimatorStateInfo(DBCJOJGIAGB);
		}
		return default;
	}

	public void BHGGEMEDICB(string BJJOMCGHLOM, int DBCJOJGIAGB = 0)
	{
		int stateNameHash = Animator.StringToHash(BJJOMCGHLOM);
		if (AAFMDLHMOGA && OKFLJFIDGIM.isInitialized)
		{
			OKFLJFIDGIM.Play(stateNameHash, DBCJOJGIAGB);
		}
	}

	public bool BMKDFPKDMHF(string GNJJIDLEOAK, int DBCJOJGIAGB = 0)
	{
		if (AAFMDLHMOGA && OKFLJFIDGIM.gameObject.activeInHierarchy)
		{
			return OKFLJFIDGIM.GetCurrentAnimatorStateInfo(DBCJOJGIAGB).IsTag(GNJJIDLEOAK);
		}
		return false;
	}

	public virtual int ALABHKJBHIF(string LOFOELMBDBM)
	{
		return ALABHKJBHIF(Animator.StringToHash(LOFOELMBDBM));
	}

	public virtual float EMNDFIBKDBE(int LEPFEOJODJI)
	{
		if (!AAFMDLHMOGA)
		{
			return 0f;
		}
		if (!DELNBGNGAKB.Contains(LEPFEOJODJI))
		{
			return 0f;
		}
		return OKFLJFIDGIM.GetFloat(LEPFEOJODJI);
	}

	public virtual void MGHDDJJGMBG(string LOFOELMBDBM, float IMBDBDFDNLH, int LEPFEOJODJI = 0)
	{
		EJPMKAIDDHG();
		if (!AAFMDLHMOGA)
		{
			return;
		}
		bool flag = HLIGIPEMIHH(LOFOELMBDBM, ref LEPFEOJODJI);
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog))
		{
			if (flag)
			{
				DebugCenter.BMPIGNHANKG(this, $"<color=#FF8A00>{OKFLJFIDGIM.gameObject.name}_{GPNEDNDNELJ}</color> SetFloat <color=red>{LOFOELMBDBM}</color>-<color=green>{IMBDBDFDNLH}</color>");
			}
			else
			{
				DebugCenter.BMPIGNHANKG(this, $"<color=#FF8A00>{OKFLJFIDGIM.gameObject.name}_{GPNEDNDNELJ}</color> SetFloat <color=red>## {LOFOELMBDBM}</color>-<color=green>{IMBDBDFDNLH}</color>");
			}
		}
		if (flag)
		{
			OKFLJFIDGIM.SetFloat(LEPFEOJODJI, IMBDBDFDNLH);
		}
	}

	public void GCOIBHGFMOC()
	{
		if (PPKCAHFLBKO.IsValid())
		{
			PPKCAHFLBKO.Destroy();
		}
	}

	public bool MJHNAKGINED(string BJJOMCGHLOM, int DBCJOJGIAGB = 0)
	{
		if (AAFMDLHMOGA && OKFLJFIDGIM.gameObject.activeInHierarchy)
		{
			return OKFLJFIDGIM.GetCurrentAnimatorStateInfo(DBCJOJGIAGB).IsName(BJJOMCGHLOM);
		}
		return false;
	}

	public KMJEMIFKOOI(Animator JODIKCJCEIP, long FDJILAAJAHE)
	{
		OKFLJFIDGIM = JODIKCJCEIP;
		GPNEDNDNELJ = FDJILAAJAHE;
		AAFMDLHMOGA = OKFLJFIDGIM != null;
		if (OKFLJFIDGIM != null)
		{
			AnimatorControllerParameter[] parameters = OKFLJFIDGIM.parameters;
			int[] array = new int[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i] = parameters[i].nameHash;
			}
			DELNBGNGAKB = new HashSet<int>(array);
		}
		else
		{
			DELNBGNGAKB = new HashSet<int>();
		}
	}

	public AnimatorControllerParameter KBIKIOLOJDH(int JFDBEBMJNEE)
	{
		return OKFLJFIDGIM.GetParameter(JFDBEBMJNEE);
	}

	public virtual bool JMKKFPFHDNP(int LEPFEOJODJI)
	{
		return HMJGALHBBFB(LEPFEOJODJI);
	}

	public virtual bool HMJGALHBBFB(string LOFOELMBDBM)
	{
		return HMJGALHBBFB(Animator.StringToHash(LOFOELMBDBM));
	}

	public virtual void KIEMPIFANIN(string ILCCKGIIDBC, uint HKBKMKOIBMD)
	{
		EJPMKAIDDHG();
		if (AAFMDLHMOGA)
		{
			int layerIndex = OKFLJFIDGIM.GetLayerIndex(ILCCKGIIDBC);
			if (layerIndex != -1)
			{
				OKFLJFIDGIM.SetLayerWeight(layerIndex, HKBKMKOIBMD);
			}
			else
			{
				LoggerHelper.Error($"Animator {OKFLJFIDGIM.gameObject}  未找到名为{ILCCKGIIDBC}的动画层");
			}
		}
	}
}
