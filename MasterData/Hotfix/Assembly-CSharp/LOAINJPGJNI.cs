using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LOAINJPGJNI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public KLEDKMBBEAH DGHAPLOIMPJ;

	private List<ECEMPIEMBNG> NPKCJLCMKMB = new List<ECEMPIEMBNG>();

	private MBODMMLLPAP HINBFAIAKCA;

	private List<GBOKEKAKPKC> EPBKKELNHHL = new List<GBOKEKAKPKC>();

	private List<uint> DNGGHEFGKHK = new List<uint>();

	private Transform NICEHNECACO;

	private long JIOKLLGBMKC;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text LDIMAGLOLCN;

	private Text ALECGJNLLNK;

	private Text MIFDJNKHAEC;

	private Text AEAEMNGPIFA;

	private Text IADLJMFMNIA;

	private Text PHFCKFEONJG;

	private Text PEBCCEFGHHI;

	private Text DAHMOOJFHIJ;

	private Text IFEMHMHCCEJ;

	private Text DLOHGCHCJOH;

	private GFButton MDNNIHFHOLM;

	private GFButton HMFCGGCGBPL;

	private GFButton KCALLPGJFFH;

	private GFButton BIIIDIOELAD;

	private Button KGPELNCJHAK;

	private Button ANFPIKIKCMI;

	private Button EHEHFLOKMCG;

	private Button GGMOOAPGDEF;

	private Button NDENDEBPJPF;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HLCPHHNFPDO;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private ScrollListChild CAGOOGALKNF;

	private SuperGridScrollerController CMKMNMPAKDE;

	private UICountdown EDJIEEPHKDG;

	private Image NAEGPANPOOB;

	private RectTransform AHMDINAPALP;

	private RectTransform EJIOKAIMHHP;

	private RectTransform AAAPKKGJLJO;

	private RectTransform GOBDLKCENFC;

	private RectTransform JPJMBCANJEO;

	private RectTransform HHAKNOHOAPH;

	private ScrollListChild HFCDFGCKHPB;

	private Image GHBKMFFNKCP;

	private Image LIPEHOILKHA;

	private Image JDGFGOFIFOD;

	private void KBLIBCDBGOL()
	{
		NICEHNECACO = HFCDFGCKHPB.GHHMGPGKEBD();
		MHCKECCEIAH.DCCGIKDBLPO(NICEHNECACO.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_SelfButton")).onClick = HMFMPPPOKIJ;
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(KGPELNCJHAK).onClick = FANAMNEBJNH;
		MHCKECCEIAH.DCCGIKDBLPO(ANFPIKIKCMI).onClick = AEACBMHFPID;
		MHCKECCEIAH.DCCGIKDBLPO(BIIIDIOELAD).onClick = FACEKGCKGEN;
		MHCKECCEIAH.DCCGIKDBLPO(KCALLPGJFFH).onClick = FEECGHOOBME;
		MHCKECCEIAH.DCCGIKDBLPO(EHEHFLOKMCG).onClick = CBFDECDAMON;
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = FKKHFNPNKLA;
		MHCKECCEIAH.DCCGIKDBLPO(NDENDEBPJPF).onClick = PEMFCNLAKNK;
	}

	private void FEECGHOOBME(GameObject PJIBLJBPEAO)
	{
		Transform transform = KCALLPGJFFH.transform;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(LKPKEOCIFAI.LLICJMKAENC.PDKOKMDGIHH);
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(transform.gameObject, dataById, Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(LKPKEOCIFAI.LLICJMKAENC.PDKOKMDGIHH, 0L), FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
	}

	private void OHBEJDOCNFI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OAEOJAPHKIM();
	}

	private void FKKHFNPNKLA(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildBattleScorelRewardDialog);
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

	protected override void BLCJCOKPOPD()
	{
		base.BLCJCOKPOPD();
		Singleton<BGOLELMCJCK>.Instance.OFBMGHEDEHL = DGHAPLOIMPJ;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, OHBEJDOCNFI);
		for (int i = 0; i < EPBKKELNHHL.Count; i++)
		{
			EPBKKELNHHL.get_Item(i).MHEEICBDOEE();
		}
		EPBKKELNHHL.Clear();
	}

	private void CADBIKEJECO(int JFDBEBMJNEE)
	{
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(GMDHDIBKINA.PCPIHLKLLOC);
		if (JFDBEBMJNEE == 0)
		{
			BIIIDIOELAD.interactable = true;
			AAAPKKGJLJO.KJKHOEOBEPE(JLDANEKNAAH: false);
			BIIIDIOELAD.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			AAAPKKGJLJO.KJKHOEOBEPE(!flag);
			BIIIDIOELAD.KJKHOEOBEPE(flag);
			BIIIDIOELAD.interactable = flag;
		}
		GOBDLKCENFC.KJKHOEOBEPE(JFDBEBMJNEE == 0);
		JPJMBCANJEO.KJKHOEOBEPE(JFDBEBMJNEE == 1);
		AHMDINAPALP.KJKHOEOBEPE(JLDANEKNAAH: false);
		EJIOKAIMHHP.KJKHOEOBEPE(!flag);
		DGHAPLOIMPJ = (KLEDKMBBEAH)JFDBEBMJNEE;
		for (int i = 0; i < NPKCJLCMKMB.Count; i++)
		{
			NPKCJLCMKMB.get_Item(i).HOPDCOGJBBN(i != (int)DGHAPLOIMPJ);
		}
	}

	private void FACEKGCKGEN(GameObject PJIBLJBPEAO)
	{
		if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(LKPKEOCIFAI.LLICJMKAENC.PDKOKMDGIHH, 0L) <= 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(390266));
		}
		else
		{
			Singleton<BGOLELMCJCK>.Instance.PHAJIFJJHCG(CNEKEKIEJDE);
		}
	}

	public LOAINJPGJNI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void PEMFCNLAKNK(GameObject PJIBLJBPEAO)
	{
		Singleton<BGOLELMCJCK>.Instance.NCJKCAKKDLB((int o) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildBattleReportPanel);
		});
	}

	private void NHKPIAIPJAG(object BLBAOLKJKLI)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		Singleton<BGOLELMCJCK>.Instance.OIAJDEKCKGD();
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, OHBEJDOCNFI);
		Singleton<BGOLELMCJCK>.Instance.PHAJIFJJHCG((int BPHHALPPCME) =>
		{
			if (BPHHALPPCME == -1000001)
			{
				CIBHKKGJLFC();
				MAIFJPCNBGP();
			}
		});
		bool flag = PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + GMDHDIBKINA.BGLLKADJDOO, 0) == 1;
		bool flag2 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(GMDHDIBKINA.PCPIHLKLLOC);
		if (flag2)
		{
			DGHAPLOIMPJ = KLEDKMBBEAH.Boss;
		}
		if (flag2 && !flag)
		{
			PDOCNHDPILG.LKIEPGNONHF(HOMJKCMHFCE.OEFJKLGKDEC(390152));
			PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + GMDHDIBKINA.BGLLKADJDOO, 1);
		}
		CIBHKKGJLFC(LDIKKALICGJ: true);
	}

	private void HEGOGHKPHMJ()
	{
		uint num = HINBFAIAKCA.AHKECFPCJMB;
		uint num2 = Singleton<BGOLELMCJCK>.Instance.MHGAHHKJAFJ;
		MEPCGBPLBCN dataById = LKPKEOCIFAI.EMGNJCGAOEH.GetDataById(num2);
		if (dataById == null)
		{
			return;
		}
		List<uint> list = new List<uint>();
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			list.Add(dataById.BJHIGAPDGBP[i]);
		}
		DNGGHEFGKHK.Clear();
		DNGGHEFGKHK.Add(HINBFAIAKCA.CPDJOLKJDGL);
		for (int j = 0; j < list.Count; j++)
		{
			uint num3 = list.get_Item(j);
			BAIKBMBFLNB dataById2 = LKPKEOCIFAI.BNHLMENJBNG.GetDataById(num3);
			if (dataById2.PAPJDGEPNMB == num)
			{
				DNGGHEFGKHK.Add(dataById2.CPDJOLKJDGL);
			}
		}
		for (int k = 0; k < DNGGHEFGKHK.Count; k++)
		{
			GBOKEKAKPKC gBOKEKAKPKC = null;
			if (k >= EPBKKELNHHL.Count)
			{
				gBOKEKAKPKC = new GBOKEKAKPKC(EMDFAECEFCL.GHHMGPGKEBD());
				EPBKKELNHHL.Add(gBOKEKAKPKC);
			}
			else
			{
				gBOKEKAKPKC = EPBKKELNHHL.get_Item(k);
			}
			gBOKEKAKPKC.GKOPGIJOEEI(k == 0);
			gBOKEKAKPKC.JIPEOGLNGFO(k != 0);
			gBOKEKAKPKC.PKBKGFGNFBL(DNGGHEFGKHK.get_Item(k));
		}
	}

	private void NONEMIPNFEJ(object BPNAMLNEDMJ)
	{
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= JIOKLLGBMKC)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(390264), null, NHKPIAIPJAG, KOOODOBOGBA.OFPKOLFGBEM.Default);
			if (IGGJIGCDGHA != null)
			{
				IGGJIGCDGHA.OFCHJEBIIKP();
				IGGJIGCDGHA = null;
			}
		}
	}

	private void OAEOJAPHKIM()
	{
		NAEGPANPOOB.sprite = APCFNMEIDEM.NKNPPPJIJLH(LKPKEOCIFAI.LLICJMKAENC.PDKOKMDGIHH);
		PHFCKFEONJG.text = GMDHDIBKINA.ACHILIOFOBE.ToString();
		int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(LKPKEOCIFAI.LLICJMKAENC.PDKOKMDGIHH, 0L);
		PHFCKFEONJG.color = ((num > 0) ? OGHFECDKBND.AJGLLNPBLFN : OGHFECDKBND.PKGCJACBLPD);
	}

	[CompilerGenerated]
	private void NPONELLBBMF(int BPHHALPPCME)
	{
		if (BPHHALPPCME == -1000001)
		{
			CIBHKKGJLFC();
			MAIFJPCNBGP();
		}
	}

	private void CBNJPGOLJHB()
	{
		HINBFAIAKCA = LKPKEOCIFAI.CGELICDEEND.GetDataById(Singleton<BGOLELMCJCK>.Instance.PFINJNBFBFG);
		if (HINBFAIAKCA != null)
		{
			HEGOGHKPHMJ();
		}
	}

	private void CNEKEKIEJDE(int MKMECBCAONH)
	{
		if (MKMECBCAONH == -1000001)
		{
			uint num = 0u;
			num = ((DGHAPLOIMPJ != KLEDKMBBEAH.Normal) ? Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.HMOLKMKFDOI : Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.NFCDDCGBLKM);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildFleetPanel, num);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		MAIFJPCNBGP();
	}

	private void MAIFJPCNBGP()
	{
		bool jLDANEKNAAH = Singleton<BGOLELMCJCK>.Instance.FMJGBJPNLOP() > 0;
		HHAKNOHOAPH.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		IADLJMFMNIA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Buff");
		PHFCKFEONJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_2");
		PEBCCEFGHHI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name0");
		DAHMOOJFHIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name1");
		IFEMHMHCCEJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name2");
		DLOHGCHCJOH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Condition");
		MDNNIHFHOLM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Battle1");
		HMFCGGCGBPL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Battle2");
		KCALLPGJFFH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpConsume");
		BIIIDIOELAD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WeeklyStart");
		KGPELNCJHAK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpQuery");
		ANFPIKIKCMI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Info1");
		EHEHFLOKMCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Rank");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Reward");
		NDENDEBPJPF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BattleInfo");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HLCPHHNFPDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_1");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		EDJIEEPHKDG = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_TimeCountdown");
		NAEGPANPOOB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CostItem");
		AHMDINAPALP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock1");
		EJIOKAIMHHP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock2");
		HHAKNOHOAPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint0");
		GOBDLKCENFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BattleBg1");
		JPJMBCANJEO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BattleBg2");
		AAAPKKGJLJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StartLock");
		HFCDFGCKHPB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_ChildCurrency");
		GHBKMFFNKCP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImgBoss");
		LIPEHOILKHA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImgBg");
		JDGFGOFIFOD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImgBgRGB");
	}

	private void AEACBMHFPID(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildEnemyDetailsDialog, KLEDKMBBEAH.Normal);
	}

	private void FANAMNEBJNH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildEnemyDetailsDialog, KLEDKMBBEAH.Boss);
	}

	private void CBFDECDAMON(GameObject PJIBLJBPEAO)
	{
		Singleton<BGOLELMCJCK>.Instance.IJHGJFGDKKI(GMDHDIBKINA.DFBAMJMDJBB, GMDHDIBKINA.GJDGDAFFBNL, (int o) =>
		{
			if (o == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildBattleRankPanel);
			}
		});
	}

	private void CIBHKKGJLFC(bool LDIKKALICGJ = false)
	{
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(390142);
		ALECGJNLLNK.text = Singleton<BGOLELMCJCK>.Instance.GICPGENGDIP.ToString();
		MIFDJNKHAEC.text = Singleton<BGOLELMCJCK>.Instance.LBPLNFOLKLG.ToString();
		IADLJMFMNIA.text = HOMJKCMHFCE.OEFJKLGKDEC(390180);
		OAEOJAPHKIM();
		for (int i = 0; i < 2; i++)
		{
			ECEMPIEMBNG eCEMPIEMBNG = null;
			if (NPKCJLCMKMB.Count > i)
			{
				eCEMPIEMBNG = NPKCJLCMKMB.get_Item(i);
			}
			else
			{
				eCEMPIEMBNG = ((i != 0) ? new ECEMPIEMBNG(HMFCGGCGBPL.transform) : new ECEMPIEMBNG(MDNNIHFHOLM.transform));
				NPKCJLCMKMB.Add(eCEMPIEMBNG);
			}
			eCEMPIEMBNG.MACBMMFILFM(i, CADBIKEJECO);
		}
		JIOKLLGBMKC = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.OLHCEDOOEKK;
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		EDJIEEPHKDG.GMBABDPHHIL(JIOKLLGBMKC);
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		IGGJIGCDGHA = JMNKAHAFJKC(1f, NONEMIPNFEJ, null, (int)(JIOKLLGBMKC - num));
		uint num2 = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.HMOLKMKFDOI;
		BIMHNPFDLLC dataById = LKPKEOCIFAI.CILKOPPBDIP.GetDataById(num2);
		if (dataById.KLPGHIAFNLC.Length > 0)
		{
			Sprite sprite = APCFNMEIDEM.CBCCOEEJCOB(dataById.KLPGHIAFNLC);
			if (sprite != null)
			{
				GHBKMFFNKCP.sprite = sprite;
			}
		}
		if (dataById.OFCGONAHHGK.Length > 0)
		{
			Sprite sprite2 = APCFNMEIDEM.CBCCOEEJCOB(dataById.OFCGONAHHGK);
			if (sprite2 != null)
			{
				LIPEHOILKHA.sprite = sprite2;
				JDGFGOFIFOD.sprite = sprite2;
			}
		}
		CBNJPGOLJHB();
		CADBIKEJECO((int)DGHAPLOIMPJ);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		DGHAPLOIMPJ = Singleton<BGOLELMCJCK>.Instance.OFBMGHEDEHL;
		CIBHKKGJLFC();
		Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG();
	}

	private void HMFMPPPOKIJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComStaminaGetDialogV2);
	}
}
