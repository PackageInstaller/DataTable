using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EBCBNFOOKIN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<DLCKIJMFIAL> JOIIJNEBKOB = new List<DLCKIJMFIAL>();

	private List<JOICMKFCNCL> FICNCDIILMD = new List<JOICMKFCNCL>();

	private const int AGGJKPGFGNH = 2;

	private List<JKJCNMHAMMP> LEHELGHALPI = new List<JKJCNMHAMMP>();

	private JKJCNMHAMMP NNLHMFBCFBI;

	private int NMJGIKODDBJ;

	private List<GACIPJJMPHF> KHEGKNONBAE = new List<GACIPJJMPHF>();

	private List<uint> NPJEFJKJDCL = new List<uint>();

	private HGCHPJOHMAA GLGGJDFIDFB;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private GFButton OFOEGCNALGP;

	private Text AMFPGGLMNAH;

	private RectTransform EENKJPIHAPL;

	private GFButton NDHOMKGBBII;

	private RectTransform BJBMLPGCAHJ;

	private RectTransform OONIHAKEBEG;

	private ScrollListChild HELHNKHPJAG;

	private SuperGridScrollerController HCJADDNCAFI;

	private GFButton GOBBAKOOHBK;

	private RectTransform MKHIDAGGAKH;

	private ScrollListChild OEOABNGPAHJ;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		OFOEGCNALGP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CloseItem");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		EENKJPIHAPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ProgressBg");
		NDHOMKGBBII = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SpecialGet");
		BJBMLPGCAHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFinished");
		OONIHAKEBEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUnFinished");
		HELHNKHPJAG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabList");
		HCJADDNCAFI = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTargetList");
		GOBBAKOOHBK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AllTaskGet");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		OEOABNGPAHJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpReputationTitle");
	}

	public EBCBNFOOKIN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void OBJGMHEFLCC(GameObject PJIBLJBPEAO)
	{
		if (NPJEFJKJDCL.Count <= 0 || !Singleton<ELCLECKEIGP>.Instance.EBLCDFNCHOG())
		{
			return;
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ButtGameV2, NPJEFJKJDCL.ToArray(), (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, EPCAHOLBECB);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BLNADMDHGNK();
		foreach (JKJCNMHAMMP item in LEHELGHALPI)
		{
			item.BFGDLCJNHGK();
		}
		IJOKJBAEJEA();
	}

	[CompilerGenerated]
	private void BKFDJKKMAMN(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, EPCAHOLBECB);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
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

	[CompilerGenerated]
	private void NGJCDEAGCEI(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			BLNADMDHGNK();
		}
	}

	private void EPCAHOLBECB()
	{
		BLNADMDHGNK();
		foreach (JKJCNMHAMMP item in LEHELGHALPI)
		{
			item.BFGDLCJNHGK();
		}
		IJOKJBAEJEA();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void EPBPHKKPMDK()
	{
		NPJEFJKJDCL.Clear();
		foreach (GACIPJJMPHF item in KHEGKNONBAE)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ButtGameV2, item.BGDKPFLMGCN) == PNJFNFMIEAA.CanReceive)
			{
				NPJEFJKJDCL.Add(item.BGDKPFLMGCN);
			}
		}
		MKHIDAGGAKH.KJKHOEOBEPE(NPJEFJKJDCL.Count > 0);
	}

	private void PDCHPLFDNDH(GameObject PJIBLJBPEAO)
	{
		Singleton<ELCLECKEIGP>.Instance.IPDFMCNPALI(DAECCEJLGBO.LobbyGamTypeButtGame, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				BLNADMDHGNK();
			}
		});
	}

	private void HJOMJBKODMC()
	{
		GDAFPBPJKPG.HNHNMLLJGOI(PMFPKGHKKNI);
		OFOEGCNALGP.HNHNMLLJGOI(PMFPKGHKKNI);
		NDHOMKGBBII.HNHNMLLJGOI(PDCHPLFDNDH);
		GOBBAKOOHBK.HNHNMLLJGOI(OBJGMHEFLCC);
		HCJADDNCAFI.FNDPOPNPFMI = KFPHNKPNIPP;
		HCJADDNCAFI.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void BLNADMDHGNK()
	{
		uint num = 0u;
		uint num2 = 0u;
		foreach (DLCKIJMFIAL item in JOIIJNEBKOB)
		{
			KGPEDMPELBH dataById = LKPKEOCIFAI.GPPLGHBFOMK.GetDataById(item.OFKAECKPDPN.OLJNLKIMMFB);
			if (dataById == null)
			{
				continue;
			}
			foreach (uint item2 in dataById.NCJEBBJBGDG)
			{
				num++;
				if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ButtGameV2, item2) != PNJFNFMIEAA.NotComplete)
				{
					num2++;
				}
			}
		}
		KGPEDMPELBH dataById2 = LKPKEOCIFAI.GPPLGHBFOMK.GetDataById(Singleton<ELCLECKEIGP>.Instance.JFAKHFNKKGD.NMILBIFJKLP);
		if (dataById2 != null)
		{
			foreach (uint item3 in dataById2.NCJEBBJBGDG)
			{
				num++;
				if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ButtGameV2, item3) != PNJFNFMIEAA.NotComplete)
				{
					num2++;
				}
			}
		}
		float num3 = (float)num2 / (float)num;
		AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802526), Mathf.CeilToInt(num3 * 100f));
		float y = Mathf.Lerp(-90f, 93f, num3);
		EENKJPIHAPL.anchoredPosition = new Vector2(0f, y);
		uint num4 = 0u;
		foreach (KeyValuePair<uint, uint> item4 in Singleton<ELCLECKEIGP>.Instance.JFAKHFNKKGD.AGIAEBKPEIM)
		{
			num4 = item4.Key;
		}
		OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num4);
		uint num5 = PLNOKHGIEKN.HFKGKBDACPP((LGKMAACCKOO)dataById3.PAPJDGEPNMB, dataById3.IHCHOJFOAAJ);
		LCNDODPFMJK dataById4 = LKPKEOCIFAI.PGCEGBCHNLE.GetDataById(num5);
		if (dataById4 != null)
		{
			if (GLGGJDFIDFB == null)
			{
				GLGGJDFIDFB = new HGCHPJOHMAA(OEOABNGPAHJ.GHHMGPGKEBD());
			}
			GLGGJDFIDFB.PKBKGFGNFBL(dataById4.IHCHOJFOAAJ);
			GLGGJDFIDFB.AEODKCAPBCM(NMBFAHLNFFF: false);
		}
		bool flag = Singleton<ELCLECKEIGP>.Instance.HALMBBOFNMJ;
		BJBMLPGCAHJ.KJKHOEOBEPE(flag);
		OONIHAKEBEG.KJKHOEOBEPE(!flag && num2 < num);
		NDHOMKGBBII.KJKHOEOBEPE(!flag && num2 == num);
	}

	private void PGCDAOHKLNO()
	{
		foreach (JKJCNMHAMMP item in LEHELGHALPI)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < 2; i++)
		{
			JKJCNMHAMMP jKJCNMHAMMP;
			if (i < LEHELGHALPI.Count)
			{
				jKJCNMHAMMP = LEHELGHALPI.get_Item(i);
			}
			else
			{
				jKJCNMHAMMP = new JKJCNMHAMMP(HELHNKHPJAG.GHHMGPGKEBD());
				LEHELGHALPI.Add(jKJCNMHAMMP);
			}
			jKJCNMHAMMP.PKBKGFGNFBL(i, HNCAGCBCKOL);
			jKJCNMHAMMP.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		NMJGIKODDBJ = 0;
		if (Singleton<ELCLECKEIGP>.Instance.LIEGBCPFOOM())
		{
			NMJGIKODDBJ = 1;
		}
		HNCAGCBCKOL(LEHELGHALPI.get_Item(NMJGIKODDBJ));
	}

	private void HNCAGCBCKOL(JKJCNMHAMMP OIAPNLFMIFI)
	{
		if (NNLHMFBCFBI != null)
		{
			NNLHMFBCFBI.OnSelect(GFDABLKFBKG: false);
		}
		NNLHMFBCFBI = OIAPNLFMIFI;
		NNLHMFBCFBI.OnSelect(GFDABLKFBKG: true);
		IJOKJBAEJEA();
	}

	protected override void FALCDMCOLAO()
	{
		if (GLGGJDFIDFB != null)
		{
			GLGGJDFIDFB.MHEEICBDOEE();
			GLGGJDFIDFB = null;
		}
		base.FALCDMCOLAO();
	}

	public void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		DKLJNOIDNMF iMBDBDFDNLH = new DKLJNOIDNMF(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void OJCCDAKGFGH()
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, EPCAHOLBECB);
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HJOMJBKODMC();
		MPIAOFKJOIP();
		PGCDAOHKLNO();
		BLNADMDHGNK();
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

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as DKLJNOIDNMF).PKBKGFGNFBL(KHEGKNONBAE.get_Item(JFDBEBMJNEE), OJCCDAKGFGH);
	}

	private void MPIAOFKJOIP()
	{
		JOIIJNEBKOB = Singleton<ELCLECKEIGP>.Instance.NFBEEBMJGGG;
		FICNCDIILMD = Singleton<ELCLECKEIGP>.Instance.GGCMGGJNMDD;
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	private void IJOKJBAEJEA()
	{
		KHEGKNONBAE.Clear();
		if (NNLHMFBCFBI.EOPPKHCIGKG == 0)
		{
			foreach (DLCKIJMFIAL item in JOIIJNEBKOB)
			{
				KGPEDMPELBH dataById = LKPKEOCIFAI.GPPLGHBFOMK.GetDataById(item.OFKAECKPDPN.OLJNLKIMMFB);
				if (dataById == null)
				{
					continue;
				}
				foreach (uint item2 in dataById.NCJEBBJBGDG)
				{
					GACIPJJMPHF dataById2 = LKPKEOCIFAI.MCDMMBGKNKF.GetDataById(item2);
					KHEGKNONBAE.Add(dataById2);
				}
			}
		}
		else
		{
			KGPEDMPELBH dataById3 = LKPKEOCIFAI.GPPLGHBFOMK.GetDataById(Singleton<ELCLECKEIGP>.Instance.JFAKHFNKKGD.NMILBIFJKLP);
			if (dataById3 != null)
			{
				foreach (uint item3 in dataById3.NCJEBBJBGDG)
				{
					GACIPJJMPHF dataById4 = LKPKEOCIFAI.MCDMMBGKNKF.GetDataById(item3);
					KHEGKNONBAE.Add(dataById4);
				}
			}
		}
		KHEGKNONBAE.Sort((GACIPJJMPHF a, GACIPJJMPHF b) =>
		{
			PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ButtGameV2, a.BGDKPFLMGCN);
			PNJFNFMIEAA pNJFNFMIEAA2 = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ButtGameV2, b.BGDKPFLMGCN);
			if (pNJFNFMIEAA != pNJFNFMIEAA2)
			{
				if (pNJFNFMIEAA >= pNJFNFMIEAA2)
				{
					return 1;
				}
				return -1;
			}
			return (a.BGDKPFLMGCN >= b.BGDKPFLMGCN) ? 1 : (-1);
		});
		EPBPHKKPMDK();
		HCJADDNCAFI.NDHGHLJMJKB = KHEGKNONBAE.Count;
		HCJADDNCAFI.CHMBEHKCGJE(0);
		HCJADDNCAFI.OOBMAFNFHCM();
	}
}
