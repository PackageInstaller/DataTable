using System.Runtime.CompilerServices;
using LogEngine;
using UI._3DModel.FacilityBarrack;
using UnityEngine;

public sealed class OMBGDGCFJPF : PHGABEONBPO
{
	public const float KMLBKMBJKPH = 1f;

	public Animator IOLNINABNNA;

	private ModelBonesGroup EDCGEJBDHMM;

	private int GOKGFFHHGIM;

	[CompilerGenerated]
	private bool MDCNJAIELBI__BackingField;

	private string[] JNNNLNEEHEA = new string[2]
	{
		string.Empty,
		string.Empty
	};

	[CompilerGenerated]
	private bool HCFABMKHFNN__BackingField;

	public bool FKOAAHPLPID
	{
		[CompilerGenerated]
		get
		{
			return MDCNJAIELBI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDCNJAIELBI__BackingField = value;
		}
	}

	public bool PEOHCJGGPEH
	{
		[CompilerGenerated]
		get
		{
			return HCFABMKHFNN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HCFABMKHFNN__BackingField = value;
		}
	}

	protected void BMJFGEPHPBG(string LOFOELMBDBM, int AFCNNBHAJKO)
	{
		bool flag = IOLNINABNNA.IsInTransition(AFCNNBHAJKO);
		if (!LOFOELMBDBM.Equals(JNNNLNEEHEA[AFCNNBHAJKO]) | flag)
		{
			if ((LOFOELMBDBM.StartsWith(JNNNLNEEHEA[AFCNNBHAJKO]) || JNNNLNEEHEA[AFCNNBHAJKO].StartsWith(LOFOELMBDBM)) && IOLNINABNNA.GetBool(JNNNLNEEHEA[AFCNNBHAJKO]))
			{
				IOLNINABNNA.ResetTrigger(JNNNLNEEHEA[AFCNNBHAJKO]);
			}
			IOLNINABNNA.SetTrigger(LOFOELMBDBM);
			JNNNLNEEHEA[AFCNNBHAJKO] = LOFOELMBDBM;
		}
	}

	public void OLJGFBHAAMP(string LOFOELMBDBM, float IMBDBDFDNLH)
	{
		if (FDLOOLHKLAK())
		{
			IOLNINABNNA.SetFloat(LOFOELMBDBM, IMBDBDFDNLH);
		}
	}

	public void JMFKGMDEGBF(ref float JKGKBGCPPDN)
	{
		if (IOLNINABNNA == null)
		{
			Debug.LogError("Animator reference is missing!");
			return;
		}
		float length = IOLNINABNNA.GetCurrentAnimatorStateInfo(0).length;
		if (!float.IsInfinity(length))
		{
			Debug.Log("Animation state length: " + length);
			JKGKBGCPPDN = length;
		}
	}

	public void KFKHFGKGNPC()
	{
		if (!FDLOOLHKLAK())
		{
			return;
		}
		HBLIAAAFPEH();
		if (JNNNLNEEHEA != null)
		{
			string[] jNNNLNEEHEA = JNNNLNEEHEA;
			foreach (string name in jNNNLNEEHEA)
			{
				IOLNINABNNA.ResetTrigger(name);
			}
		}
	}

	public void IKNPIAKLFMJ(string LOFOELMBDBM, int IMBDBDFDNLH)
	{
		if (FDLOOLHKLAK())
		{
			IOLNINABNNA.SetInteger(LOFOELMBDBM, IMBDBDFDNLH);
		}
	}

	public void OLJGFBHAAMP(int LEPFEOJODJI, float IMBDBDFDNLH)
	{
		if (FDLOOLHKLAK())
		{
			IOLNINABNNA.SetFloat(LEPFEOJODJI, IMBDBDFDNLH);
		}
	}

	public float BNGCFAFKDNI()
	{
		if (null == IOLNINABNNA)
		{
			return 0f;
		}
		return IOLNINABNNA.speed;
	}

	public void PJDEILOOIFM(bool JMIBAFKJDJF)
	{
		FKOAAHPLPID = JMIBAFKJDJF;
	}

	public void BMJFGEPHPBG(int KACMNGLFKKI)
	{
		if (FDLOOLHKLAK())
		{
			IOLNINABNNA.SetTrigger(KACMNGLFKKI);
		}
	}

	public void HBLIAAAFPEH()
	{
		if (JNNNLNEEHEA != null && JNNNLNEEHEA.Length != 0)
		{
			for (int num = JNNNLNEEHEA.Length - 1; num >= 0; num--)
			{
				JNNNLNEEHEA[num] = string.Empty;
			}
		}
	}

	public void NBFCKGJHAHE(float PHLIBECGKMO)
	{
		if ((bool)EDCGEJBDHMM && (bool)EDCGEJBDHMM.Root)
		{
			if (EDCGEJBDHMM.Root.transform.localPosition.sqrMagnitude > 1f)
			{
				LoggerHelper.Error("发生动画节点偏移问题");
			}
			EDCGEJBDHMM.Root.transform.localPosition = Vector3.zero;
		}
	}

	public void EHMDJBPDNHP(string LOFOELMBDBM)
	{
		if (FDLOOLHKLAK())
		{
			HBLIAAAFPEH();
			IOLNINABNNA.ResetTrigger(LOFOELMBDBM);
		}
	}

	public void BELHMFKCNDA(string LOFOELMBDBM, bool IMBDBDFDNLH)
	{
		if (FDLOOLHKLAK())
		{
			IOLNINABNNA.SetBool(LOFOELMBDBM, IMBDBDFDNLH);
		}
	}

	public void DBFNAPFGDDE(in HBEDBKCMDME JHANAKEJDOP)
	{
		if (FDLOOLHKLAK())
		{
			if (!IOLNINABNNA.gameObject.activeSelf)
			{
				ICGIBJMKKJL.JDBICMFCDPD("DzAniCtrl name = {0} set DzAniParam type = {1} SpeedScale = {2} speed = {3} Failed activeSelf is False ", NMMOCLDOLIG.MOLMKCBPIAH, JHANAKEJDOP.PAPJDGEPNMB, JHANAKEJDOP.PFALFPONIAA, JHANAKEJDOP.AKCLENMNPLF);
			}
			DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog);
			switch (JHANAKEJDOP.PAPJDGEPNMB)
			{
			case JLLMKKJGKJF.ForceIdle:
				KFKHFGKGNPC();
				IOLNINABNNA.StopPlayback();
				IOLNINABNNA.Play(PGMLCDMMGGJ.NFJGLLFKJPI);
				break;
			case JLLMKKJGKJF.ResetAttackTrigger:
				IOLNINABNNA.ResetTrigger(PGMLCDMMGGJ.JNICFJJAOHA);
				IOLNINABNNA.ResetTrigger(PGMLCDMMGGJ.IHAEOOGPLDH);
				break;
			case JLLMKKJGKJF.InteractBegin:
				IOLNINABNNA.SetInteger(PGMLCDMMGGJ.MHAKIGJNGBP, 1);
				break;
			case JLLMKKJGKJF.InteractEnd:
				IOLNINABNNA.SetInteger(PGMLCDMMGGJ.MHAKIGJNGBP, 0);
				break;
			case JLLMKKJGKJF.Death:
				IOLNINABNNA.Play(PGMLCDMMGGJ.KHIIEPNFNNL);
				break;
			case JLLMKKJGKJF.AimStop:
				IOLNINABNNA.speed = 0f;
				break;
			case JLLMKKJGKJF.AimStopResume:
				IOLNINABNNA.ResetTrigger("StandFire");
				IOLNINABNNA.speed = 1f;
				break;
			case JLLMKKJGKJF.DzFire:
				BMJFGEPHPBG("DzFire");
				EHMDJBPDNHP("DzFireEnd");
				break;
			case JLLMKKJGKJF.DzFireEnd:
				EHMDJBPDNHP("StandFire");
				BMJFGEPHPBG("DzFireEnd");
				EHMDJBPDNHP("DzFire");
				IOLNINABNNA.speed = 1f;
				break;
			case JLLMKKJGKJF.DzAoeFire:
				BMJFGEPHPBG("dzAoeFire");
				EHMDJBPDNHP("dzAoeEndFire");
				break;
			case JLLMKKJGKJF.DzAoeFireEnd:
				EHMDJBPDNHP("NormalSkill1");
				EHMDJBPDNHP("NormalSkill");
				EHMDJBPDNHP("StandFire");
				BMJFGEPHPBG("dzAoeEndFire");
				EHMDJBPDNHP("dzAoeFire");
				IOLNINABNNA.speed = 1f;
				break;
			case JLLMKKJGKJF.SetMoveSpeed:
			{
				float value = Mathf.Clamp(JHANAKEJDOP.AKCLENMNPLF, 0f, 12f);
				IOLNINABNNA.SetFloat(PGMLCDMMGGJ.IKDKKGOGNGC, value);
				break;
			}
			case JLLMKKJGKJF.SetRunSpeedScale:
				IOLNINABNNA.SetFloat(PGMLCDMMGGJ.JPPICKNECLL, JHANAKEJDOP.PFALFPONIAA);
				break;
			case JLLMKKJGKJF.RunStart:
				IOLNINABNNA.SetBool(PGMLCDMMGGJ.JELGDBENKKI, value: true);
				break;
			case JLLMKKJGKJF.RunFinish:
				IOLNINABNNA.SetBool(PGMLCDMMGGJ.JELGDBENKKI, value: false);
				break;
			case JLLMKKJGKJF.EnterUnderAni:
				BMJFGEPHPBG("Hide", 1);
				break;
			case JLLMKKJGKJF.LeaveUnderAni:
				BMJFGEPHPBG("HideEnd", 1);
				break;
			case JLLMKKJGKJF.NormalAttack:
				BMJFGEPHPBG("DzAttack", 1);
				break;
			case JLLMKKJGKJF.SlgShow:
				BMJFGEPHPBG("DarkzoneSlgShow", 1);
				break;
			case JLLMKKJGKJF.SlgEnd:
				BMJFGEPHPBG("DarkzoneSlgEnd", 1);
				break;
			case JLLMKKJGKJF.AimToUnder:
				IOLNINABNNA.SetInteger(PGMLCDMMGGJ.DBPDLNIEDFO, GOKGFFHHGIM);
				BMJFGEPHPBG("IdleToCoverIdle", 0);
				break;
			case JLLMKKJGKJF.UnderToAim:
				GOKGFFHHGIM = IOLNINABNNA.GetInteger("_Status");
				IOLNINABNNA.SetInteger(PGMLCDMMGGJ.DBPDLNIEDFO, 0);
				BMJFGEPHPBG("Reset", 0);
				break;
			case JLLMKKJGKJF.DzAttackToIdle:
				IOLNINABNNA.SetTrigger(PGMLCDMMGGJ.JNICFJJAOHA);
				break;
			case JLLMKKJGKJF.SetAniSpeed:
				IOLNINABNNA.speed = JHANAKEJDOP.LAFFFNADJDO;
				break;
			default:
				LoggerHelper.Error($"ExecuteAni  type = {JHANAKEJDOP.PAPJDGEPNMB} 未实现");
				break;
			}
		}
	}

	public void BMJFGEPHPBG(string ADFAFGDMBLM)
	{
		if (FDLOOLHKLAK())
		{
			IOLNINABNNA.SetTrigger(ADFAFGDMBLM);
		}
	}

	public void PPBIKEDKPIL(string BJJOMCGHLOM, ref float JKGKBGCPPDN)
	{
		if (IOLNINABNNA == null)
		{
			Debug.LogError("Animator reference is missing!");
			return;
		}
		AnimatorStateInfo currentAnimatorStateInfo = IOLNINABNNA.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.IsName(BJJOMCGHLOM))
		{
			JKGKBGCPPDN = currentAnimatorStateInfo.length;
			Debug.Log("Animation state length: " + JKGKBGCPPDN);
		}
		else
		{
			Debug.LogWarning("Animation state '" + BJJOMCGHLOM + "' not found!");
		}
	}

	public void DCBGPHMHAOA(bool JMIBAFKJDJF)
	{
		PEOHCJGGPEH = JMIBAFKJDJF;
	}

	public void NABEDBMGPJL(string LEPFEOJODJI)
	{
		if (FDLOOLHKLAK())
		{
			IOLNINABNNA.Play(LEPFEOJODJI);
		}
	}

	public void DNECECDOIPO(string MCIGEDGMPKK, ref float JKGKBGCPPDN)
	{
		if (IOLNINABNNA == null)
		{
			Debug.LogError("Animator reference is missing!");
			return;
		}
		if (IOLNINABNNA.runtimeAnimatorController == null)
		{
			Debug.LogError("Animator Controller is missing!");
			return;
		}
		AnimationClip[] animationClips = IOLNINABNNA.runtimeAnimatorController.animationClips;
		foreach (AnimationClip animationClip in animationClips)
		{
			if (animationClip.name == MCIGEDGMPKK)
			{
				JKGKBGCPPDN = animationClip.length;
				Debug.Log("Animation state length: " + JKGKBGCPPDN);
				break;
			}
		}
	}

	public void HLCLEDHKLLB(float IMBDBDFDNLH)
	{
		if (FDLOOLHKLAK())
		{
			IOLNINABNNA.speed = IMBDBDFDNLH;
		}
	}

	protected override bool ENJOHBDDLGM()
	{
		IOLNINABNNA = NMMOCLDOLIG.HFDJAMHIMAA<Animator>(GFAMPEJGMOO: true);
		EDCGEJBDHMM = NMMOCLDOLIG.HFDJAMHIMAA<ModelBonesGroup>(GFAMPEJGMOO: true);
		return null != IOLNINABNNA;
	}

	public void BELHMFKCNDA(int LEPFEOJODJI, bool IMBDBDFDNLH)
	{
		if (FDLOOLHKLAK())
		{
			IOLNINABNNA.SetBool(LEPFEOJODJI, IMBDBDFDNLH);
		}
	}

	protected override void FHCEJPHMDIK()
	{
	}

	public void CECKFACCHPL()
	{
		if (FDLOOLHKLAK())
		{
			IOLNINABNNA?.ApplyBuiltinRootMotion();
		}
	}

	public Vector3 IBKIFNCOMPP()
	{
		if (null == IOLNINABNNA)
		{
			return Vector3.zero;
		}
		return IOLNINABNNA.velocity;
	}

	public void IKNPIAKLFMJ(int LEPFEOJODJI, int IMBDBDFDNLH)
	{
		if (FDLOOLHKLAK())
		{
			IOLNINABNNA.SetInteger(LEPFEOJODJI, IMBDBDFDNLH);
		}
	}

	protected override void PMMCMFCDMEI()
	{
		base.PMMCMFCDMEI();
		HBLIAAAFPEH();
	}

	public AnimatorStateInfo KHIIBDIANCG()
	{
		if (null == IOLNINABNNA)
		{
			return default;
		}
		return IOLNINABNNA.GetCurrentAnimatorStateInfo(0);
	}
}
