using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HandbookFilter : ComScreenItemV2
{
	public enum BGGPJINJKPD
	{
		RankListIndex,
		TypeListIndex,
		TagListIndex
	}

	private const string HDHDCLDFKDP = "Icon_RogueStore_Screen_All";

	private const string EPPJLGNPGDC = "Icon_RogueStore_Screen_Have";

	private const string PMGHEFMDDGF = "Icon_RogueStore_Screen_None";

	private string ICHGIPJLLOM;

	private DJDMCMGOFON DPHKIJKNJMH;

	private List<BPDEIIKJMKI> BFPFFDAJJBF;

	private List<BPDEIIKJMKI> DLJLDKBHDDF;

	private List<BPDEIIKJMKI> CGJMMCMDOEJ;

	private List<LBDGIFDFILA> NNNNNDINHKC;

	private Image CKGMOEGALKN;

	private RectTransform JKOHDPMFACP;

	private List<int> OODBNECIIDD = new List<int>();

	private List<int> LLCEKECEHEJ = new List<int>();

	private List<int> LJAGMKFFGFM = new List<int>();

	private int HGPPPOMEIPE;

	private int HPFLAMIFKLA;

	private int OPFHLCDHEEJ;

	public override string APPKJGCOPBM => ICHGIPJLLOM;

	protected override object EJJBANCKJDH => NNNNNDINHKC;

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		if (SortId != 0)
		{
			switch ((OLACKPGMPJN)SortId)
			{
			case OLACKPGMPJN.All:
				CGJMMCMDOEJ = new List<BPDEIIKJMKI>(DLJLDKBHDDF);
				CKGMOEGALKN.sprite = APCFNMEIDEM.DJPIJMGCPPB("Rogue", "Icon_RogueStore_Screen_All");
				break;
			case OLACKPGMPJN.Known:
				CGJMMCMDOEJ = MKCHOGIKLCF(DLJLDKBHDDF, IMBDBDFDNLH: true);
				CKGMOEGALKN.sprite = APCFNMEIDEM.DJPIJMGCPPB("Rogue", "Icon_RogueStore_Screen_Have");
				break;
			case OLACKPGMPJN.Unknown:
				CGJMMCMDOEJ = MKCHOGIKLCF(DLJLDKBHDDF, IMBDBDFDNLH: false);
				CKGMOEGALKN.sprite = APCFNMEIDEM.DJPIJMGCPPB("Rogue", "Icon_RogueStore_Screen_None");
				break;
			}
		}
		CGJMMCMDOEJ.Sort((BPDEIIKJMKI a, BPDEIIKJMKI b) =>
		{
			int num = -a.IILPPJKCLIO.CompareTo(b.IILPPJKCLIO);
			if (num == 0)
			{
				num = a.BJHIGAPDGBP.CompareTo(b.BJHIGAPDGBP);
			}
			return num;
		});
		if (IsReverse)
		{
			CGJMMCMDOEJ.Reverse();
		}
	}

	public override void CJEKKEPDMHJ()
	{
		SortId = 180018;
		LBDGIFDFILA oIAPNLFMIFI = NNNNNDINHKC.get_Item(NNNNNDINHKC.Count - 1);
		OIBPFMIJDFM(oIAPNLFMIFI);
		LGCNDICBEGJ();
	}

	protected void ONNDFDHEBOP()
	{
		if (HGPPPOMEIPE == 0 && HPFLAMIFKLA == 0 && OPFHLCDHEEJ == 0)
		{
			DLJLDKBHDDF.CANAJMOAMLK(BFPFFDAJJBF);
			return;
		}
		DLJLDKBHDDF.Clear();
		foreach (BPDEIIKJMKI item in BFPFFDAJJBF)
		{
			if (DMJFKAFGGKF(item))
			{
				DLJLDKBHDDF.Add(item);
			}
		}
	}

	public override void AKHPANHMLIF()
	{
		LBDGIFDFILA oIAPNLFMIFI = NNNNNDINHKC.get_Item(0);
		foreach (LBDGIFDFILA item in NNNNNDINHKC)
		{
			if (item.BJHIGAPDGBP == SortId)
			{
				oIAPNLFMIFI = item;
				break;
			}
		}
		OIBPFMIJDFM(oIAPNLFMIFI);
		if (NNNNNDINHKC != null && CGJMMCMDOEJ != null)
		{
			LGCNDICBEGJ();
		}
		base.AKHPANHMLIF();
	}

	protected void IKBJOGPNFJP()
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(107029);
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		if (DPHKIJKNJMH == DJDMCMGOFON.Chip)
		{
			foreach (ELKMHGBIGDD item in LKPKEOCIFAI.LBOIHEKPNBC.GetList())
			{
				LJAGMKFFGFM.Add((int)item.LCHEENAAGGA);
			}
		}
		else
		{
			foreach (JCJHBMKBKMJ item2 in LKPKEOCIFAI.OLCGBJHKGPO.GetList())
			{
				LJAGMKFFGFM.Add((int)item2.LCHEENAAGGA);
			}
		}
		LJAGMKFFGFM.Sort();
		for (int i = 0; i < LJAGMKFFGFM.Count; i++)
		{
			int num = LJAGMKFFGFM.get_Item(i);
			string bKEKLECCHAF2 = ((DPHKIJKNJMH != DJDMCMGOFON.Chip) ? LKPKEOCIFAI.OLCGBJHKGPO.GetDataById(num).HFPBKKEMBMI.EFBNCCHMFCE : LKPKEOCIFAI.LBOIHEKPNBC.GetDataById(num).HFPBKKEMBMI.EFBNCCHMFCE);
			list.Add(new DMCIOPEEOME(i + 1, bKEKLECCHAF2, num, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(2, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(2, 0);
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

	private List<BPDEIIKJMKI> MKCHOGIKLCF(List<BPDEIIKJMKI> IMJEPJKHLDA, bool IMBDBDFDNLH)
	{
		List<BPDEIIKJMKI> list = new List<BPDEIIKJMKI>();
		foreach (BPDEIIKJMKI IMJEPJKHLDum in IMJEPJKHLDA)
		{
			if (IMJEPJKHLDum.OCPCPAPOHFG() != IMBDBDFDNLH)
			{
				list.Add(IMJEPJKHLDum);
			}
		}
		return list;
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		for (int i = 0; i < NNNNNDINHKC.Count; i++)
		{
			LBDGIFDFILA lBDGIFDFILA = NNNNNDINHKC.get_Item(i);
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)lBDGIFDFILA.OLACKPGMPJN);
			pDHNMMKJDLN.MHCBHMHCEJC(lBDGIFDFILA.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)lBDGIFDFILA.OLACKPGMPJN);
			if (i == 0)
			{
				pDHNMMKJDLN.BDNPFLNEABM(JMIBAFKJDJF: false);
			}
		}
	}

	protected override void GFJLCGMBAOC(bool DOPNDNCHIAB)
	{
		base.GFJLCGMBAOC(DOPNDNCHIAB);
		JKOHDPMFACP.transform.localRotation = (DOPNDNCHIAB ? Quaternion.Euler(0f, 0f, -90f) : Quaternion.Euler(0f, 0f, 90f));
	}

	protected virtual bool DMJFKAFGGKF(BPDEIIKJMKI OIAPNLFMIFI)
	{
		if (CEONKPCCCBO.ENAIADAGBCM(0, (int)OIAPNLFMIFI.IILPPJKCLIO) && CEONKPCCCBO.ENAIADAGBCM(1, (int)OIAPNLFMIFI.IKKFIHEJIJM[0]))
		{
			return CEONKPCCCBO.ENAIADAGBCM(2, (int)OIAPNLFMIFI.OBMPCABEPHF);
		}
		return false;
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		BFPFFDAJJBF = (List<BPDEIIKJMKI>)JPFCMHEDDEJ;
		if (DLJLDKBHDDF == null)
		{
			DLJLDKBHDDF = new List<BPDEIIKJMKI>();
		}
		if (BFPFFDAJJBF != null && BFPFFDAJJBF.Count > 0)
		{
			DLJLDKBHDDF.CANAJMOAMLK(BFPFFDAJJBF);
		}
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

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		if (LCHDHKPOFMB is DJDMCMGOFON dPHKIJKNJMH)
		{
			DPHKIJKNJMH = dPHKIJKNJMH;
		}
		MPCNKJNKGOL();
		AIKOOBOIANL();
	}

	public override object FNOOFEDENDP()
	{
		return CGJMMCMDOEJ;
	}

	public override void FHOBNHJEANN()
	{
		CGJMMCMDOEJ.Reverse();
		base.FHOBNHJEANN();
	}

	protected void DGEMNHBABEO()
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(381024);
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		LLCEKECEHEJ = new List<int>();
		foreach (uint item in IKNJDCOHGPN.GMBACJEEACH().AKFBPHIKGDJ.ICMLAKOGHJF())
		{
			LLCEKECEHEJ.Add((int)item);
		}
		LLCEKECEHEJ.Sort();
		for (int i = 0; i < LLCEKECEHEJ.Count; i++)
		{
			int num = LLCEKECEHEJ.get_Item(i);
			PNLFMPHBADK dataById = LKPKEOCIFAI.DACEGIKHFLO.GetDataById(num);
			if (dataById != null)
			{
				string bKEKLECCHAF2 = dataById.LOFOELMBDBM.EFBNCCHMFCE;
				list.Add(new DMCIOPEEOME(i + 1, bKEKLECCHAF2, num, GetInstanceID()));
			}
		}
		CEONKPCCCBO.KJMNDLGGJFB(1, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(1, 0);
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

	public override void EAIBEJKLNHH()
	{
		CKDBKBCFCPB();
		DGEMNHBABEO();
		IKBJOGPNFJP();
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
		JKOHDPMFACP = component.GMBACJEEACH<RectTransform>("mTrans_Arrow");
		if (DPHKIJKNJMH == DJDMCMGOFON.Chip)
		{
			mBtn_TypeScreen?.gameObject.SetActive(value: true);
			AENOHOOAJKC();
		}
		else
		{
			mBtn_TypeScreen?.gameObject.SetActive(value: false);
		}
		ICHGIPJLLOM = $"Rogue{DPHKIJKNJMH}ItemSortType";
		NNNNNDINHKC = new List<LBDGIFDFILA>();
		foreach (OLACKPGMPJN value in Enum.GetValues(typeof(OLACKPGMPJN)))
		{
			NNNNNDINHKC.Add(new LBDGIFDFILA
			{
				OLACKPGMPJN = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}
}
