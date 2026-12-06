using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IBDDBJJEIIN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int MMNKMDNMDCA;

	private List<KKDKOCEFJLE> HBGEGDEBLMF = new List<KKDKOCEFJLE>();

	private List<uint> EHMCPJICCOL;

	private List<uint> MJJKKNIPAGE;

	private List<OKFPIILDHKJ> FCALDECEFOH;

	private List<LEDCKKAJJIN> OCHFEGLPOHG;

	private List<LEDCKKAJJIN> PCMFNNBHACC = new List<LEDCKKAJJIN>();

	private List<MGCFCEGAAGN> AOKBLENKION = new List<MGCFCEGAAGN>();

	private List<BHFJDFPHEMO> CHAHJHPEHNK = new List<BHFJDFPHEMO>();

	private bool GNIEMKPBEBA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private ScrollListChild EKAACGLFOFC;

	private RectTransform DDKJEHBNIIB;

	private RectTransform HDNOCBKKKCH;

	private ScrollListChild HFGHFMJGDEH;

	private RectTransform AHPHKEHLMAK;

	private ScrollListChild MIBCGKIMHOM;

	private ScrollListChild JFHOOGECHMG;

	private RectTransform COKEBKIJEPB;

	private RectTransform FGHHCMPGPOI;

	private SuperGridScrollerController ALPDNDPPBPK;

	private RectTransform LDJFBHGCLGH;

	private RectTransform BJINCIKANEG;

	private RectTransform NFHONIAPKAG;

	private RectTransform LKOCLJCFGPA;

	public IBDDBJJEIIN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		LEDCKKAJJIN dMLAAAJAFLL = PCMFNNBHACC.get_Item(JFDBEBMJNEE);
		((CHMAPPFLDKC)FDMMKGKDJHI.DMLAAAJAFLL).PKBKGFGNFBL(dMLAAAJAFLL);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < HBGEGDEBLMF.Count; i++)
		{
			HBGEGDEBLMF.get_Item(i).MHEEICBDOEE();
		}
		HBGEGDEBLMF.Clear();
		for (int j = 0; j < AOKBLENKION.Count; j++)
		{
			AOKBLENKION.get_Item(j).MHEEICBDOEE();
		}
		AOKBLENKION.Clear();
		for (int k = 0; k < CHAHJHPEHNK.Count; k++)
		{
			CHAHJHPEHNK.get_Item(k).MHEEICBDOEE();
		}
		CHAHJHPEHNK.Clear();
	}

	private int PCGMEIJDCFE(uint EPKAPFGDHLC, uint JEOBKKJDPFE)
	{
		JIOFPMCDBFC dataById = LKPKEOCIFAI.HIOEBCDMLDJ.GetDataById(EPKAPFGDHLC);
		JIOFPMCDBFC dataById2 = LKPKEOCIFAI.HIOEBCDMLDJ.GetDataById(JEOBKKJDPFE);
		return dataById.HDLBLNMJEIF.CompareTo(dataById2.HDLBLNMJEIF);
	}

	public void JMDHCBBJGDL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onClick = (GameObject x) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterPanelV2);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN.gameObject).onClick = (GameObject x) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(AHPHKEHLMAK.gameObject).onClick = (GameObject x) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterCGPanelV2);
		};
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MMNKMDNMDCA = -1;
		GNIEMKPBEBA = false;
		EHMCPJICCOL = Singleton<DMDCDBLCFBL>.Instance.MGEJMDFMEHM();
		EHMCPJICCOL.Sort(PCGMEIJDCFE);
		MJJKKNIPAGE = Singleton<DMDCDBLCFBL>.Instance.OOPCPFOMIAK();
		MJJKKNIPAGE.Sort(PCGMEIJDCFE);
		FCALDECEFOH = Singleton<DMDCDBLCFBL>.Instance.JHKMOFHBHDO();
		OCHFEGLPOHG = Singleton<DMDCDBLCFBL>.Instance.HNKNCAIDGEA();
		JMDHCBBJGDL();
		BGNENEFEHLP();
	}

	public void LPDIJMNAKHN()
	{
		if (MMNKMDNMDCA == 0)
		{
			COKEBKIJEPB.KJKHOEOBEPE(JLDANEKNAAH: true);
			LDJFBHGCLGH.anchoredPosition = Vector2.zero;
			int num = 0;
			for (int i = 0; i < EHMCPJICCOL.Count; i++)
			{
				if (HOMJKCMHFCE.LCKCNCHCODK(EHMCPJICCOL.get_Item(i), HOMJKCMHFCE.AMIMOHLAOML.ChapterAvg))
				{
					MGCFCEGAAGN mGCFCEGAAGN;
					if (AOKBLENKION.Count > num)
					{
						mGCFCEGAAGN = AOKBLENKION.get_Item(num);
					}
					else
					{
						mGCFCEGAAGN = new MGCFCEGAAGN(HFGHFMJGDEH.GHHMGPGKEBD());
						AOKBLENKION.Add(mGCFCEGAAGN);
					}
					num++;
					mGCFCEGAAGN.PKBKGFGNFBL(LKPKEOCIFAI.HIOEBCDMLDJ.GetDataById(EHMCPJICCOL.get_Item(i)));
					mGCFCEGAAGN.AGHHMENBCAK(IDJOLHPECMD: true);
				}
			}
			for (int j = num; j < AOKBLENKION.Count; j++)
			{
				AOKBLENKION.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
			}
		}
		else if (MMNKMDNMDCA == 1)
		{
			COKEBKIJEPB.KJKHOEOBEPE(JLDANEKNAAH: true);
			LDJFBHGCLGH.anchoredPosition = Vector2.zero;
			int num2 = 0;
			for (int k = 0; k < MJJKKNIPAGE.Count; k++)
			{
				if (HOMJKCMHFCE.LCKCNCHCODK(MJJKKNIPAGE.get_Item(k), HOMJKCMHFCE.AMIMOHLAOML.ChapterAvg))
				{
					MGCFCEGAAGN mGCFCEGAAGN2;
					if (AOKBLENKION.Count > num2)
					{
						mGCFCEGAAGN2 = AOKBLENKION.get_Item(num2);
					}
					else
					{
						mGCFCEGAAGN2 = new MGCFCEGAAGN(HFGHFMJGDEH.GHHMGPGKEBD());
						AOKBLENKION.Add(mGCFCEGAAGN2);
					}
					num2++;
					mGCFCEGAAGN2.PKBKGFGNFBL(LKPKEOCIFAI.HIOEBCDMLDJ.GetDataById(MJJKKNIPAGE.get_Item(k)));
					mGCFCEGAAGN2.AGHHMENBCAK(IDJOLHPECMD: true);
				}
			}
			for (int l = num2; l < AOKBLENKION.Count; l++)
			{
				AOKBLENKION.get_Item(l).AGHHMENBCAK(IDJOLHPECMD: false);
			}
		}
		else if (MMNKMDNMDCA == 2)
		{
			BJINCIKANEG.anchoredPosition = Vector2.zero;
			if (CHAHJHPEHNK.Count != 0)
			{
				return;
			}
			for (int m = 0; m < FCALDECEFOH.Count; m++)
			{
				BHFJDFPHEMO bHFJDFPHEMO;
				if (CHAHJHPEHNK.Count > m)
				{
					bHFJDFPHEMO = CHAHJHPEHNK.get_Item(m);
				}
				else
				{
					bHFJDFPHEMO = new BHFJDFPHEMO(MIBCGKIMHOM.GHHMGPGKEBD());
					CHAHJHPEHNK.Add(bHFJDFPHEMO);
				}
				bHFJDFPHEMO.PKBKGFGNFBL(FCALDECEFOH.get_Item(m));
			}
		}
		else
		{
			if (MMNKMDNMDCA != 3)
			{
				return;
			}
			if (!GNIEMKPBEBA)
			{
				GNIEMKPBEBA = true;
				ALPDNDPPBPK.FNDPOPNPFMI = IMEGMNLEKDE;
				ALPDNDPPBPK.PLPAJEHLGFB = IBKHNIKNMJB;
			}
			PCMFNNBHACC.Clear();
			foreach (LEDCKKAJJIN item in OCHFEGLPOHG)
			{
				List<BGHLHDGGANB> list = Singleton<DMDCDBLCFBL>.Instance.AEPEPHDEEJC(item.OMPKIALFHKL);
				for (int n = 0; n < list.Count; n++)
				{
					if (HOMJKCMHFCE.LCKCNCHCODK(list.get_Item(n).IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.CharacterDaily))
					{
						PCMFNNBHACC.Add(item);
						break;
					}
				}
			}
			ALPDNDPPBPK.NDHGHLJMJKB = PCMFNNBHACC.Count;
			ALPDNDPPBPK.CHMBEHKCGJE(0);
			ALPDNDPPBPK.OOBMAFNFHCM();
		}
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void JANJCJEIHJC(int OFIODIIEEBC)
	{
		if (OFIODIIEEBC != MMNKMDNMDCA)
		{
			if (MMNKMDNMDCA > -1)
			{
				HBGEGDEBLMF.get_Item(MMNKMDNMDCA).IGHBHNGFACP();
			}
			MMNKMDNMDCA = OFIODIIEEBC;
			HBGEGDEBLMF.get_Item(OFIODIIEEBC).MLOGMAKDOEA();
			COKEBKIJEPB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			FGHHCMPGPOI.gameObject.JMHGAPHAOEO(OFIODIIEEBC == 2);
			LKOCLJCFGPA.gameObject.JMHGAPHAOEO(OFIODIIEEBC == 3);
			LPDIJMNAKHN();
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		EKAACGLFOFC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_TabContent");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Content");
		AHPHKEHLMAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CG");
		MIBCGKIMHOM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("avg_Content");
		JFHOOGECHMG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("daily_Content");
		COKEBKIJEPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Plot");
		FGHHCMPGPOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_avg");
		ALPDNDPPBPK = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_2");
		LDJFBHGCLGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content1");
		BJINCIKANEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content2");
		NFHONIAPKAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content3");
		LKOCLJCFGPA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_daily");
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		CHMAPPFLDKC iMBDBDFDNLH = new CHMAPPFLDKC(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public void BGNENEFEHLP()
	{
		List<ENDAKMHFOPD> list = Singleton<DMDCDBLCFBL>.Instance.GLCMOLAGNHF();
		for (int i = 0; i < list.Count; i++)
		{
			KKDKOCEFJLE kKDKOCEFJLE;
			if (HBGEGDEBLMF.Count > i)
			{
				kKDKOCEFJLE = HBGEGDEBLMF.get_Item(i);
			}
			else
			{
				kKDKOCEFJLE = new KKDKOCEFJLE(EKAACGLFOFC.GHHMGPGKEBD());
				HBGEGDEBLMF.Add(kKDKOCEFJLE);
			}
			kKDKOCEFJLE.IGHBHNGFACP();
			kKDKOCEFJLE.BPKCOIOJPEN(list.get_Item(i), i, JANJCJEIHJC);
		}
		JANJCJEIHJC(0);
	}
}
