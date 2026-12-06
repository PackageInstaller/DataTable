using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ComScreenItemV2RogueChip : ComScreenItemV2
{
	public enum HGIPJCFOGJN
	{
		RankListIndex,
		TypeListIndex,
		TagListIndex
	}

	private const string HDHDCLDFKDP = "Icon_RogueStore_Screen_All";

	private const string EPPJLGNPGDC = "Icon_RogueStore_Screen_Have";

	private const string PMGHEFMDDGF = "Icon_RogueStore_Screen_None";

	private List<BJCCDKFBOBG> BFPFFDAJJBF;

	private List<BJCCDKFBOBG> DLJLDKBHDDF;

	private List<BJCCDKFBOBG> CGJMMCMDOEJ;

	private List<NOPHMPBCCMM> KJEAIAICFLP;

	private Image CKGMOEGALKN;

	private RectTransform OFDKMCKMDPJ;

	protected List<int> OODBNECIIDD;

	protected List<int> LLCEKECEHEJ;

	protected List<int> LJAGMKFFGFM;

	protected int HGPPPOMEIPE;

	protected int HPFLAMIFKLA;

	protected int OPFHLCDHEEJ;

	public override string APPKJGCOPBM => "RogueChipSortType";

	protected override object EJJBANCKJDH => KJEAIAICFLP;

	public override void CJEKKEPDMHJ()
	{
		SortId = 180018;
		NOPHMPBCCMM oIAPNLFMIFI = KJEAIAICFLP.get_Item(KJEAIAICFLP.Count - 1);
		OIBPFMIJDFM(oIAPNLFMIFI);
		LGCNDICBEGJ();
	}

	public override void EAIBEJKLNHH()
	{
		CKDBKBCFCPB();
		DGEMNHBABEO();
		IKBJOGPNFJP();
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		if (SortId != 0)
		{
			switch ((OLACKPGMPJN)SortId)
			{
			case OLACKPGMPJN.All:
				CGJMMCMDOEJ = new List<BJCCDKFBOBG>(DLJLDKBHDDF);
				CKGMOEGALKN.sprite = APCFNMEIDEM.DJPIJMGCPPB("Rogue", "Icon_RogueStore_Screen_All");
				break;
			case OLACKPGMPJN.Known:
				CGJMMCMDOEJ = CHMEEAMEPLH(DLJLDKBHDDF, IMBDBDFDNLH: true);
				CKGMOEGALKN.sprite = APCFNMEIDEM.DJPIJMGCPPB("Rogue", "Icon_RogueStore_Screen_Have");
				break;
			case OLACKPGMPJN.Unknown:
				CGJMMCMDOEJ = CHMEEAMEPLH(DLJLDKBHDDF, IMBDBDFDNLH: false);
				CKGMOEGALKN.sprite = APCFNMEIDEM.DJPIJMGCPPB("Rogue", "Icon_RogueStore_Screen_None");
				break;
			}
		}
		CGJMMCMDOEJ.Sort((BJCCDKFBOBG a, BJCCDKFBOBG b) =>
		{
			int num = -a.LLHOLOLDGHL.CompareTo(b.LLHOLOLDGHL);
			if (num == 0)
			{
				num = PBHNNFLPLEH.GMBACJEEACH().IKBMJAHLFOK(a.IHCHOJFOAAJ, b.IHCHOJFOAAJ);
			}
			if (num == 0)
			{
				num = a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ);
			}
			return num;
		});
		if (IsReverse)
		{
			CGJMMCMDOEJ.Reverse();
		}
	}

	public ComScreenItemV2RogueChip()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ < 8)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected void ONNDFDHEBOP()
	{
		if (HGPPPOMEIPE == 0 && HPFLAMIFKLA == 0 && OPFHLCDHEEJ == 0)
		{
			DLJLDKBHDDF.CANAJMOAMLK(BFPFFDAJJBF);
			return;
		}
		DLJLDKBHDDF.Clear();
		foreach (BJCCDKFBOBG item in BFPFFDAJJBF)
		{
			if (DMJFKAFGGKF(item))
			{
				DLJLDKBHDDF.Add(item);
			}
		}
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		MPCNKJNKGOL();
		AIKOOBOIANL();
	}

	protected void DGEMNHBABEO()
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(381024);
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		LLCEKECEHEJ = new List<int>();
		foreach (BAKDEEOMEOF item in PBHNNFLPLEH.GMBACJEEACH().DBFHGBHNGME())
		{
			LLCEKECEHEJ.Add((int)item.IHCHOJFOAAJ);
		}
		LLCEKECEHEJ.Sort();
		for (int i = 0; i < LLCEKECEHEJ.Count; i++)
		{
			int num = LLCEKECEHEJ.get_Item(i);
			string bKEKLECCHAF2 = LKPKEOCIFAI.GJMONLLDCOE.GetDataById(num).MOLMKCBPIAH.EFBNCCHMFCE;
			list.Add(new DMCIOPEEOME(i + 1, bKEKLECCHAF2, num, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(1, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(1, 0);
	}

	public override void AKHPANHMLIF()
	{
		NOPHMPBCCMM oIAPNLFMIFI = KJEAIAICFLP.get_Item(0);
		foreach (NOPHMPBCCMM item in KJEAIAICFLP)
		{
			if (item.BJHIGAPDGBP == SortId)
			{
				oIAPNLFMIFI = item;
				break;
			}
		}
		OIBPFMIJDFM(oIAPNLFMIFI);
		if (KJEAIAICFLP != null && CGJMMCMDOEJ != null)
		{
			LGCNDICBEGJ();
		}
		base.AKHPANHMLIF();
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		BFPFFDAJJBF = (List<BJCCDKFBOBG>)JPFCMHEDDEJ;
		if (DLJLDKBHDDF == null)
		{
			DLJLDKBHDDF = new List<BJCCDKFBOBG>();
		}
		DLJLDKBHDDF.CANAJMOAMLK(BFPFFDAJJBF);
	}

	protected override void GFJLCGMBAOC(bool DOPNDNCHIAB)
	{
		base.GFJLCGMBAOC(DOPNDNCHIAB);
		OFDKMCKMDPJ.transform.localRotation = (DOPNDNCHIAB ? Quaternion.Euler(0f, 0f, 90f) : Quaternion.Euler(0f, 0f, -90f));
	}

	protected void CKDBKBCFCPB()
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(250048);
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		OODBNECIIDD = new List<int>();
		foreach (DJOBJEPIONA item in LKPKEOCIFAI.CMCNJMOHNEO.GetList())
		{
			if (item.IHCHOJFOAAJ != 2)
			{
				OODBNECIIDD.Add((int)item.IHCHOJFOAAJ);
			}
		}
		OODBNECIIDD.Sort();
		int[] array = new int[3] { 381159, 381160, 381161 };
		for (int i = 0; i < OODBNECIIDD.Count; i++)
		{
			int kEOKLJNKNIP = OODBNECIIDD.get_Item(i);
			string bKEKLECCHAF2 = HOMJKCMHFCE.OEFJKLGKDEC(array[i]);
			list.Add(new DMCIOPEEOME(i + 1, bKEKLECCHAF2, kEOKLJNKNIP, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(0, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(0, 0);
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		for (int i = 0; i < KJEAIAICFLP.Count; i++)
		{
			NOPHMPBCCMM nOPHMPBCCMM = KJEAIAICFLP.get_Item(i);
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)nOPHMPBCCMM.OLACKPGMPJN);
			pDHNMMKJDLN.MHCBHMHCEJC(nOPHMPBCCMM.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)nOPHMPBCCMM.OLACKPGMPJN);
			if (i == 0)
			{
				pDHNMMKJDLN.BDNPFLNEABM(JMIBAFKJDJF: false);
			}
		}
	}

	public override void HJGEEPHJFBJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF5*/;
	}

	public override void HDEPLPCJLMC()
	{
		base.HDEPLPCJLMC();
		CEONKPCCCBO.AFEFMOJEIME(0, HGPPPOMEIPE);
		CEONKPCCCBO.AFEFMOJEIME(1, HPFLAMIFKLA);
		CEONKPCCCBO.AFEFMOJEIME(2, OPFHLCDHEEJ);
	}

	private List<BJCCDKFBOBG> CHMEEAMEPLH(List<BJCCDKFBOBG> IMJEPJKHLDA, bool IMBDBDFDNLH)
	{
		List<BJCCDKFBOBG> list = new List<BJCCDKFBOBG>();
		foreach (BJCCDKFBOBG IMJEPJKHLDum in IMJEPJKHLDA)
		{
			if (PBHNNFLPLEH.GMBACJEEACH().PCMHNFOCFKP(IMJEPJKHLDum.IHCHOJFOAAJ) == IMBDBDFDNLH)
			{
				list.Add(IMJEPJKHLDum);
			}
		}
		return list;
	}

	protected void IKBJOGPNFJP()
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(107029);
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		LJAGMKFFGFM = new List<int>();
		foreach (PJAOPECDDME item in LKPKEOCIFAI.PBBNBGCENLF.GetList())
		{
			LJAGMKFFGFM.Add((int)item.LCHEENAAGGA);
		}
		LJAGMKFFGFM.Sort();
		for (int i = 0; i < LJAGMKFFGFM.Count; i++)
		{
			int num = LJAGMKFFGFM.get_Item(i);
			string bKEKLECCHAF2 = LKPKEOCIFAI.PBBNBGCENLF.GetDataById(num).HFPBKKEMBMI.EFBNCCHMFCE;
			list.Add(new DMCIOPEEOME(i + 1, bKEKLECCHAF2, num, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(2, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(2, 0);
	}

	public override void FHOBNHJEANN()
	{
		CGJMMCMDOEJ.Reverse();
		base.FHOBNHJEANN();
	}

	public override void HEFKDEGEPCJ()
	{
		HGPPPOMEIPE = CEONKPCCCBO.NEIGHNDNDKE(0);
		HPFLAMIFKLA = CEONKPCCCBO.NEIGHNDNDKE(1);
		OPFHLCDHEEJ = CEONKPCCCBO.NEIGHNDNDKE(2);
		ONNDFDHEBOP();
		bool flag = HGPPPOMEIPE != 0 || HPFLAMIFKLA != 0 || OPFHLCDHEEJ != 0;
		FilterId = (flag ? 1 : 0);
		IJHGKFFMLLP(flag, "", DEBDEHJEODA: false);
		LGCNDICBEGJ();
		FIJIBCGDPBJ();
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		LuaBindingNew component = gameObject.GetComponent<LuaBindingNew>();
		CKGMOEGALKN = component.GMBACJEEACH<Image>("mImg_Icon");
		OFDKMCKMDPJ = component.GMBACJEEACH<RectTransform>("m_Trans_Arrow");
		AENOHOOAJKC();
		KJEAIAICFLP = new List<NOPHMPBCCMM>();
		foreach (OLACKPGMPJN value in Enum.GetValues(typeof(OLACKPGMPJN)))
		{
			KJEAIAICFLP.Add(new NOPHMPBCCMM
			{
				OLACKPGMPJN = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	protected virtual bool DMJFKAFGGKF(BJCCDKFBOBG OIAPNLFMIFI)
	{
		if (CEONKPCCCBO.ENAIADAGBCM(0, (int)OIAPNLFMIFI.IILPPJKCLIO) && CEONKPCCCBO.ENAIADAGBCM(1, (int)OIAPNLFMIFI.NLCEOGLCJCH))
		{
			return CEONKPCCCBO.ENAIADAGBCM(2, (int)OIAPNLFMIFI.OBMPCABEPHF);
		}
		return false;
	}

	public override object FNOOFEDENDP()
	{
		return CGJMMCMDOEJ;
	}

	public override void OBIBHNGNHKN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBE*/;
	}
}
