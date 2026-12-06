using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class BKHADHNCDGC
{
	[CompilerGenerated]
	private GameObject ENMMLCDMEDF__BackingField;

	private LODCustomGroup MCJFBKBCHEO;

	private DitherSetting CLCKNOFMHBK;

	[CompilerGenerated]
	private HGMCBKNLAEM JOEAHPKNLIK__BackingField;

	private uint MHFHLMFAAJM;

	private ulong KIKJMPMHBMG;

	private Action OBHNFIAFAPM;

	private static string GPICKNPKOAC = "WeaponTransformRoot";

	private static string MHCMDHDAFIP = "lgp_axis";

	private Transform PDNLFIBNOCF;

	public bool NHGDIHHMLJG;

	private int LBGMHGEAEED;

	private bool FMOPCBHNLJO;

	public GameObject CKJBIFNNFPL
	{
		[CompilerGenerated]
		get
		{
			return ENMMLCDMEDF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ENMMLCDMEDF__BackingField = value;
		}
	}

	public HGMCBKNLAEM HGMCBKNLAEM
	{
		[CompilerGenerated]
		get
		{
			return JOEAHPKNLIK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JOEAHPKNLIK__BackingField = value;
		}
	}

	public ulong HOHEFNPLCLH => KIKJMPMHBMG;

	public BKHADHNCDGC()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void AKOCIMNBJNM(PFINFPEHDME PLDNADKNAIA)
	{
		if (PLDNADKNAIA.FFLPOHGNOJL)
		{
			CKJBIFNNFPL = PLDNADKNAIA.LIAEABPMINF;
			MCJFBKBCHEO = PLDNADKNAIA.PLPGAAFDHAB;
			FMOPCBHNLJO = true;
			MCJFBKBCHEO.FOILKELLMPC(LBGMHGEAEED, EEHMCOEDBDI: true, COCPLDFPOOD: true);
			KBEBLHEANKM.CKHENGIOEJI(CKJBIFNNFPL.transform, Singleton<KELJMBAIJAC>.Instance.OJJJOPJGOKG);
			CLCKNOFMHBK = CKJBIFNNFPL.GGIKAPJFCNL<DitherSetting>();
			if (NHGDIHHMLJG)
			{
				BNBIEELLEML.GEFDPHEJLLL(MCJFBKBCHEO);
			}
			string text = GPICKNPKOAC + "/" + CKJBIFNNFPL.name + "/" + MHCMDHDAFIP;
			Transform transform = CKJBIFNNFPL.transform.Find(MHCMDHDAFIP);
			if (null == transform)
			{
				Debug.LogError("整备室武器上并没有路径为" + text + "的骨骼，使用(0, 0, 0)作为初始位移");
			}
			else
			{
				PDNLFIBNOCF = transform;
			}
			KNAHOFPMELB();
			AEDEJKKCFFN();
			OBHNFIAFAPM?.Invoke();
		}
	}

	public void BODIFNDGEAL(bool HAGLNLAFGNA)
	{
		CKJBIFNNFPL.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	public void AEDEJKKCFFN()
	{
		if (null != PDNLFIBNOCF)
		{
			Vector3 localPosition = PDNLFIBNOCF.localPosition;
			localPosition.z = 0f;
			CKJBIFNNFPL.transform.localPosition -= localPosition;
		}
	}

	public void KFJFBELENCE(HGMCBKNLAEM EGPCDADEGAM, bool NHGDIHHMLJG)
	{
		HGMCBKNLAEM = EGPCDADEGAM;
		this.NHGDIHHMLJG = NHGDIHHMLJG;
		BBBIGMGAPPH(EGPCDADEGAM, AGGNPJAKJAE: false);
	}

	public void MHOIIHCOJJF(ulong EICKOKPLAJM)
	{
		KIKJMPMHBMG = EICKOKPLAJM;
	}

	public void GCOIBHGFMOC()
	{
		if (null != CKJBIFNNFPL)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CKJBIFNNFPL);
		}
	}

	public void BHAFOGOABKI(bool HAGLNLAFGNA)
	{
		Singleton<KELJMBAIJAC>.Instance.ELCIPODFKEJ(CLCKNOFMHBK, HAGLNLAFGNA);
	}

	public void IMAFKNMGHDK(HGMCBKNLAEM EGPCDADEGAM, bool NHGDIHHMLJG, Action OBHNFIAFAPM)
	{
		HGMCBKNLAEM = EGPCDADEGAM;
		this.NHGDIHHMLJG = NHGDIHHMLJG;
		this.OBHNFIAFAPM = OBHNFIAFAPM;
		BBBIGMGAPPH(EGPCDADEGAM, AGGNPJAKJAE: true);
	}

	private async void BBBIGMGAPPH(HGMCBKNLAEM EGPCDADEGAM, bool AGGNPJAKJAE)
	{
		HGMCBKNLAEM eGPCDADEGAM = new HGMCBKNLAEM(EGPCDADEGAM);
		BBPNDDICLAP bBPNDDICLAP = EKKKPNLJHHA.HKLKNDGMIDF(NGPFJAOCAOD.WeaponShow, null, eGPCDADEGAM);
		bBPNDDICLAP.IBDCOGICIAG = (LBGMHGEAEED = (NHGDIHHMLJG ? 1 : 0));
		bBPNDDICLAP.GNKDFOFLION = NHGDIHHMLJG;
		bBPNDDICLAP.FMBALMEJHFD = NHGDIHHMLJG;
		bBPNDDICLAP.IDNEKIDAJPJ = AGGNPJAKJAE;
		AKOCIMNBJNM(await bBPNDDICLAP.MJPFBJJGMND());
	}

	public void Update()
	{
	}

	public void KNAHOFPMELB()
	{
		uint key = HGMCBKNLAEM.JKBFIAPPDKF.PAPJDGEPNMB;
		if (LKPKEOCIFAI.BJMMMPMHJKI.JEHOPHKDJLF.TryGetValue(key, out var value))
		{
			float num = 10f * (float)value / 1000f;
			CKJBIFNNFPL.transform.localScale = new Vector3(num, num, num);
		}
	}
}
