using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

namespace Lobby.MiniGame.Fitness;

public class BenchCharacter : MonoBehaviour
{
	public enum MABLODDFJLD
	{
		Left,
		Right
	}

	[Flags]
	public enum BCLAMBNBHFH
	{
		None = 0,
		Pressed1 = 1,
		Pressed2 = 2,
		LiftStarted = 4,
		LiftSecondHalfStarted = 8,
		LiftFailed = 0x10,
		QteStarted = 0x20,
		QtePressed = 0x40,
		QteFailed = 0x80,
		QteSucceeded = 0x100,
		LiftCompleted = 0x200
	}

	private enum AMBGOGHCGGJ
	{
		None,
		Lifting,
		Exhausted,
		Lowering
	}

	public DEKMCBGGKNC ActiveLocation;

	public bool IsCommander;

	public uint NpcId;

	public uint NpcSkinId;

	public uint NpcConfigId;

	public MADOOIHADMB ConfigData;

	private Animator JODIKCJCEIP;

	private GameObject AGCEPFJJHKK;

	private GameObject KCHPAHOBHMJ;

	public const float PressCd = 0.05f;

	public const float NpcLowerDuration = 1.5f;

	public const float PlayerValidOperationTimeout = 5.84f;

	public const float NpcLift1AnimationDuration = 1.25f;

	public const float NpcLift2AnimationDuration = 1.4f;

	public const float EndAnimationDuration = 6f;

	public const string PlayStartTrigger = "playStart";

	public const string PlaySuccessTrigger = "playSuccess";

	public const string PlayFailTrigger = "playFail";

	public const string StartQteTrigger = "startQte";

	public const string FailQteTrigger = "failQte";

	public const string SuccessQteTrigger = "successQte";

	public const string PlayEndTrigger = "playEnd";

	public const string LiftSpeedParameter = "liftSpeed";

	public const string IdleStateName = "Base Layer.idle";

	[CompilerGenerated]
	private uint ELEDGIPCAIN__BackingField;

	[CompilerGenerated]
	private uint KHEHCIDKIJB__BackingField;

	[CompilerGenerated]
	private uint PNKLGPPAIKJ__BackingField;

	[CompilerGenerated]
	private uint LOGIEDGDMHA__BackingField;

	[CompilerGenerated]
	private uint HCAHIEFKDKN__BackingField;

	[CompilerGenerated]
	private uint BHNIFMIJOEJ__BackingField;

	[CompilerGenerated]
	private bool HNCOBADFNGD__BackingField;

	[CompilerGenerated]
	private MABLODDFJLD JOCBAGKNCNG__BackingField;

	[CompilerGenerated]
	private bool FOJJBPIKGGJ__BackingField;

	private uint EAIOPABDPLC;

	private uint JIOKLKEBCHO;

	private float LEKHFNCNLHE;

	private float ELBELKBKMFL;

	private float AGLFHEMNJJO;

	private readonly List<uint> APMPFOPFGHD = new List<uint>();

	private readonly List<ulong> EMPLBMBIEIC = new List<ulong>();

	private AMBGOGHCGGJ GPPONAHFOBP;

	private float OHBCAHOELCL;

	public float npcLiftDuration;

	private bool IHJCPCBGLKB;

	private uint ACKIMFBHHGA;

	public uint npcExhaustionRate;

	public uint npcExhaustionFinishRate;

	private ulong MFPPFEBFDFP;

	private ulong NELBBCPBHEN;

	private float BOPMCNODIME = 1f;

	private bool KMLKMCNKPJB;

	private float FCIHJCMBGCD;

	private bool AKMJKDLCKNL;

	private bool AOCNBKKFONF;

	private static readonly string[] JLOGLAPKAFC = new string[7] { "playStart", "playSuccess", "playFail", "startQte", "failQte", "successQte", "playEnd" };

	public uint OOPCDMFNNIE
	{
		[CompilerGenerated]
		get
		{
			return ELEDGIPCAIN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ELEDGIPCAIN__BackingField = value;
		}
	}

	public uint GJAJLBEIINB
	{
		[CompilerGenerated]
		get
		{
			return KHEHCIDKIJB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KHEHCIDKIJB__BackingField = value;
		}
	}

	public uint JANHMLAIJJI
	{
		[CompilerGenerated]
		get
		{
			return PNKLGPPAIKJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PNKLGPPAIKJ__BackingField = value;
		}
	}

	public uint PBKMGKEMCOL
	{
		[CompilerGenerated]
		get
		{
			return LOGIEDGDMHA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LOGIEDGDMHA__BackingField = value;
		}
	}

	public uint GEMHMLNFOOP
	{
		[CompilerGenerated]
		get
		{
			return HCAHIEFKDKN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HCAHIEFKDKN__BackingField = value;
		}
	}

	public uint OAAAPDFFEHL
	{
		[CompilerGenerated]
		get
		{
			return BHNIFMIJOEJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BHNIFMIJOEJ__BackingField = value;
		}
	}

	public bool KGJLKJALOBH
	{
		[CompilerGenerated]
		get
		{
			return HNCOBADFNGD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HNCOBADFNGD__BackingField = value;
		}
	}

	public MABLODDFJLD CFIILEICLIP
	{
		[CompilerGenerated]
		get
		{
			return JOCBAGKNCNG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JOCBAGKNCNG__BackingField = value;
		}
	}

	public bool NIBDMMFAKOB
	{
		[CompilerGenerated]
		get
		{
			return FOJJBPIKGGJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FOJJBPIKGGJ__BackingField = value;
		}
	}

	public bool CPCMHAGKIFJ
	{
		get
		{
			if (NIBDMMFAKOB && KGJLKJALOBH)
			{
				return GPPONAHFOBP == AMBGOGHCGGJ.Exhausted;
			}
			return false;
		}
	}

	public bool DIEJKKBHFAI => !AKMJKDLCKNL;

	public float ECHJNOAGCNF => npcLiftDuration * 0.5f;

	public float CCDBNABFCOC
	{
		get
		{
			if (!KGJLKJALOBH)
			{
				return 0f;
			}
			return Mathf.Max(0f, FEEPAKHACMJ() - AGLFHEMNJJO);
		}
	}

	public float HIHDALFAEHE => FEEPAKHACMJ();

	private void BNPBEILMIBF(float PHLIBECGKMO)
	{
		LEKHFNCNLHE = Mathf.Max(0f, LEKHFNCNLHE - PHLIBECGKMO);
		ELBELKBKMFL = Mathf.Max(0f, ELBELKBKMFL - PHLIBECGKMO);
	}

	public void JHAGPBNHGGL()
	{
		MEONECIEOAI();
		OPFPLPOGLPG();
		if (!(JODIKCJCEIP == null) && !(JODIKCJCEIP.runtimeAnimatorController == null))
		{
			JODIKCJCEIP.Play("Base Layer.idle", 0, 0f);
			if (JODIKCJCEIP.isActiveAndEnabled)
			{
				JODIKCJCEIP.Update(0f);
			}
		}
	}

	protected virtual void Awake()
	{
		JODIKCJCEIP = GetComponent<Animator>();
		if (JODIKCJCEIP != null)
		{
			BOPMCNODIME = JODIKCJCEIP.speed;
		}
	}

	private bool BAKMEKFLDBG()
	{
		DFEGBMGKMLP dFEGBMGKMLP = NBNIDKMHOMD.JHJBAOOLLJJ;
		if (OOPCDMFNNIE <= dFEGBMGKMLP.FBLAEKEFODC)
		{
			return false;
		}
		if (((GJAJLBEIINB >= JANHMLAIJJI) ? (GJAJLBEIINB - JANHMLAIJJI) : (JANHMLAIJJI - GJAJLBEIINB)) < dFEGBMGKMLP.CBEMMDIDLLP)
		{
			return false;
		}
		uint num = Math.Min(1000u, dFEGBMGKMLP.MGAJOBBGHAJ);
		if (num < 1000)
		{
			if (num != 0)
			{
				return UnityEngine.Random.Range(0, 1000) < (int)num;
			}
			return false;
		}
		return true;
	}

	private static uint AAJHCMLMCDO(uint IMBDBDFDNLH, uint MFMPDBIDNDE)
	{
		if (IMBDBDFDNLH <= MFMPDBIDNDE)
		{
			return 0u;
		}
		return IMBDBDFDNLH - MFMPDBIDNDE;
	}

	private void DPAEFJIFNKO(MABLODDFJLD MNCOIDGOGDB)
	{
		KGJLKJALOBH = true;
		OAAAPDFFEHL = 0u;
		AGLFHEMNJJO = 0f;
		if (GJAJLBEIINB == JANHMLAIJJI)
		{
			CFIILEICLIP = MNCOIDGOGDB;
		}
		else
		{
			CFIILEICLIP = ((GJAJLBEIINB <= JANHMLAIJJI) ? MABLODDFJLD.Right : MABLODDFJLD.Left);
		}
	}

	private BCLAMBNBHFH OANDICLBOFC(bool JMBKMHAJEHE, float DDEKBHILLKA)
	{
		OOPCDMFNNIE = DCLDOCOJHAE(OOPCDMFNNIE, 1u);
		ACKIMFBHHGA = DCLDOCOJHAE(ACKIMFBHHGA, 1u);
		AEOMEBCPNPP(DDEKBHILLKA);
		if (!JMBKMHAJEHE)
		{
			return BCLAMBNBHFH.LiftCompleted;
		}
		return BCLAMBNBHFH.QteSucceeded;
	}

	public BCLAMBNBHFH KDHGKJHDPLI(float PHLIBECGKMO)
	{
		return KAFNPPDBJFA(PHLIBECGKMO);
	}

	private float FEEPAKHACMJ()
	{
		if (NIBDMMFAKOB)
		{
			return NBNIDKMHOMD.JHJBAOOLLJJ.IBPHOMIAKAM;
		}
		if (IsCommander || ConfigData == null)
		{
			return NBNIDKMHOMD.JHJBAOOLLJJ.IBPHOMIAKAM;
		}
		return Mathf.Max(0f, (float)ConfigData.DJODKOPFLNP);
	}

	private BCLAMBNBHFH PHGBLKGCOFD(float PHLIBECGKMO)
	{
		OHBCAHOELCL += PHLIBECGKMO;
		if (!IHJCPCBGLKB && OHBCAHOELCL >= npcLiftDuration * 0.5f)
		{
			IHJCPCBGLKB = true;
			if (OOPCDMFNNIE > NBNIDKMHOMD.JHJBAOOLLJJ.FBLAEKEFODC)
			{
				if (FOPFCFOHMHL(npcExhaustionRate))
				{
					float dOKPCFIJHEH = Mathf.Max(0f, OHBCAHOELCL - npcLiftDuration * 0.5f);
					npcExhaustionRate = JFGHNAPACMA(ConfigData.EOJIEBINPCP);
					JNKFAICCPDB(dOKPCFIJHEH);
					return BCLAMBNBHFH.QteStarted;
				}
				npcExhaustionRate = JFGHNAPACMA(DCLDOCOJHAE(npcExhaustionRate, ConfigData.FEDHJICGDNC));
			}
			return BCLAMBNBHFH.LiftSecondHalfStarted;
		}
		if (OHBCAHOELCL < npcLiftDuration)
		{
			return BCLAMBNBHFH.None;
		}
		float dDEKBHILLKA = Mathf.Max(0f, OHBCAHOELCL - npcLiftDuration);
		return OANDICLBOFC(JMBKMHAJEHE: false, dDEKBHILLKA);
	}

	private bool APJMIBMMNDF(MABLODDFJLD JHFANBOIACB)
	{
		if (JHFANBOIACB == MABLODDFJLD.Left)
		{
			if (LEKHFNCNLHE > 0f)
			{
				return false;
			}
			LEKHFNCNLHE = 0.05f;
		}
		else
		{
			if (ELBELKBKMFL > 0f)
			{
				return false;
			}
			ELBELKBKMFL = 0.05f;
		}
		return true;
	}

	public void NPJHIOGNEFB()
	{
		OLJFNHFKLOB();
		GPPONAHFOBP = AMBGOGHCGGJ.None;
		KGJLKJALOBH = false;
		AKMJKDLCKNL = true;
		MEONECIEOAI();
		OPFPLPOGLPG();
		PJHMCFBAKIC("playEnd");
	}

	public BCLAMBNBHFH FOIEJLFAOEF(MABLODDFJLD JHFANBOIACB)
	{
		if (!DIEJKKBHFAI || KGJLKJALOBH || !APJMIBMMNDF(JHFANBOIACB))
		{
			return BCLAMBNBHFH.None;
		}
		BCLAMBNBHFH bCLAMBNBHFH = BCLAMBNBHFH.Pressed1;
		if (!KMLKMCNKPJB)
		{
			KMLKMCNKPJB = true;
			FCIHJCMBGCD = 0f;
			bCLAMBNBHFH |= BCLAMBNBHFH.LiftStarted;
		}
		if (JHFANBOIACB == MABLODDFJLD.Left)
		{
			GJAJLBEIINB++;
			EAIOPABDPLC++;
		}
		else
		{
			JANHMLAIJJI++;
			JIOKLKEBCHO++;
		}
		if (EAIOPABDPLC != 0 && JIOKLKEBCHO != 0)
		{
			EAIOPABDPLC--;
			JIOKLKEBCHO--;
			PBKMGKEMCOL++;
			FCIHJCMBGCD = 0f;
		}
		if (PBKMGKEMCOL >= GEMHMLNFOOP)
		{
			return bCLAMBNBHFH | HEIGHNNEOPG();
		}
		if (BAKMEKFLDBG())
		{
			DPAEFJIFNKO(JHFANBOIACB);
			return bCLAMBNBHFH | BCLAMBNBHFH.QteStarted;
		}
		return bCLAMBNBHFH;
	}

	public void KPCBIGPMEIM()
	{
		Transform[] componentsInChildren = GetComponentsInChildren<Transform>();
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		int num = 2;
		Transform[] array = componentsInChildren;
		foreach (Transform transform in array)
		{
			if (transform.name == "Cloth_L01")
			{
				gameObject = transform.gameObject;
				num--;
			}
			if (transform.name == "Cloth_R01")
			{
				gameObject2 = transform.gameObject;
				num--;
			}
			if (num <= 0)
			{
				break;
			}
		}
		if (num <= 0)
		{
			AGCEPFJJHKK = NBNIDKMHOMD.GEDLEHMGMEM("Lobby_Bench_Left_Arm_Fitnessgame");
			AGCEPFJJHKK.transform.SetParent(gameObject.transform);
			AGCEPFJJHKK.transform.localPosition = Vector3.zero;
			AGCEPFJJHKK.transform.localEulerAngles = Vector3.zero;
			KCHPAHOBHMJ = NBNIDKMHOMD.GEDLEHMGMEM("Lobby_Bench_Right_Arm_Fitnessgame");
			KCHPAHOBHMJ.transform.SetParent(gameObject2.transform);
			KCHPAHOBHMJ.transform.localPosition = Vector3.zero;
			KCHPAHOBHMJ.transform.localEulerAngles = Vector3.zero;
			OLJFNHFKLOB();
		}
	}

	private void AEOMEBCPNPP(float DOKPCFIJHEH = 0f)
	{
		GPPONAHFOBP = AMBGOGHCGGJ.Lowering;
		OHBCAHOELCL = Mathf.Max(0f, DOKPCFIJHEH);
		KGJLKJALOBH = false;
		OAAAPDFFEHL = 0u;
		AGLFHEMNJJO = 0f;
		OLJFNHFKLOB();
	}

	private static bool FOPFCFOHMHL(uint AIJFCOCOIDE)
	{
		AIJFCOCOIDE = JFGHNAPACMA(AIJFCOCOIDE);
		if (AIJFCOCOIDE < 1000)
		{
			if (AIJFCOCOIDE != 0)
			{
				return UnityEngine.Random.Range(0, 1000) < (int)AIJFCOCOIDE;
			}
			return false;
		}
		return true;
	}

	public BCLAMBNBHFH OAHENJAAGFI(MABLODDFJLD JHFANBOIACB)
	{
		if (!DIEJKKBHFAI || !CPCMHAGKIFJ || JHFANBOIACB != CFIILEICLIP || !APJMIBMMNDF(JHFANBOIACB))
		{
			return BCLAMBNBHFH.None;
		}
		OAAAPDFFEHL++;
		if (OAAAPDFFEHL >= NBNIDKMHOMD.JHJBAOOLLJJ.DBNNFGMOLGI)
		{
			return OANDICLBOFC(JMBKMHAJEHE: true, 0f);
		}
		return BCLAMBNBHFH.QtePressed;
	}

	public void LLCFHNLCHIG()
	{
		OLJFNHFKLOB();
		OOPCDMFNNIE = 0u;
		GEMHMLNFOOP = NBNIDKMHOMD.JHJBAOOLLJJ.BJBAPBKPOFJ;
		LEKHFNCNLHE = 0f;
		ELBELKBKMFL = 0f;
		AKMJKDLCKNL = false;
		AOCNBKKFONF = false;
		CBEFGPMMILE();
		BJJODOGAFLA();
		NGINBFDBMOG();
		JHAGPBNHGGL();
	}

	private bool GEDNFICIEKH()
	{
		if (JODIKCJCEIP != null && JODIKCJCEIP.runtimeAnimatorController != null && !JODIKCJCEIP.IsInTransition(0))
		{
			return JODIKCJCEIP.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.idle");
		}
		return false;
	}

	private void CBEFGPMMILE()
	{
		APMPFOPFGHD.Clear();
		EMPLBMBIEIC.Clear();
		DFEGBMGKMLP dFEGBMGKMLP = NBNIDKMHOMD.JHJBAOOLLJJ;
		if (dFEGBMGKMLP.OECCHKMJEJO.Count == 0)
		{
			return;
		}
		uint num = dFEGBMGKMLP.OECCHKMJEJO[0];
		uint num2 = ((dFEGBMGKMLP.OECCHKMJEJO.Count > 1) ? dFEGBMGKMLP.OECCHKMJEJO[1] : num);
		if (num > num2)
		{
			uint num3 = num;
			num = num2;
			num2 = num3;
		}
		uint num4 = num;
		while (true)
		{
			APMPFOPFGHD.Add(num4);
			EMPLBMBIEIC.Add(dFEGBMGKMLP.CPKKLOMMMDN);
			if (num4 != num2 && num4 != uint.MaxValue)
			{
				num4++;
				continue;
			}
			break;
		}
	}

	private BCLAMBNBHFH HEIGHNNEOPG(BCLAMBNBHFH PLDNADKNAIA = BCLAMBNBHFH.LiftCompleted)
	{
		OOPCDMFNNIE++;
		GEMHMLNFOOP = DCLDOCOJHAE(GEMHMLNFOOP, HOPPJGNKIAE());
		BJJODOGAFLA();
		IHADBMHAPBF();
		return PLDNADKNAIA;
	}

	private void HJIFEDALIMD(float DOKPCFIJHEH = 0f)
	{
		GPPONAHFOBP = AMBGOGHCGGJ.Lifting;
		OHBCAHOELCL = Mathf.Max(0f, DOKPCFIJHEH);
		IHJCPCBGLKB = false;
		KGJLKJALOBH = false;
		OAAAPDFFEHL = 0u;
		AGLFHEMNJJO = 0f;
		CFIILEICLIP = MABLODDFJLD.Left;
		double num = ConfigData.FLLCKEAKHNF + ConfigData.JEJJIAIFELK * (double)ACKIMFBHHGA;
		npcLiftDuration = Mathf.Max(0f, (float)num);
	}

	private void IHADBMHAPBF()
	{
		AKMJKDLCKNL = JODIKCJCEIP != null && JODIKCJCEIP.runtimeAnimatorController != null;
		AOCNBKKFONF = AKMJKDLCKNL && !GEDNFICIEKH();
	}

	public void BFIMFLGAOEP(bool DOPNDNCHIAB)
	{
		NIBDMMFAKOB = !IsCommander & DOPNDNCHIAB;
	}

	private MABLODDFJLD LODDEBLONDL()
	{
		ulong num = DCLDOCOJHAE(MFPPFEBFDFP, NELBBCPBHEN);
		MABLODDFJLD mABLODDFJLD = (((num != 0L) ? (!((double)UnityEngine.Random.value * (double)num < (double)MFPPFEBFDFP)) : (UnityEngine.Random.Range(0, 2) != 0)) ? MABLODDFJLD.Right : MABLODDFJLD.Left);
		ulong num2 = ConfigData.HIFFCBEGEMH;
		ulong jMDAEMJEBLN = ConfigData.AGKFGDMFKDA;
		if (mABLODDFJLD == MABLODDFJLD.Left)
		{
			MFPPFEBFDFP = num2;
			NELBBCPBHEN = DCLDOCOJHAE(NELBBCPBHEN, jMDAEMJEBLN);
		}
		else
		{
			NELBBCPBHEN = num2;
			MFPPFEBFDFP = DCLDOCOJHAE(MFPPFEBFDFP, jMDAEMJEBLN);
		}
		return mABLODDFJLD;
	}

	public BCLAMBNBHFH LLOPIMFAIPN(MABLODDFJLD JHFANBOIACB)
	{
		if (!DIEJKKBHFAI || !KGJLKJALOBH || JHFANBOIACB != CFIILEICLIP || !APJMIBMMNDF(JHFANBOIACB))
		{
			return BCLAMBNBHFH.None;
		}
		OAAAPDFFEHL++;
		if (OAAAPDFFEHL >= NBNIDKMHOMD.JHJBAOOLLJJ.DBNNFGMOLGI)
		{
			return HEIGHNNEOPG(BCLAMBNBHFH.QteSucceeded);
		}
		return BCLAMBNBHFH.QtePressed;
	}

	private uint HOPPJGNKIAE()
	{
		if (APMPFOPFGHD.Count == 0)
		{
			return 0u;
		}
		ulong num = 0uL;
		for (int i = 0; i < EMPLBMBIEIC.Count; i++)
		{
			num = DCLDOCOJHAE(num, EMPLBMBIEIC.get_Item(i));
		}
		int num2;
		if (num == 0L)
		{
			num2 = UnityEngine.Random.Range(0, APMPFOPFGHD.Count);
		}
		else
		{
			double num3 = (double)UnityEngine.Random.value * (double)num;
			ulong num4 = 0uL;
			num2 = APMPFOPFGHD.Count - 1;
			for (int j = 0; j < EMPLBMBIEIC.Count; j++)
			{
				num4 = DCLDOCOJHAE(num4, EMPLBMBIEIC.get_Item(j));
				if (num3 < (double)num4)
				{
					num2 = j;
					break;
				}
			}
		}
		DFEGBMGKMLP dFEGBMGKMLP = NBNIDKMHOMD.JHJBAOOLLJJ;
		for (int k = 0; k < EMPLBMBIEIC.Count; k++)
		{
			EMPLBMBIEIC.set_Item(k, (k == num2) ? dFEGBMGKMLP.CPKKLOMMMDN : DCLDOCOJHAE(EMPLBMBIEIC.get_Item(k), dFEGBMGKMLP.EDBPEGCHBPH));
		}
		return APMPFOPFGHD.get_Item(num2);
	}

	public void JJAOIBHCNFJ()
	{
		if (AGCEPFJJHKK != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AGCEPFJJHKK);
		}
		if (KCHPAHOBHMJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KCHPAHOBHMJ);
		}
	}

	public void PJHMCFBAKIC(string ADFAFGDMBLM)
	{
		if (!(JODIKCJCEIP == null) && !(JODIKCJCEIP.runtimeAnimatorController == null))
		{
			JODIKCJCEIP.ResetTrigger(ADFAFGDMBLM);
			JODIKCJCEIP.SetTrigger(ADFAFGDMBLM);
		}
	}

	public void HBGHGKJEBNF()
	{
		LLCFHNLCHIG();
	}

	private bool HCEIAFOLICC()
	{
		if (!(JODIKCJCEIP == null) && !(JODIKCJCEIP.runtimeAnimatorController == null))
		{
			return GEDNFICIEKH();
		}
		return true;
	}

	public void MEONECIEOAI()
	{
		if (!(JODIKCJCEIP == null))
		{
			JODIKCJCEIP.speed = BOPMCNODIME;
			if (JODIKCJCEIP.runtimeAnimatorController != null)
			{
				JODIKCJCEIP.SetFloat("liftSpeed", 1f);
			}
		}
	}

	public void KNMFCMEBLPC(bool FMMBNIDCIAG)
	{
		OLJFNHFKLOB();
		if (FMMBNIDCIAG)
		{
			KCHPAHOBHMJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			AGCEPFJJHKK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void BJJODOGAFLA()
	{
		GJAJLBEIINB = 0u;
		JANHMLAIJJI = 0u;
		PBKMGKEMCOL = 0u;
		EAIOPABDPLC = 0u;
		JIOKLKEBCHO = 0u;
		OAAAPDFFEHL = 0u;
		KGJLKJALOBH = false;
		CFIILEICLIP = MABLODDFJLD.Left;
		AGLFHEMNJJO = 0f;
		KMLKMCNKPJB = false;
		FCIHJCMBGCD = 0f;
	}

	private BCLAMBNBHFH IJFPNDOADFD(float PHLIBECGKMO)
	{
		AGLFHEMNJJO += PHLIBECGKMO;
		float num = FEEPAKHACMJ();
		if (AGLFHEMNJJO < num)
		{
			return BCLAMBNBHFH.None;
		}
		float num2 = Mathf.Max(0f, AGLFHEMNJJO - num);
		if (NIBDMMFAKOB)
		{
			AEOMEBCPNPP(num2);
			return BCLAMBNBHFH.QteFailed;
		}
		if (FOPFCFOHMHL(npcExhaustionFinishRate))
		{
			npcExhaustionFinishRate = AAJHCMLMCDO(npcExhaustionFinishRate, ConfigData.OEFHGFIKIKG);
			return OANDICLBOFC(JMBKMHAJEHE: true, num2);
		}
		AEOMEBCPNPP(num2);
		return BCLAMBNBHFH.QteFailed;
	}

	public BCLAMBNBHFH DHIBHHJDLNL(float PHLIBECGKMO)
	{
		if (ConfigData == null || PHLIBECGKMO <= 0f)
		{
			return BCLAMBNBHFH.None;
		}
		BNPBEILMIBF(PHLIBECGKMO);
		return GPPONAHFOBP switch
		{
			AMBGOGHCGGJ.Lifting => PHGBLKGCOFD(PHLIBECGKMO), 
			AMBGOGHCGGJ.Exhausted => IJFPNDOADFD(PHLIBECGKMO), 
			AMBGOGHCGGJ.Lowering => DMDCLJMFFIM(PHLIBECGKMO), 
			_ => BCLAMBNBHFH.None, 
		};
	}

	public void OPFPLPOGLPG()
	{
		if (!(JODIKCJCEIP == null) && !(JODIKCJCEIP.runtimeAnimatorController == null))
		{
			for (int i = 0; i < JLOGLAPKAFC.Length; i++)
			{
				JODIKCJCEIP.ResetTrigger(JLOGLAPKAFC[i]);
			}
		}
	}

	public void MKOJLJMCPPG(DEKMCBGGKNC ACIHOBDBCPO, uint CLJKOPMDEHI, uint HLPMAFDALCN, uint OMCILECADGD)
	{
		ActiveLocation = ACIHOBDBCPO;
		IsCommander = false;
		NpcId = CLJKOPMDEHI;
		NpcSkinId = HLPMAFDALCN;
		NpcConfigId = OMCILECADGD;
		ConfigData = LKPKEOCIFAI.EBHEDKLAILK.GetDataById(OMCILECADGD);
		JODIKCJCEIP.SetBool("isCommander", value: false);
		KPCBIGPMEIM();
	}

	private BCLAMBNBHFH KAFNPPDBJFA(float PHLIBECGKMO)
	{
		BNPBEILMIBF(PHLIBECGKMO);
		if (AKMJKDLCKNL)
		{
			KHCLFOFFJIG();
			return BCLAMBNBHFH.None;
		}
		if (KGJLKJALOBH)
		{
			AGLFHEMNJJO += PHLIBECGKMO;
			if (AGLFHEMNJJO < (float)NBNIDKMHOMD.JHJBAOOLLJJ.IBPHOMIAKAM)
			{
				return BCLAMBNBHFH.None;
			}
			BJJODOGAFLA();
			IHADBMHAPBF();
			return BCLAMBNBHFH.QteFailed;
		}
		if (!KMLKMCNKPJB)
		{
			return BCLAMBNBHFH.None;
		}
		FCIHJCMBGCD += PHLIBECGKMO;
		if (FCIHJCMBGCD < 5.84f)
		{
			return BCLAMBNBHFH.None;
		}
		BJJODOGAFLA();
		IHADBMHAPBF();
		return BCLAMBNBHFH.LiftFailed;
	}

	public void OLJFNHFKLOB()
	{
		AGCEPFJJHKK.KJKHOEOBEPE(JLDANEKNAAH: false);
		KCHPAHOBHMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private static ulong DCLDOCOJHAE(ulong NHJNGLOHMJF, ulong JMDAEMJEBLN)
	{
		if ((ulong)(-1L - (long)NHJNGLOHMJF) >= JMDAEMJEBLN)
		{
			return NHJNGLOHMJF + JMDAEMJEBLN;
		}
		return ulong.MaxValue;
	}

	private void NGINBFDBMOG()
	{
		GPPONAHFOBP = AMBGOGHCGGJ.None;
		OHBCAHOELCL = 0f;
		npcLiftDuration = 0f;
		IHJCPCBGLKB = false;
		ACKIMFBHHGA = 0u;
		npcExhaustionRate = 0u;
		npcExhaustionFinishRate = 0u;
		MFPPFEBFDFP = 0uL;
		NELBBCPBHEN = 0uL;
		if (!IsCommander && ConfigData != null)
		{
			npcExhaustionRate = JFGHNAPACMA(ConfigData.EOJIEBINPCP);
			npcExhaustionFinishRate = JFGHNAPACMA(ConfigData.DBELKBKEPJK);
			MFPPFEBFDFP = ConfigData.HIFFCBEGEMH;
			NELBBCPBHEN = ConfigData.HIFFCBEGEMH;
			HJIFEDALIMD();
		}
	}

	private void JNKFAICCPDB(float DOKPCFIJHEH)
	{
		GPPONAHFOBP = AMBGOGHCGGJ.Exhausted;
		OHBCAHOELCL = 0f;
		KGJLKJALOBH = true;
		OAAAPDFFEHL = 0u;
		AGLFHEMNJJO = Mathf.Max(0f, DOKPCFIJHEH);
		CFIILEICLIP = LODDEBLONDL();
		KNMFCMEBLPC(CFIILEICLIP == MABLODDFJLD.Left);
	}

	private static uint JFGHNAPACMA(uint AIJFCOCOIDE)
	{
		return Math.Min(1000u, AIJFCOCOIDE);
	}

	private BCLAMBNBHFH DMDCLJMFFIM(float PHLIBECGKMO)
	{
		OHBCAHOELCL += PHLIBECGKMO;
		if (OHBCAHOELCL < 1.5f || !HCEIAFOLICC())
		{
			return BCLAMBNBHFH.None;
		}
		HJIFEDALIMD();
		return BCLAMBNBHFH.LiftStarted;
	}

	private void KHCLFOFFJIG()
	{
		if (JODIKCJCEIP == null || JODIKCJCEIP.runtimeAnimatorController == null)
		{
			AKMJKDLCKNL = false;
			AOCNBKKFONF = false;
		}
		else if (!GEDNFICIEKH())
		{
			AOCNBKKFONF = true;
		}
		else if (AOCNBKKFONF)
		{
			AKMJKDLCKNL = false;
			AOCNBKKFONF = false;
		}
	}

	public void FGNKFNPEHPL()
	{
		ActiveLocation = DEKMCBGGKNC.P1;
		IsCommander = true;
		NpcId = NBNIDKMHOMD.JADONKPCMIH;
		JODIKCJCEIP.SetBool("isCommander", value: true);
		KPCBIGPMEIM();
	}

	private static uint DCLDOCOJHAE(uint NHJNGLOHMJF, uint JMDAEMJEBLN)
	{
		ulong num = (ulong)NHJNGLOHMJF + (ulong)JMDAEMJEBLN;
		if (num <= uint.MaxValue)
		{
			return (uint)num;
		}
		return uint.MaxValue;
	}

	public void FJPDEGLGFDD(float GMLNMKJCLGK)
	{
		if (!(JODIKCJCEIP == null) && !(JODIKCJCEIP.runtimeAnimatorController == null))
		{
			JODIKCJCEIP.speed = BOPMCNODIME;
			JODIKCJCEIP.SetFloat("liftSpeed", Mathf.Max(0f, GMLNMKJCLGK));
		}
	}
}
