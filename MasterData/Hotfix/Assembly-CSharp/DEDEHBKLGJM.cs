using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DEDEHBKLGJM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int OLDBJFLEMJK;

	private uint OEMMPJMGKKG;

	private List<MJHJCPICCOD> HKHDFAGOPLN = new List<MJHJCPICCOD>();

	private List<BFCCPBCEOEC> HEFILEGMMLN = new List<BFCCPBCEOEC>();

	private List<uint> AGJOCCCMIPO = new List<uint>();

	private int AGABAINNCEO = -1;

	private int FFBLGMBPEBA = -1;

	private uint NIOEODHPOGI;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text GAPBBEOBNKF;

	private Text GFKOPMOJKEN;

	private Text NMOACOHKBKM;

	private GFButton GBILFDGAGCJ;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild ECGBDKGILCI;

	private ScrollListChild LBCDDAOKKNA;

	private SuperGridScrollerController ACKCGHMMJAP;

	private Image GPDMPOCCJEO;

	private RectTransform NGAHDLCHJLE;

	private RectTransform ALPLANPMLIG;

	private RectTransform DHDINCNGIAC;

	private RectTransform MLFEFOEBGHP;

	private RectTransform NLFNEBDFCDK;

	private RectTransform OELPKPBHACI;

	private RectTransform BEPMFGAIJHL;

	private RectTransform HJOMEPICODE;

	private RectTransform LOCAMLCLJGP;

	private Image IOOGPBENLHI;

	private Image EPKOJGCOCJN;

	private Image DHCPKJFPDPH;

	private Image JBLLFDCJFNP;

	private Text DCMBJCNLOPN;

	private void KDDCIJOHGBG(int EGFHHKANAJM, KBBJDCJPABD OFKAECKPDPN)
	{
		bool flag = Singleton<BGOLELMCJCK>.Instance.ABCPDDIOOJG.CBLHHMLLKCE >= OFKAECKPDPN.BJHIGAPDGBP;
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(OFKAECKPDPN.CBJDALBBPGD);
		GAPBBEOBNKF.text = "Lv." + OFKAECKPDPN.CBLHHMLLKCE;
		if (flag)
		{
			GFKOPMOJKEN.text = "";
			NMOACOHKBKM.text = "";
		}
		else
		{
			GFKOPMOJKEN.text = string.Concat(Singleton<BGOLELMCJCK>.Instance.ABCPDDIOOJG.LDGIGHCJCIM);
			NMOACOHKBKM.text = "/" + OFKAECKPDPN.GOLBJICPKEE;
		}
		GPDMPOCCJEO.fillAmount = ((OFKAECKPDPN.GOLBJICPKEE == 0) ? 1f : ((float)Singleton<BGOLELMCJCK>.Instance.ABCPDDIOOJG.LDGIGHCJCIM * 1f / (float)OFKAECKPDPN.GOLBJICPKEE));
		OELPKPBHACI.gameObject.JMHGAPHAOEO(flag && EGFHHKANAJM == 0);
		BEPMFGAIJHL.gameObject.JMHGAPHAOEO(flag && EGFHHKANAJM > 0);
		NLFNEBDFCDK.gameObject.JMHGAPHAOEO(!flag && EGFHHKANAJM == 0);
		HJOMEPICODE.gameObject.JMHGAPHAOEO(!flag && EGFHHKANAJM > 0);
		NGAHDLCHJLE.gameObject.JMHGAPHAOEO(!flag);
		ALPLANPMLIG.gameObject.JMHGAPHAOEO(flag);
		IOOGPBENLHI.sprite = APCFNMEIDEM.OBCOFMDHLHD(OFKAECKPDPN.BJDKMKPAKCL);
		EPKOJGCOCJN.sprite = APCFNMEIDEM.OBCOFMDHLHD(OFKAECKPDPN.BJDKMKPAKCL);
		DHCPKJFPDPH.sprite = APCFNMEIDEM.OBCOFMDHLHD(OFKAECKPDPN.BJDKMKPAKCL);
		JBLLFDCJFNP.sprite = APCFNMEIDEM.OBCOFMDHLHD(OFKAECKPDPN.BJDKMKPAKCL);
		DHDINCNGIAC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		MLFEFOEBGHP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		DCMBJCNLOPN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		switch (OFKAECKPDPN.NLCEOGLCJCH)
		{
		case 1u:
			DCMBJCNLOPN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			DCMBJCNLOPN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390215), OFKAECKPDPN.ACEEEDMKNEL);
			break;
		case 2u:
		{
			MLFEFOEBGHP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			for (int k = 0; k < HKHDFAGOPLN.Count; k++)
			{
				HKHDFAGOPLN.get_Item(k).FPNPPHIPMGF(JMIBAFKJDJF: false);
			}
			MJHJCPICCOD mJHJCPICCOD2;
			if (HKHDFAGOPLN.Count <= 0)
			{
				mJHJCPICCOD2 = new MJHJCPICCOD(ECGBDKGILCI.GHHMGPGKEBD());
				HKHDFAGOPLN.Add(mJHJCPICCOD2);
			}
			else
			{
				mJHJCPICCOD2 = HKHDFAGOPLN.get_Item(0);
			}
			mJHJCPICCOD2.FPNPPHIPMGF(JMIBAFKJDJF: true);
			if (OFKAECKPDPN.DILOLAPPCCD != 0)
			{
				mJHJCPICCOD2.OEFDOBHINHI(OFKAECKPDPN.DILOLAPPCCD, 0, 0L);
			}
			break;
		}
		case 3u:
		{
			DHDINCNGIAC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			for (int j = 0; j < HEFILEGMMLN.Count; j++)
			{
				HEFILEGMMLN.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
			}
			int num2 = 0;
			{
				foreach (KeyValuePair<uint, uint> item in OFKAECKPDPN.CANCEBCIDKF)
				{
					BFCCPBCEOEC bFCCPBCEOEC;
					if (HEFILEGMMLN.Count <= num2)
					{
						bFCCPBCEOEC = new BFCCPBCEOEC(Object.Instantiate(LOCAMLCLJGP, LOCAMLCLJGP.parent));
						HEFILEGMMLN.Add(bFCCPBCEOEC);
					}
					else
					{
						bFCCPBCEOEC = HEFILEGMMLN.get_Item(num2);
					}
					num2++;
					bFCCPBCEOEC.AGHHMENBCAK(IDJOLHPECMD: true);
					bFCCPBCEOEC.PKBKGFGNFBL(item.Key, item.Value);
				}
				break;
			}
		}
		case 4u:
		{
			MLFEFOEBGHP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			for (int l = 0; l < HKHDFAGOPLN.Count; l++)
			{
				HKHDFAGOPLN.get_Item(l).FPNPPHIPMGF(JMIBAFKJDJF: false);
			}
			MJHJCPICCOD mJHJCPICCOD3;
			if (HKHDFAGOPLN.Count <= 0)
			{
				mJHJCPICCOD3 = new MJHJCPICCOD(ECGBDKGILCI.GHHMGPGKEBD());
				HKHDFAGOPLN.Add(mJHJCPICCOD3);
			}
			else
			{
				mJHJCPICCOD3 = HKHDFAGOPLN.get_Item(0);
			}
			mJHJCPICCOD3.FPNPPHIPMGF(JMIBAFKJDJF: true);
			mJHJCPICCOD3.OEFDOBHINHI(OFKAECKPDPN.OPJCIJGPBFD, 0, 0L);
			break;
		}
		case 5u:
		{
			MLFEFOEBGHP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			for (int i = 0; i < HKHDFAGOPLN.Count; i++)
			{
				HKHDFAGOPLN.get_Item(i).FPNPPHIPMGF(JMIBAFKJDJF: false);
			}
			int num = 0;
			{
				foreach (KeyValuePair<uint, uint> item2 in OFKAECKPDPN.GEHGMPEGIGK)
				{
					MJHJCPICCOD mJHJCPICCOD;
					if (HKHDFAGOPLN.Count <= num)
					{
						mJHJCPICCOD = new MJHJCPICCOD(ECGBDKGILCI.GHHMGPGKEBD());
						HKHDFAGOPLN.Add(mJHJCPICCOD);
					}
					else
					{
						mJHJCPICCOD = HKHDFAGOPLN.get_Item(0);
					}
					num++;
					mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
					mJHJCPICCOD.OEFDOBHINHI(item2.Key, (int)item2.Value, 0L);
				}
				break;
			}
		}
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void KCAFNEBNAKD(int JFDBEBMJNEE, int EGFHHKANAJM, uint PDCENGFIBDB)
	{
		AGABAINNCEO = JFDBEBMJNEE;
		FFBLGMBPEBA = EGFHHKANAJM;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.IABMINFEPCA.GetDataById(PDCENGFIBDB)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			KBBJDCJPABD dataById = LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(repeatedField[EGFHHKANAJM]);
			KDDCIJOHGBG(EGFHHKANAJM, dataById);
		}
		List<LoopGridViewItem> list = ACKCGHMMJAP.MPMPDFCPKKC();
		for (int i = 0; i < list.Count; i++)
		{
			(list.get_Item(i).DMLAAAJAFLL as OBPOFCEMPNL).GHFBIPNAGJM(JFDBEBMJNEE, EGFHHKANAJM);
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		OBPOFCEMPNL oBPOFCEMPNL = OIAPNLFMIFI.DMLAAAJAFLL as OBPOFCEMPNL;
		KBBJDCJPABD dataById = LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(AGJOCCCMIPO.get_Item(JFDBEBMJNEE));
		oBPOFCEMPNL.PKBKGFGNFBL(JFDBEBMJNEE, dataById.CBLHHMLLKCE, NIOEODHPOGI);
		oBPOFCEMPNL.PPCLPDHBEPJ(KCAFNEBNAKD);
		if (AGABAINNCEO > -1 && AGABAINNCEO > -1)
		{
			oBPOFCEMPNL.GHFBIPNAGJM(AGABAINNCEO, FFBLGMBPEBA);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGuildLvInfoPanel);
	}

	public DEDEHBKLGJM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void NMGGHMIEONN()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GBILFDGAGCJ).onClick = ACJBLNLOFLF;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = CFDDNGDEHAC;
		ACKCGHMMJAP.FNDPOPNPFMI = KFPHNKPNIPP;
		ACKCGHMMJAP.PLPAJEHLGFB = IBKHNIKNMJB;
		LKPKEOCIFAI.IABMINFEPCA.ForcePreLoadAll();
		LOCAMLCLJGP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	private void CFDDNGDEHAC(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BBFBOONIANN();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void BBFBOONIANN()
	{
		for (int num = (int)LKPKEOCIFAI.IABMINFEPCA.Count - 1; num > -1; num--)
		{
			AGJOCCCMIPO.Add(LKPKEOCIFAI.IABMINFEPCA[num].BJHIGAPDGBP[0]);
		}
		AGJOCCCMIPO.Sort();
		AGJOCCCMIPO.Reverse();
		NIOEODHPOGI = LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(AGJOCCCMIPO.get_Item(0)).CBLHHMLLKCE;
		ACKCGHMMJAP.NDHGHLJMJKB = AGJOCCCMIPO.Count;
		KBBJDCJPABD dataById = LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(Singleton<BGOLELMCJCK>.Instance.ABCPDDIOOJG.CBLHHMLLKCE);
		OLDBJFLEMJK = AGJOCCCMIPO.Count - (int)dataById.CBLHHMLLKCE;
		OEMMPJMGKKG = dataById.CBLHHMLLKCE;
		ACKCGHMMJAP.CHMBEHKCGJE(OLDBJFLEMJK);
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(3, (object BPNAMLNEDMJ) =>
		{
			KCAFNEBNAKD(OLDBJFLEMJK, 0, OEMMPJMGKKG);
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NMGGHMIEONN();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		GFKOPMOJKEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NowNum");
		NMOACOHKBKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MaxNum");
		GBILFDGAGCJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Location");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		ECGBDKGILCI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Item");
		LBCDDAOKKNA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnLocation");
		ACKCGHMMJAP = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpLvList");
		GPDMPOCCJEO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImgProBar");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		ALPLANPMLIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Opened");
		DHDINCNGIAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AttriList");
		MLFEFOEBGHP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardList");
		NLFNEBDFCDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnActived");
		OELPKPBHACI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Actived");
		BEPMFGAIJHL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Actived_S");
		HJOMEPICODE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnActived_S");
		LOCAMLCLJGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpAttri");
		IOOGPBENLHI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon1");
		EPKOJGCOCJN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon2");
		DHCPKJFPDPH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon3");
		JBLLFDCJFNP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon4");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
	}

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		OBPOFCEMPNL iMBDBDFDNLH = new OBPOFCEMPNL(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void EFOGNPFLIKJ(object BPNAMLNEDMJ)
	{
		KCAFNEBNAKD(OLDBJFLEMJK, 0, OEMMPJMGKKG);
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

	private void ACJBLNLOFLF(GameObject PJIBLJBPEAO)
	{
		ACKCGHMMJAP.CHMBEHKCGJE(OLDBJFLEMJK);
		KCAFNEBNAKD(OLDBJFLEMJK, 0, OEMMPJMGKKG);
	}
}
