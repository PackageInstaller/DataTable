using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;

public class ComScreenItemV2RepositoryDecomposePublicSkillPart : ComScreenItemV2
{
	public enum MFHOKOIMLJN
	{
		Rank1 = 592058,
		Rank2,
		Rank3
	}

	public class APEOMKIPFKB : CELIGHEOLLK
	{
		private MFHOKOIMLJN BDCJAKMAIIC;

		public MFHOKOIMLJN IDFOMEDOOAE
		{
			get
			{
				return BDCJAKMAIIC;
			}
			set
			{
				BDCJAKMAIIC = value;
				BJHIGAPDGBP = (int)value;
			}
		}

		public APEOMKIPFKB()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = (byte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}
	}

	private const int GKALGIIDBME = 80044;

	private const int FCGJHCMPIIH = 0;

	private const int MIAIODDNABB = 1;

	private const int ODPHCPOAINF = 2;

	public static List<int> RankFilterIds;

	public static List<int> DevelopFilterIds;

	public static List<int> PropFilterIds;

	private int HGPPPOMEIPE;

	private int PHMJOOOAGMJ;

	private int EFLFLEFCDOH;

	private List<DMCIOPEEOME> BOMKOOIKIEL;

	private List<DMCIOPEEOME> ENFKFENLMKG;

	private List<DMCIOPEEOME> BIDDLBJEIKJ;

	public Action notifyOuterNeedReselectAction;

	protected List<PBABGDFGAPJ> BFPFFDAJJBF = new List<PBABGDFGAPJ>();

	protected List<PBABGDFGAPJ> CGJMMCMDOEJ = new List<PBABGDFGAPJ>();

	protected List<APEOMKIPFKB> IJFDDIHHJAI = new List<APEOMKIPFKB>(3);

	private Dictionary<DevelopProperty, IDLLBLBKAIL> NHHHPGAJJLP = new Dictionary<DevelopProperty, IDLLBLBKAIL>();

	private List<DevelopProperty> KPINCEIOENO = new List<DevelopProperty>();

	private Dictionary<DevelopProperty, IDLLBLBKAIL> CEGLONAFACK = new Dictionary<DevelopProperty, IDLLBLBKAIL>();

	private List<DevelopProperty> FAECOCFPCNL = new List<DevelopProperty>();

	public override string APPKJGCOPBM => "ComScreenItemV2RepositoryDecomposePublicSkillPart";

	[CompilerGenerated]
	private int HCNHMBKBFFN(PBABGDFGAPJ GLMFLEDLPEK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((ulong)(-48)) == 0L)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private void KOLJFDFKABL()
	{
		Dictionary<DevelopProperty, IDLLBLBKAIL> nHHHPGAJJLP = NHHHPGAJJLP;
		if (nHHHPGAJJLP == null || nHHHPGAJJLP.Count > 0)
		{
			CEONKPCCCBO.AFEFMOJEIME(2, EFLFLEFCDOH, BILGEJJNEOO: true);
			NHHHPGAJJLP = new Dictionary<DevelopProperty, IDLLBLBKAIL>(CEGLONAFACK);
			KPINCEIOENO = new List<DevelopProperty>(FAECOCFPCNL);
		}
	}

	private void OHMLCKEBCLL()
	{
		Dictionary<DevelopProperty, IDLLBLBKAIL> cEGLONAFACK = CEGLONAFACK;
		if (cEGLONAFACK != null && cEGLONAFACK.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item in CEGLONAFACK)
		{
			DevelopProperty key = item.Key;
			int num = FAECOCFPCNL.IndexOf(key);
			if (num != -1)
			{
				item.Value.JFKOOCMNOJE(num + 1);
			}
		}
		NHHHPGAJJLP = new Dictionary<DevelopProperty, IDLLBLBKAIL>(CEGLONAFACK);
		KPINCEIOENO = new List<DevelopProperty>(FAECOCFPCNL);
	}

	private void PEBHLDMNGKD()
	{
		PropFilterIds = new List<int>();
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (DevelopProperty item in new List<DevelopProperty>
		{
			DevelopProperty.Crit,
			DevelopProperty.CritMult,
			DevelopProperty.PowPercent,
			DevelopProperty.MaxHpPercent,
			DevelopProperty.ShieldArmorPercent
		})
		{
			PropFilterIds.Add((int)item);
			dictionary.set_Item((int)item, HOMJKCMHFCE.JPIJOIMLAHE(item.ToString())?.JNBNDPLPCHO?.EFBNCCHMFCE ?? "");
		}
		PropFilterIds.Sort();
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(592027);
		BIDDLBJEIKJ = new List<DMCIOPEEOME>();
		int num = 0;
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		BIDDLBJEIKJ.Add(new DMCIOPEEOME(num++, bKEKLECCHAF, 0, GetInstanceID()));
		foreach (int propFilterId in PropFilterIds)
		{
			BIDDLBJEIKJ.Add(new DMCIOPEEOME(num++, dictionary.get_Item(propFilterId), propFilterId, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(2, BIDDLBJEIKJ, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(2, 0);
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		Singleton<MessageSystemEx>.Instance.RemoveListener(36002u, APABDEMLONP);
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		IsMultipleChoice = true;
		DPIHNDLKBBM();
		OBIBHNGNHKN();
		OCILDFPDHKJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
		Singleton<MessageSystemEx>.Instance.AddListener(36002u, APABDEMLONP);
	}

	private bool MHCIMHLCIJK(PBABGDFGAPJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		if (CEONKPCCCBO.NEIGHNDNDKE(2) == 0)
		{
			return true;
		}
		foreach (PBABGDFGAPJ.LFILCKEGNGK item in DMLAAAJAFLL.KFPPJIJGNHI)
		{
			if (CEONKPCCCBO.ENAIADAGBCM(2, (int)item.IHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	private void KFFFJCMCMDK()
	{
		DevelopFilterIds = new List<int>();
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		for (int i = 0; i < 2; i++)
		{
			int num = 1 + i;
			DevelopFilterIds.Add(num);
			dictionary.set_Item(num, HOMJKCMHFCE.OEFJKLGKDEC(592025 + i));
		}
		DevelopFilterIds.Sort();
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(592024);
		ENFKFENLMKG = new List<DMCIOPEEOME>();
		int num2 = 0;
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		ENFKFENLMKG.Add(new DMCIOPEEOME(num2++, bKEKLECCHAF, 0));
		foreach (int developFilterId in DevelopFilterIds)
		{
			ENFKFENLMKG.Add(new DMCIOPEEOME(num2++, dictionary.get_Item(developFilterId), developFilterId));
		}
		CEONKPCCCBO.KJMNDLGGJFB(1, ENFKFENLMKG, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(1, 0);
	}

	public override void EAIBEJKLNHH()
	{
		OEFFAEDMLNH();
		KFFFJCMCMDK();
		PEBHLDMNGKD();
	}

	private bool AKIEGPJOAOL(PBABGDFGAPJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DMLAAAJAFLL.KOKKEMABOMA);
		if (dataById == null)
		{
			return false;
		}
		return CEONKPCCCBO.ENAIADAGBCM(0, dataById.LLHOLOLDGHL);
	}

	private bool KHIBKCBKGIM(PBABGDFGAPJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		int iMBDBDFDNLH = (Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(DMLAAAJAFLL.HMGLJLNFOOC) ? 1 : 2);
		return CEONKPCCCBO.ENAIADAGBCM(1, iMBDBDFDNLH);
	}

	protected virtual void DPIHNDLKBBM()
	{
		IJFDDIHHJAI.Add(new APEOMKIPFKB
		{
			IDFOMEDOOAE = MFHOKOIMLJN.Rank1,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(592058)
		});
		IJFDDIHHJAI.Add(new APEOMKIPFKB
		{
			IDFOMEDOOAE = MFHOKOIMLJN.Rank2,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(592059)
		});
		IJFDDIHHJAI.Add(new APEOMKIPFKB
		{
			IDFOMEDOOAE = MFHOKOIMLJN.Rank3,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(592060)
		});
	}

	public override void BOGAIOIAONA()
	{
		base.BOGAIOIAONA();
		KOLJFDFKABL();
		OHMLCKEBCLL();
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		BFPFFDAJJBF = new List<PBABGDFGAPJ>(JPFCMHEDDEJ as List<PBABGDFGAPJ>);
		CGJMMCMDOEJ = new List<PBABGDFGAPJ>(BFPFFDAJJBF);
	}

	public override object FNOOFEDENDP()
	{
		return CGJMMCMDOEJ;
	}

	public override void HEFKDEGEPCJ()
	{
		HGPPPOMEIPE = CEONKPCCCBO.NEIGHNDNDKE(0);
		PHMJOOOAGMJ = CEONKPCCCBO.NEIGHNDNDKE(1);
		EFLFLEFCDOH = CEONKPCCCBO.NEIGHNDNDKE(2);
		bool flag = (HGPPPOMEIPE | PHMJOOOAGMJ | EFLFLEFCDOH) == 0;
		if (flag)
		{
			CGJMMCMDOEJ = BFPFFDAJJBF;
		}
		else
		{
			List<PBABGDFGAPJ> list = new List<PBABGDFGAPJ>();
			foreach (PBABGDFGAPJ item in BFPFFDAJJBF)
			{
				if (AKIEGPJOAOL(item) && KHIBKCBKGIM(item) && MHCIMHLCIJK(item))
				{
					list.Add(item);
				}
			}
			CGJMMCMDOEJ = list;
		}
		bool dOPNDNCHIAB = !flag;
		FilterId = ((!flag) ? 1 : 0);
		IJHGKFFMLLP(dOPNDNCHIAB, "", DEBDEHJEODA: false);
		LGCNDICBEGJ();
		FIJIBCGDPBJ();
		CAJEEGNEHAB();
		notifyOuterNeedReselectAction?.Invoke();
	}

	private void APABDEMLONP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.PGLIFEADPLM is IDLLBLBKAIL iDLLBLBKAIL) || iDLLBLBKAIL.MCHAMAGIGPF.PMPBEJJIHAC != GetInstanceID() || iDLLBLBKAIL.EFKMDBBEEEG != 2)
		{
			return;
		}
		int dNKINNAGKKE = iDLLBLBKAIL.MCHAMAGIGPF.DNKINNAGKKE;
		if (dNKINNAGKKE == 0)
		{
			KPINCEIOENO.Clear();
			foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item in NHHHPGAJJLP)
			{
				item.Value.JFKOOCMNOJE(0);
			}
			NHHHPGAJJLP.Clear();
			return;
		}
		DevelopProperty developProperty = (DevelopProperty)dNKINNAGKKE;
		uint num = Singleton<IPOOJMGOLIE>.Instance.NDNACCHCJHJ();
		if (NHHHPGAJJLP.Count >= num && iDLLBLBKAIL.NOADDMHAKMA.isOn)
		{
			iDLLBLBKAIL.NOADDMHAKMA.isOn = false;
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(592033), num));
			return;
		}
		if (iDLLBLBKAIL.NOADDMHAKMA.isOn)
		{
			NHHHPGAJJLP.Add(developProperty, iDLLBLBKAIL);
			KPINCEIOENO.Add(developProperty);
			iDLLBLBKAIL.JFKOOCMNOJE(KPINCEIOENO.Count);
			return;
		}
		int num2 = KPINCEIOENO.IndexOf(developProperty);
		if (num2 != -1)
		{
			KPINCEIOENO.Remove(developProperty);
			NHHHPGAJJLP.get_Item(developProperty).JFKOOCMNOJE(0);
			NHHHPGAJJLP.Remove(developProperty);
			for (int i = num2; i < KPINCEIOENO.Count; i++)
			{
				DevelopProperty key = KPINCEIOENO.get_Item(i);
				int num3 = NHHHPGAJJLP.get_Item(key).HJOFBGLFPBO();
				NHHHPGAJJLP.get_Item(key).JFKOOCMNOJE(num3 - 1);
			}
		}
	}

	[CompilerGenerated]
	private int LADJBNMEGOD(PBABGDFGAPJ GLMFLEDLPEK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((ulong)(-48)) == 0L)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public override void AKHPANHMLIF()
	{
		APEOMKIPFKB oIAPNLFMIFI = IJFDDIHHJAI.get_Item(0);
		foreach (APEOMKIPFKB item in IJFDDIHHJAI)
		{
			if (item.BJHIGAPDGBP == SortId)
			{
				oIAPNLFMIFI = item;
				break;
			}
		}
		OIBPFMIJDFM(oIAPNLFMIFI);
		base.AKHPANHMLIF();
	}

	private void OEFFAEDMLNH()
	{
		RankFilterIds = new List<int>();
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		for (int i = 0; i < 3; i++)
		{
			int num = 3 + i;
			RankFilterIds.Add(num);
			dictionary.set_Item(num, HOMJKCMHFCE.OEFJKLGKDEC(592018 + i));
		}
		RankFilterIds.Sort();
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(592017);
		BOMKOOIKIEL = new List<DMCIOPEEOME>();
		int num2 = 0;
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		BOMKOOIKIEL.Add(new DMCIOPEEOME(num2++, bKEKLECCHAF, 0));
		foreach (int rankFilterId in RankFilterIds)
		{
			BOMKOOIKIEL.Add(new DMCIOPEEOME(num2++, dictionary.get_Item(rankFilterId), rankFilterId));
		}
		CEONKPCCCBO.KJMNDLGGJFB(0, BOMKOOIKIEL, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(0, 0);
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		if (SortId == 0 || CGJMMCMDOEJ == null)
		{
			return;
		}
		if (!IsReverse)
		{
			CGJMMCMDOEJ = CGJMMCMDOEJ.OrderByDescending((PBABGDFGAPJ d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				return (uint)(int)/*OpCode not supported: Nop*/;
			}).ThenByDescending((Func<PBABGDFGAPJ, int>)((PBABGDFGAPJ GLMFLEDLPEK) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (checked((ulong)(-48)) == 0L)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0007: Read out of bounds.*/;
			})).ThenBy((PBABGDFGAPJ d) => LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(d.KOKKEMABOMA).LLHOLOLDGHL)
				.ThenBy((PBABGDFGAPJ d) => Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(d.HMGLJLNFOOC))
				.ThenBy((PBABGDFGAPJ d) => d.KOKKEMABOMA)
				.ThenBy((PBABGDFGAPJ d) => d.HMGLJLNFOOC)
				.ToList();
			return;
		}
		CGJMMCMDOEJ = CGJMMCMDOEJ.OrderByDescending((PBABGDFGAPJ d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			return (uint)(int)/*OpCode not supported: Nop*/;
		}).ThenBy((Func<PBABGDFGAPJ, int>)((PBABGDFGAPJ GLMFLEDLPEK) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (checked((ulong)(-48)) == 0L)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		})).ThenByDescending((PBABGDFGAPJ d) => LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(d.KOKKEMABOMA).LLHOLOLDGHL)
			.ThenByDescending((PBABGDFGAPJ d) => Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(d.HMGLJLNFOOC))
			.ThenByDescending((PBABGDFGAPJ d) => d.KOKKEMABOMA)
			.ThenByDescending((PBABGDFGAPJ d) => d.HMGLJLNFOOC)
			.ToList();
	}

	protected int OGAPMNLBHMK(PBABGDFGAPJ DMLAAAJAFLL)
	{
		if (KPINCEIOENO.Count <= 0)
		{
			return 0;
		}
		int num = 0;
		foreach (PBABGDFGAPJ.LFILCKEGNGK item in DMLAAAJAFLL.KFPPJIJGNHI)
		{
			if (CEONKPCCCBO.ENAIADAGBCM(2, (int)item.IHCHOJFOAAJ))
			{
				num++;
			}
		}
		return num;
	}

	public override void AIKOOBOIANL()
	{
		BFODLAFCLJK();
		foreach (APEOMKIPFKB item in IJFDDIHHJAI)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.IDFOMEDOOAE);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.IDFOMEDOOAE);
		}
	}

	public override void FHOBNHJEANN()
	{
		CGJMMCMDOEJ.Reverse();
		base.FHOBNHJEANN();
	}

	private void CAJEEGNEHAB()
	{
		bool flag = false;
		Dictionary<DevelopProperty, IDLLBLBKAIL> nHHHPGAJJLP = NHHHPGAJJLP;
		if (nHHHPGAJJLP != null && nHHHPGAJJLP.Count <= 0 && EFLFLEFCDOH == 0)
		{
			flag = true;
		}
		else
		{
			Dictionary<DevelopProperty, IDLLBLBKAIL> nHHHPGAJJLP2 = NHHHPGAJJLP;
			if (nHHHPGAJJLP2 != null && nHHHPGAJJLP2.Count > 0 && EFLFLEFCDOH != 0)
			{
				int num = 0;
				foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item in NHHHPGAJJLP)
				{
					num |= 1 << item.Value.MCHAMAGIGPF.JGHOMMNALCB;
				}
				flag = EFLFLEFCDOH == num;
			}
		}
		if (flag)
		{
			FAECOCFPCNL = new List<DevelopProperty>(KPINCEIOENO);
			CEGLONAFACK = new Dictionary<DevelopProperty, IDLLBLBKAIL>(NHHHPGAJJLP);
		}
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		SortId = IJFDDIHHJAI.get_Item(0).BJHIGAPDGBP;
		AKHPANHMLIF();
	}

	public override void MAPDNMHOMOA()
	{
		base.MAPDNMHOMOA();
		Singleton<MessageSystemEx>.Instance.SendMessage(211004u, null);
		CGJMMCMDOEJ = BFPFFDAJJBF;
		LGCNDICBEGJ();
	}

	public override void OBIBHNGNHKN()
	{
		SortId = 592058;
	}
}
