using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CNIGFMCBOPE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class HMBNGCPIKEN : IComparer<string>
	{
		public int Compare(string MDLJCPCEJCM, string JNMGEKPDOCF)
		{
			return JNMGEKPDOCF.CompareTo(MDLJCPCEJCM);
		}

		public HMBNGCPIKEN()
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
	}

	private NIEEKLHGOHN ILAPMNFBJJD;

	private MADPBNNGJHL LIBJHDKCLGM;

	private AIFLOBFCICA DGGPDBFJIDJ;

	private List<MJHJCPICCOD> HKFMDFNAKAJ = new List<MJHJCPICCOD>();

	private List<DJMNOFOJABI> BPKJGKBOIPD = new List<DJMNOFOJABI>();

	private long MHDENIIBMNP;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private SortedDictionary<string, List<MFGKAOKKJKG>> DJNOPBJGDPE = new SortedDictionary<string, List<MFGKAOKKJKG>>(new HMBNGCPIKEN());

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text DFIGFMFCJCK;

	private Text INDBLNMKDHI;

	private Text KCDKDCGJPBD;

	private Text HFNPHAELKID;

	private Text NILJOMJJKHL;

	private Text GKNELALDNGH;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild KOAOKFEEHHA;

	private ScrollListChild HGEGKLKNJDM;

	private ScrollListChild CPCLAOAHNFI;

	private Image GCLAMIDCKEG;

	private Image GHAHPDCFJOK;

	private Image DNABNHLIBCB;

	private Image IKLDNIJKAME;

	private SuperChatScrollerController HLIHLOOMIKG;

	private RectTransform HFGHFMJGDEH;

	private RectTransform CDBDMNILJEM;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		ILAPMNFBJJD = MMCIMBBDCPD.CEGOMBCLFEM as NIEEKLHGOHN;
		HLIHLOOMIKG.FNDPOPNPFMI = FNDPOPNPFMI;
		HLIHLOOMIKG.PLPAJEHLGFB = PLPAJEHLGFB;
		CIBHKKGJLFC();
		CDBDMNILJEM.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void CIBHKKGJLFC()
	{
		LIBJHDKCLGM = LKPKEOCIFAI.CBOFGDAIMPP.GetDataById(ILAPMNFBJJD.MCGAGLHLLPG);
		HFNPHAELKID.text = LIBJHDKCLGM.MOLMKCBPIAH.EFBNCCHMFCE;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.NKNPPPJIJLH(LIBJHDKCLGM.HJANMMINPGN);
		NILJOMJJKHL.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390124) + ":{0}", LIBJHDKCLGM.FEJNILNCPEL.EFBNCCHMFCE);
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(ILAPMNFBJJD.JOGLHHDALBE);
		DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, (int)LKPKEOCIFAI.LLICJMKAENC.DMKDBNOALCD, 0, 0).AddDays((int)LIBJHDKCLGM.CIFOEEDKKJG);
		TimeSpan timeSpan = dateTime2 - dateTime;
		MHDENIIBMNP = (long)((double)ILAPMNFBJJD.JOGLHHDALBE + timeSpan.TotalSeconds);
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, LHHNLIMKJJO, null, (int)MHDENIIBMNP);
		LHHNLIMKJJO();
		PJGLDGGANLB();
		PKPMBLNLNIC();
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void GIKMGENJLDA()
	{
		if (DGGPDBFJIDJ.AKPBPMDOOCA.Count == 0)
		{
			HLIHLOOMIKG.NDHGHLJMJKB = 1;
		}
		else
		{
			HLIHLOOMIKG.NDHGHLJMJKB = DJNOPBJGDPE.Count;
		}
		HLIHLOOMIKG.OOBMAFNFHCM();
	}

	private void CJCDOAHHAOF()
	{
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		for (int i = 0; i < HKFMDFNAKAJ.Count; i++)
		{
			HKFMDFNAKAJ.get_Item(i).MHEEICBDOEE();
		}
		HKFMDFNAKAJ.Clear();
		for (int j = 0; j < BPKJGKBOIPD.Count; j++)
		{
			BPKJGKBOIPD.get_Item(j).MHEEICBDOEE();
		}
		BPKJGKBOIPD.Clear();
	}

	private void LHHNLIMKJJO(object BPNAMLNEDMJ = null)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (MHDENIIBMNP < num)
		{
			GKNELALDNGH.text = HOMJKCMHFCE.OEFJKLGKDEC(390207);
			Singleton<BGOLELMCJCK>.Instance.CPIEMIMBBAH();
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		else
		{
			GKNELALDNGH.text = NJLJGIPKOMP.KCDFELMIFOO(MHDENIIBMNP - num);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		DFIGFMFCJCK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Luck");
		INDBLNMKDHI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Luck_1");
		KCDKDCGJPBD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Luck_2");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		NILJOMJJKHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_2");
		GKNELALDNGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time_2");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		HGEGKLKNJDM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem_1");
		CPCLAOAHNFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem_2");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		GHAHPDCFJOK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon_1");
		DNABNHLIBCB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon_2");
		IKLDNIJKAME = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon_3");
		HLIHLOOMIKG = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mSuper_Chat");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		CDBDMNILJEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bg3");
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = FPACMHCIAJP;
	}

	private void FNDPOPNPFMI(LoopListViewItem2ForChat BPNAMLNEDMJ)
	{
		DJMNOFOJABI iMBDBDFDNLH = new DJMNOFOJABI(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void PLPAJEHLGFB(int AJHOHMNKFJH, LoopListViewItem2ForChat MHKAFCPGLBK)
	{
		DJMNOFOJABI dJMNOFOJABI = MHKAFCPGLBK.DMLAAAJAFLL as DJMNOFOJABI;
		int num = 0;
		Singleton<BGOLELMCJCK>.Instance.KNNACGBKBPK.TryGetValue(ILAPMNFBJJD.BJHIGAPDGBP, out var value);
		List<MFGKAOKKJKG> list = null;
		string iJJEMNECEBM = null;
		foreach (KeyValuePair<string, List<MFGKAOKKJKG>> item in DJNOPBJGDPE)
		{
			list = item.Value;
			iJJEMNECEBM = item.Key;
			if (num == AJHOHMNKFJH)
			{
				break;
			}
			num++;
		}
		if ((AJHOHMNKFJH == DJNOPBJGDPE.Count - 1 || DJNOPBJGDPE.Count == 0) && DGGPDBFJIDJ != null && DGGPDBFJIDJ.IBIIFDICNLL.Count != 0)
		{
			dJMNOFOJABI.LFILIJGGCCL(DGGPDBFJIDJ);
		}
		else
		{
			dJMNOFOJABI.EGPFLLNFIFN(JMIBAFKJDJF: false);
		}
		if (list != null)
		{
			dJMNOFOJABI.PKBKGFGNFBL(value.MCGAGLHLLPG, iJJEMNECEBM, list, MIEOHLEINND: true);
			return;
		}
		dJMNOFOJABI.HHKCABHHFNM(JMIBAFKJDJF: false);
		dJMNOFOJABI.MAEEKCIBDJE(JMIBAFKJDJF: false);
	}

	private void OMCGHEGEINM()
	{
		if (!Singleton<BGOLELMCJCK>.Instance.KNNACGBKBPK.TryGetValue(ILAPMNFBJJD.BJHIGAPDGBP, out DGGPDBFJIDJ))
		{
			return;
		}
		RepeatedField<MFGKAOKKJKG> repeatedField = DGGPDBFJIDJ.AKPBPMDOOCA;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(repeatedField[i].KBHCBAHHAOO);
			string key = $"{dateTime.Month:D2}/{dateTime.Day:D2}";
			if (DJNOPBJGDPE.TryGetValue(key, out var value))
			{
				value.Add(repeatedField[i]);
				continue;
			}
			List<MFGKAOKKJKG> list = new List<MFGKAOKKJKG>();
			list.Add(repeatedField[i]);
			DJNOPBJGDPE.Add(key, list);
		}
	}

	private void PJGLDGGANLB()
	{
		DFIGFMFCJCK.text = HOMJKCMHFCE.OEFJKLGKDEC(390125);
		INDBLNMKDHI.text = HOMJKCMHFCE.OEFJKLGKDEC(390126);
		KCDKDCGJPBD.text = HOMJKCMHFCE.OEFJKLGKDEC(390127);
		KGPBMACLFLJ(KOAOKFEEHHA, LIBJHDKCLGM.FDOIOMELPJK);
		KGPBMACLFLJ(HGEGKLKNJDM, LIBJHDKCLGM.KNAPPOIOCJC);
		KGPBMACLFLJ(CPCLAOAHNFI, LIBJHDKCLGM.BEHIDLJNABC);
	}

	private void PKPMBLNLNIC()
	{
		OMCGHEGEINM();
		GIKMGENJLDA();
		CJCDOAHHAOF();
	}

	private void KGPBMACLFLJ(ScrollListChild IHDHJDPBPIK, JHCFGJPMEPJ MOOKNLHEDJI)
	{
		for (int i = 0; i < MOOKNLHEDJI.OMLJOLDNBOE.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(IHDHJDPBPIK.transform, OCGOGGDCOFE: true);
			mJHJCPICCOD.OEFDOBHINHI(MOOKNLHEDJI.OMLJOLDNBOE[i], (int)MOOKNLHEDJI.DNKINNAGKKE[i], 0L);
			HKFMDFNAKAJ.Add(mJHJCPICCOD);
		}
	}

	public CNIGFMCBOPE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}
}
