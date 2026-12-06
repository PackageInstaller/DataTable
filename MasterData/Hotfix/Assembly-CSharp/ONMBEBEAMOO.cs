using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class ONMBEBEAMOO : IPCDJEOIKLI
{
	private CEMBAJAKNKC CPNBGPGEIDA;

	private readonly uint[] NAKJPFBOKOH;

	private long OBKMKGNHMNN;

	public bool FMPJKDLGEFN;

	[CompilerGenerated]
	private readonly int GOHIHKLAOFA__BackingField;

	[CompilerGenerated]
	private readonly bool OFCFPOPPIPP__BackingField;

	[CompilerGenerated]
	private readonly DFEIFKEFNDM OJGKGALPMMC__BackingField;

	[CompilerGenerated]
	private int FINOGNIHGAJ__BackingField;

	public long LPDNDMJNNMJ
	{
		get
		{
			return OBKMKGNHMNN;
		}
		set
		{
			OBKMKGNHMNN = value;
		}
	}

	public override bool DPGLIJKECEC
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid branch target*/;
		}
	}

	public bool AFFJPPPMDLD
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid branch target*/;
		}
	}

	public override int AGHNAALGNHN
	{
		[CompilerGenerated]
		get
		{
			return GOHIHKLAOFA__BackingField;
		}
	}

	public override bool CNLDHFJMBID
	{
		[CompilerGenerated]
		get
		{
			return OFCFPOPPIPP__BackingField;
		}
	}

	public override DFEIFKEFNDM GEHJGFLHBMA
	{
		[CompilerGenerated]
		get
		{
			return OJGKGALPMMC__BackingField;
		}
	}

	public override int JBAADMBMJJE
	{
		[CompilerGenerated]
		get
		{
			return FINOGNIHGAJ__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			FINOGNIHGAJ__BackingField = value;
		}
	}

	public override void FKPJDBCLCJD(List<uint> FNMKOGOHBDM, uint NJPNPGHBKHF = 0u)
	{
		if (FNMKOGOHBDM == null)
		{
			return;
		}
		FNMKOGOHBDM.Clear();
		if (FOJINIBHKDP())
		{
			int MDLJCPCEJCM = 0;
			int JNMGEKPDOCF = 0;
			CEMBAJAKNKC.KEIIBGGFMHC(CPNBGPGEIDA.CNBJIGCNCDL, ref MDLJCPCEJCM, ref JNMGEKPDOCF);
			for (int i = 0; i < CPNBGPGEIDA.KIGNHKAAOFE; i++)
			{
				int num = i + 1;
				NCNLJOAEJGK nCNLJOAEJGK = NLFNBAOCONH.KOABAJHAPNJ((ushort)(BHHDFGNPJGE.HMAFMFPMMAA - num * MDLJCPCEJCM), (ushort)(BHHDFGNPJGE.PDJKLHDPGMC - num * JNMGEKPDOCF));
				if ((BHHDFGNPJGE.BEKHOLNEJPB || nCNLJOAEJGK.HIIPEIBDAAI(BHHDFGNPJGE)) && NLFNBAOCONH.NDINPIDCIKK(nCNLJOAEJGK.GPNEDNDNELJ) && NLFNBAOCONH.BJLHJLFKMMM(nCNLJOAEJGK.GPNEDNDNELJ) && !nCNLJOAEJGK.LJENIPPOOHC && !nCNLJOAEJGK.AFLEEEPAHJC)
				{
					FNMKOGOHBDM.Add(nCNLJOAEJGK.GPNEDNDNELJ);
				}
			}
			return;
		}
		for (int j = 0; j < 4; j++)
		{
			int MDLJCPCEJCM2 = 0;
			int JNMGEKPDOCF2 = 0;
			CEMBAJAKNKC.KEIIBGGFMHC((HLMAJGIONKJ)j, ref MDLJCPCEJCM2, ref JNMGEKPDOCF2);
			for (int k = 0; k < CPNBGPGEIDA.KIGNHKAAOFE; k++)
			{
				int num2 = k + 1;
				NCNLJOAEJGK nCNLJOAEJGK2 = NLFNBAOCONH.KOABAJHAPNJ((ushort)(BHHDFGNPJGE.HMAFMFPMMAA - num2 * MDLJCPCEJCM2), (ushort)(BHHDFGNPJGE.PDJKLHDPGMC - num2 * JNMGEKPDOCF2));
				if ((BHHDFGNPJGE.BEKHOLNEJPB || nCNLJOAEJGK2.HIIPEIBDAAI(BHHDFGNPJGE)) && NLFNBAOCONH.NDINPIDCIKK(nCNLJOAEJGK2.GPNEDNDNELJ) && NLFNBAOCONH.BJLHJLFKMMM(nCNLJOAEJGK2.GPNEDNDNELJ) && !nCNLJOAEJGK2.LJENIPPOOHC && !nCNLJOAEJGK2.AFLEEEPAHJC)
				{
					FNMKOGOHBDM.Add(nCNLJOAEJGK2.GPNEDNDNELJ);
				}
			}
		}
	}

	public bool FOJINIBHKDP()
	{
		return CPNBGPGEIDA.BHCMJGBGEMG == PMMEGACFICO.InteractiveTrigger;
	}

	public override void MLAGAGELGDO()
	{
		base.MLAGAGELGDO();
		JPBLJEOBNPK();
		Singleton<MessageSystemEx>.Instance.SendMessage(221033u, AEMIODFJKKJ.JLJJLHALGAD);
	}

	public bool KOKIMEJPDIG(long MHEGKJCIAEF)
	{
		return LPDNDMJNNMJ == MHEGKJCIAEF;
	}

	public void JPBLJEOBNPK()
	{
		FCHGPGONDMM(KHDOHAOPMGH);
		Animator animator = AEMIODFJKKJ.EDKDAPFBELC<Animator>();
		if (animator != null)
		{
			animator.SetInteger("state", 0);
			animator.Rebind();
		}
	}

	public virtual void MPIMNEAIDHL(bool JMIBAFKJDJF)
	{
		GameObject gameObject = (GameObject)AEMIODFJKKJ.JLJJLHALGAD;
		if (gameObject != null)
		{
			Transform child = gameObject.transform.GetChild(0);
			if (child != null)
			{
				child.gameObject.SetActive(JMIBAFKJDJF);
			}
		}
	}

	public static int MNAFKMEDKMP(GOIOPNCBFHB GMHFCGJFKOB)
	{
		int result = 0;
		switch (GMHFCGJFKOB)
		{
		case GOIOPNCBFHB._0:
			result = 0;
			break;
		case GOIOPNCBFHB._90:
			result = 90;
			break;
		case GOIOPNCBFHB._180:
			result = 180;
			break;
		case GOIOPNCBFHB._270:
			result = 270;
			break;
		}
		return result;
	}

	public ONMBEBEAMOO(MLGCBFDMNPA LBAGFFMFJLC, long IHCHOJFOAAJ, uint JCMPGFFGENB, FEEBKCEFLHH EIGDNKPHKAF, GJIINNKMKIG MDOEPDEILIN)
		: base(LBAGFFMFJLC, IHCHOJFOAAJ, JCMPGFFGENB, EIGDNKPHKAF, MDOEPDEILIN)
	{
		CPNBGPGEIDA = MDOEPDEILIN.FHLAPELBAFM;
		if (CPNBGPGEIDA == null)
		{
			NAKJPFBOKOH = new uint[1];
			Debug.LogError("错误的配置数据");
			return;
		}
		OJGKGALPMMC__BackingField = LKPKEOCIFAI.BIMJHECMPCA.GetDataById(CPNBGPGEIDA.KMNKMNIONNC);
		NAKJPFBOKOH = new uint[MDOEPDEILIN.FHLAPELBAFM.AGFJNGBDOJH.Count];
		for (int i = 0; i < MDOEPDEILIN.FHLAPELBAFM.AGFJNGBDOJH.Count; i++)
		{
			NAKJPFBOKOH[i] = MDOEPDEILIN.FHLAPELBAFM.AGFJNGBDOJH.get_Item(i);
		}
	}

	public void DPGDCIIPBJD(bool DFDLFBPKCLA)
	{
		FMPJKDLGEFN = DFDLFBPKCLA;
		if (DFDLFBPKCLA)
		{
			FMGDOJANIPK();
		}
		MPIMNEAIDHL(AFFJPPPMDLD);
		JPBLJEOBNPK();
	}

	public override uint BLPOIEEMNDJ()
	{
		return CPNBGPGEIDA?.PMOOCKOEDPL ?? 0;
	}

	public override void CCJDPBMHPLI(BHJKFCLIGPC JOFKDJEAKKC, List<uint> FNMKOGOHBDM)
	{
		NCNLJOAEJGK nCNLJOAEJGK = JOFKDJEAKKC.KKGEHCPMFDC.MIBCJKCDMDG();
		HLMAJGIONKJ mAFGBGEHLBJ = CEMBAJAKNKC.CPPFDLEJPLA(nCNLJOAEJGK.HMAFMFPMMAA, nCNLJOAEJGK.PDJKLHDPGMC, BHHDFGNPJGE.HMAFMFPMMAA, BHHDFGNPJGE.PDJKLHDPGMC);
		int MDLJCPCEJCM = 0;
		int JNMGEKPDOCF = 0;
		CEMBAJAKNKC.KEIIBGGFMHC(mAFGBGEHLBJ, ref MDLJCPCEJCM, ref JNMGEKPDOCF);
		for (int i = 0; i < CPNBGPGEIDA.KIGNHKAAOFE; i++)
		{
			int num = i + 1;
			NCNLJOAEJGK nCNLJOAEJGK2 = NLFNBAOCONH.KOABAJHAPNJ((ushort)(BHHDFGNPJGE.HMAFMFPMMAA - num * MDLJCPCEJCM), (ushort)(BHHDFGNPJGE.PDJKLHDPGMC - num * JNMGEKPDOCF));
			if (nCNLJOAEJGK2 != null && NLFNBAOCONH.BJLHJLFKMMM(nCNLJOAEJGK2.GPNEDNDNELJ) && NLFNBAOCONH.NDINPIDCIKK(nCNLJOAEJGK2.GPNEDNDNELJ) && !nCNLJOAEJGK2.LJENIPPOOHC && !nCNLJOAEJGK2.AFLEEEPAHJC && (!nCNLJOAEJGK2.BEKHOLNEJPB || BHHDFGNPJGE.BEKHOLNEJPB))
			{
				FNMKOGOHBDM.Add(nCNLJOAEJGK2.GPNEDNDNELJ);
			}
		}
	}

	public static HLMAJGIONKJ DIDJCLOFKCD(int ACCPPFCJFKG)
	{
		return ACCPPFCJFKG switch
		{
			0 => HLMAJGIONKJ.XPositive, 
			180 => HLMAJGIONKJ.XNegative, 
			270 => HLMAJGIONKJ.ZPositive, 
			90 => HLMAJGIONKJ.ZNegative, 
			_ => HLMAJGIONKJ.XPositive, 
		};
	}

	public HLMAJGIONKJ PBEHKCLGEED(HLMAJGIONKJ ENLCGPCOFJD, GOIOPNCBFHB DHGMFPJDFNG)
	{
		return DIDJCLOFKCD(((MGADKPCIFKI(ENLCGPCOFJD) - MNAFKMEDKMP(DHGMFPJDFNG)) % 360 + 360) % 360);
	}

	public string NGOLFGNHBJE(int PAPJDGEPNMB)
	{
		string[] array = GEHJGFLHBMA.OPGMMCKPDLJ.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		if (PAPJDGEPNMB == 1 && array.Length > 1)
		{
			return array[1];
		}
		return array[0];
	}

	public override IReadOnlyList<uint> FCOPDLPJDHK()
	{
		return NAKJPFBOKOH;
	}

	public static int MGADKPCIFKI(HLMAJGIONKJ ACCPPFCJFKG)
	{
		return ACCPPFCJFKG switch
		{
			HLMAJGIONKJ.XPositive => 0, 
			HLMAJGIONKJ.XNegative => 180, 
			HLMAJGIONKJ.ZPositive => 270, 
			HLMAJGIONKJ.ZNegative => 90, 
			_ => 0, 
		};
	}

	public override int COCLHGNNFOK()
	{
		return MNAFKMEDKMP(CPNBGPGEIDA.HGHNBPAPJCF);
	}

	public override bool JPCFCKBPKGH(long FDJILAAJAHE, StageSide ECPLMNIMDGH)
	{
		return EEAEGFKLLGP.LAADLLNOKKJ(FDJILAAJAHE, ECPLMNIMDGH);
	}

	public void APIAKGIDDND(HLMAJGIONKJ ACCPPFCJFKG)
	{
		Animator animator = AEMIODFJKKJ.EDKDAPFBELC<Animator>();
		HLMAJGIONKJ hLMAJGIONKJ = PBEHKCLGEED(ACCPPFCJFKG, CPNBGPGEIDA.HGHNBPAPJCF);
		if (animator != null)
		{
			switch (hLMAJGIONKJ)
			{
			case HLMAJGIONKJ.XPositive:
				animator.SetInteger("state", 1);
				break;
			case HLMAJGIONKJ.XNegative:
				animator.SetInteger("state", 3);
				break;
			case HLMAJGIONKJ.ZNegative:
				animator.SetInteger("state", 2);
				break;
			case HLMAJGIONKJ.ZPositive:
				animator.SetInteger("state", 4);
				break;
			}
		}
	}

	public void PIKBCNEKAFN(long MHEGKJCIAEF, bool NMBFAHLNFFF, Color DEMILDDLMBN)
	{
		if (!KOKIMEJPDIG(MHEGKJCIAEF))
		{
			return;
		}
		Renderer[] array = AEMIODFJKKJ.DFGEHJCBKOF<Renderer>();
		foreach (Renderer renderer in array)
		{
			if (renderer.material.HasProperty(JHCNJGMFCCE.FGPLPEGMPJF))
			{
				renderer.material.SetFloat(JHCNJGMFCCE.FGPLPEGMPJF, NMBFAHLNFFF ? 1 : 0);
			}
			if (renderer.material.HasProperty(JHCNJGMFCCE.JMEOIGBOGOJ))
			{
				renderer.material.SetColor(JHCNJGMFCCE.JMEOIGBOGOJ, DEMILDDLMBN);
			}
		}
	}

	public override bool MJBJMCNKJGE()
	{
		return true;
	}
}
