using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BAFAHBBFIKC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class ABMEDMOEPFG
	{
		public IMOLPBLPBNB EMJFPDEDCPB;

		public DECNAKOAMAE HBIHPMJBDCB;

		public int JKGCDHFGLEF = -1;

		public ABMEDMOEPFG(DECNAKOAMAE IAODALOHIHI, IMOLPBLPBNB MJEDOEIJGNA = IMOLPBLPBNB.ShowPanel)
		{
			HBIHPMJBDCB = IAODALOHIHI;
			EMJFPDEDCPB = MJEDOEIJGNA;
		}
	}

	public enum IMOLPBLPBNB
	{
		ShowPanel,
		Instructions,
		BattleAnim
	}

	private DECNAKOAMAE HBIHPMJBDCB;

	public IMOLPBLPBNB NMHOLALFMLG;

	private List<CAHNNGEOBAG> ADIKDFEAKNF;

	private List<BGIOIJJFIIK> DAIDFCAOLMB = new List<BGIOIJJFIIK>();

	private List<KFEBKNPCMMG> MEDPAIMGLHC = new List<KFEBKNPCMMG>();

	public int JKGCDHFGLEF;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text DCLHIBHKHKB;

	private Text LDIMAGLOLCN;

	private GFButton NJCKIDEJAKI;

	private Button MFOACPGPPMN;

	private Button NPLHBCPBHEM;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button AMODDCGEIIO;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private ScrollListChild KFPHODBJGMN;

	private ScrollListChild GDJDFKPFPGI;

	private ScrollListChild CAGOOGALKNF;

	private RectTransform FOCFJHAFIMD;

	private RectTransform IOEGJBHDJDP;

	private RectTransform HKBGGDMJFKF;

	private RectTransform IIFEABDNMHO;

	private RectTransform HDHGLJNFBID;

	private RectTransform ELEHDLHCPND;

	private Text ALECGJNLLNK;

	private Text NLEOHFMBJJE;

	private Text AMFPGGLMNAH;

	private RectTransform JLFPCPPABAN;

	private RectTransform IHPLCLABJPD;

	private RectTransform AGLLMEMILMJ;

	private Image JLIOGFOMENO;

	private ScrollRect MNKKBCOADOF;

	private Image KFMCPBLIPFN;

	private Image PCBJKFFPKEM;

	private Component PELEOCAHBEI;

	private Component OHKAIAMIHAE;

	private RectTransform ODDAPEMABAE;

	private RectTransform OEFCOEKLHDI;

	private Animator KNLOEPNJDIK;

	[CompilerGenerated]
	private void FOHJIEGJCDB(object BPHHALPPCME)
	{
		CAEBIIHMHNN(null);
	}

	private void EMOBGOEIGKJ()
	{
		List<uint> list = new List<uint>(HBIHPMJBDCB.MOELFJNGPDD);
		if (list.Count <= 0)
		{
			return;
		}
		FOCFJHAFIMD.KJKHOEOBEPE(JLDANEKNAAH: true);
		EMDFAECEFCL.PNIJEOPHBEE();
		foreach (uint item in list)
		{
			CEJMNIIBLGD cEJMNIIBLGD = new CEJMNIIBLGD(EMDFAECEFCL.JBJILGPFMHJ());
			KFFHFBDADEM dataById = LKPKEOCIFAI.GEJHFGBDAHK.GetDataById(item);
			cEJMNIIBLGD.PKBKGFGNFBL(dataById);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		NJCKIDEJAKI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpDetailsList");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		NPLHBCPBHEM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Continue");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		AMODDCGEIIO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGuide");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		KFPHODBJGMN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBlessList");
		GDJDFKPFPGI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpHeadList");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		FOCFJHAFIMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReward");
		IOEGJBHDJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTitle");
		HKBGGDMJFKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNow");
		IIFEABDNMHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNormal");
		HDHGLJNFBID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHard");
		ELEHDLHCPND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpInfinite");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		NLEOHFMBJJE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Times");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		JLFPCPPABAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDescribe");
		IHPLCLABJPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Goto");
		AGLLMEMILMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Continue");
		JLIOGFOMENO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgStart");
		MNKKBCOADOF = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpDetailsList");
		KFMCPBLIPFN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NromalBg");
		PCBJKFFPKEM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HardBg");
		PELEOCAHBEI = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_GrpMask");
		OHKAIAMIHAE = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_GrpLine");
		ODDAPEMABAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
		OEFCOEKLHDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTimes");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
	}

	private void IOIHGKOIMOG(int JFDBEBMJNEE)
	{
		if (!IKLGPGLPCHM.ALKIPJHHIFC)
		{
			OJLPKMNGKAN(JFDBEBMJNEE);
			JMNKAHAFJKC(1.5f, (object BPHHALPPCME) =>
			{
				CAEBIIHMHNN(null);
			});
			CAHNNGEOBAG cAHNNGEOBAG = Singleton<IKLGPGLPCHM>.Instance.PHMMBNOCGFB(HBIHPMJBDCB.BJHIGAPDGBP);
			Singleton<CCIBFPNNJGO>.Instance.LNIKIOFCIKN(cAHNNGEOBAG.FGFDEEDIBAO);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public BAFAHBBFIKC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		if (BLBAOLKJKLI.CEGOMBCLFEM is ABMEDMOEPFG aBMEDMOEPFG)
		{
			HBIHPMJBDCB = aBMEDMOEPFG.HBIHPMJBDCB;
			NMHOLALFMLG = aBMEDMOEPFG.EMJFPDEDCPB;
			JKGCDHFGLEF = aBMEDMOEPFG.JKGCDHFGLEF;
		}
		else
		{
			Debug.LogError("UIChessPreWarPanel param is null or invalid type!");
		}
	}

	private void LKFHPIAIMBM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DLPLGNHPJKE.BLLBNFNCDLH();
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(304));
	}

	private void CAEBIIHMHNN(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<IKLGPGLPCHM>.Instance.GPLDAPKOKKC())
		{
			Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
			return;
		}
		int index = Singleton<IKLGPGLPCHM>.Instance.DHONKFBBBDI();
		ADOBOCBBBHF.FLKAPKGNCPM fLKAPKGNCPM = new ADOBOCBBBHF.FLKAPKGNCPM
		{
			HLGOBEKGCCA = HBIHPMJBDCB.IHCHOJFOAAJ,
			LIIDPALFCAF = ADIKDFEAKNF.get_Item(index).IHCHOJFOAAJ
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessCombatMainPanel, fLKAPKGNCPM);
	}

	private void KJHFEAFBJHN()
	{
		KFPHODBJGMN.KJKHOEOBEPE(JLDANEKNAAH: true);
		KFPHODBJGMN.PNIJEOPHBEE();
		List<uint> list = Singleton<IKLGPGLPCHM>.Instance.GECJLCAMAFM();
		if (list.Count > 0)
		{
			foreach (uint item in list)
			{
				new DCFOAJDCEBF(KFPHODBJGMN.JBJILGPFMHJ()).PKBKGFGNFBL(item, MJNNEELLBIL);
			}
		}
		for (int i = list.Count; i < IKLGPGLPCHM.MIOBMOBOHHL; i++)
		{
			new DCFOAJDCEBF(KFPHODBJGMN.JBJILGPFMHJ()).NBOILJEKBNC();
		}
	}

	private void OJLPKMNGKAN(int JFDBEBMJNEE, float MKLGCENPBKL = 0f)
	{
		MNKKBCOADOF.KIAGHBJLGBJ(JFDBEBMJNEE + 1, MKLGCENPBKL);
	}

	private void HPHJIFENFGC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		int index = Singleton<IKLGPGLPCHM>.Instance.DHONKFBBBDI();
		ADOBOCBBBHF.FLKAPKGNCPM fLKAPKGNCPM = new ADOBOCBBBHF.FLKAPKGNCPM
		{
			HLGOBEKGCCA = HBIHPMJBDCB.IHCHOJFOAAJ,
			LIIDPALFCAF = ADIKDFEAKNF.get_Item(index).IHCHOJFOAAJ
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessCombatMainPanel, fLKAPKGNCPM);
	}

	private void JPACMFJFKLL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = DPPLMCHMJPC;
		MHCKECCEIAH.DCCGIKDBLPO(NPLHBCPBHEM).onClick = CAEBIIHMHNN;
		MLMKNPCIAIB(35023u, LKFHPIAIMBM);
	}

	private void DPPLMCHMJPC(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<IKLGPGLPCHM>.Instance.GPLDAPKOKKC())
		{
			Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessChrInfoPanel, HBIHPMJBDCB);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (NMHOLALFMLG == IMOLPBLPBNB.BattleAnim)
		{
			int jFDBEBMJNEE = Singleton<IKLGPGLPCHM>.Instance.DHONKFBBBDI();
			IOIHGKOIMOG(jFDBEBMJNEE);
		}
		else
		{
			int jFDBEBMJNEE2 = Singleton<IKLGPGLPCHM>.Instance.DHONKFBBBDI();
			OJLPKMNGKAN(jFDBEBMJNEE2);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		FFBDLCCICHC();
		BDFMHAAHNBM();
		if (NMHOLALFMLG == IMOLPBLPBNB.ShowPanel)
		{
			MIGIDKIMPCE();
			MAOHOFHNEPI();
			EMOBGOEIGKJ();
			FPOGGJEMLMF();
			EKHCNGLIHIN();
		}
		else if (NMHOLALFMLG == IMOLPBLPBNB.Instructions)
		{
			NLMLALGDONF();
			FMBNCNKFAMG();
			KJHFEAFBJHN();
			EKHCNGLIHIN();
		}
		else
		{
			MIGIDKIMPCE();
		}
	}

	private void FPOGGJEMLMF()
	{
		if ((Singleton<IKLGPGLPCHM>.Instance.MDNLDCOGPDD == null || Singleton<IKLGPGLPCHM>.Instance.MDNLDCOGPDD.GEHOGGPABCP == null || Singleton<IKLGPGLPCHM>.Instance.MDNLDCOGPDD.GEHOGGPABCP.Count <= 0) && Singleton<IKLGPGLPCHM>.Instance.ABEHPMLHEGP().ToList().Count <= 0)
		{
			IHPLCLABJPD.KJKHOEOBEPE(JLDANEKNAAH: true);
			KNLOEPNJDIK.SetBool("Chr", value: false);
		}
		else
		{
			AGLLMEMILMJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			KNLOEPNJDIK.SetBool("Chr", value: true);
		}
	}

	private void FFBDLCCICHC()
	{
		foreach (BGIOIJJFIIK item in DAIDFCAOLMB)
		{
			item.MHEEICBDOEE();
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < ADIKDFEAKNF.Count; i++)
		{
			CAHNNGEOBAG dOIHOGIHGIF = ADIKDFEAKNF.get_Item(i);
			BGIOIJJFIIK bGIOIJJFIIK;
			if (i < DAIDFCAOLMB.Count)
			{
				bGIOIJJFIIK = DAIDFCAOLMB.get_Item(i);
			}
			else
			{
				bGIOIJJFIIK = new BGIOIJJFIIK(FAALMOIFKAC.GHHMGPGKEBD());
				DAIDFCAOLMB.Add(bGIOIJJFIIK);
			}
			bGIOIJJFIIK.AGHHMENBCAK(IDJOLHPECMD: true);
			bGIOIJJFIIK.AGBIEHDPONB(dOIHOGIHGIF, i);
		}
		for (int j = 0; j < ADIKDFEAKNF.Count - 1; j++)
		{
			if (j == 0)
			{
				DAIDFCAOLMB.get_Item(j).DLECCECILAA();
			}
			DAIDFCAOLMB.get_Item(j).KCKMOHCANIL(j);
		}
		if (HBIHPMJBDCB.CNIAKPFKFJF == 1)
		{
			PCBJKFFPKEM.KJKHOEOBEPE(JLDANEKNAAH: false);
			KFMCPBLIPFN.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			PCBJKFFPKEM.KJKHOEOBEPE(JLDANEKNAAH: true);
			KFMCPBLIPFN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void OKPKEGAAOOK(KFEBKNPCMMG OIAPNLFMIFI)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessGuideInsideDialog, OIAPNLFMIFI.FPFOLIDNJCA);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JPACMFJFKLL();
		KNLOEPNJDIK.keepAnimatorControllerStateOnDisable = true;
		ADIKDFEAKNF = Singleton<IKLGPGLPCHM>.Instance.DJFIFHJPIDE(HBIHPMJBDCB.BJHIGAPDGBP);
		if (NMHOLALFMLG == IMOLPBLPBNB.ShowPanel)
		{
			CAHNNGEOBAG cAHNNGEOBAG = Singleton<IKLGPGLPCHM>.Instance.PHMMBNOCGFB(HBIHPMJBDCB.BJHIGAPDGBP);
			Singleton<CCIBFPNNJGO>.Instance.LNIKIOFCIKN(cAHNNGEOBAG.FGFDEEDIBAO);
			Singleton<CCIBFPNNJGO>.Instance.BEOHINMAMGE?.Invoke();
			IKLGPGLPCHM.ALKIPJHHIFC = false;
		}
		Singleton<MessageSystemEx>.Instance.AddListener(FAHAJLEKHAM.GMEnterMission, HPHJIFENFGC);
	}

	private void NLMLALGDONF()
	{
		HKBGGDMJFKF.KJKHOEOBEPE(JLDANEKNAAH: true);
		int count = Singleton<IKLGPGLPCHM>.Instance.MDNLDCOGPDD.GEHOGGPABCP.Count;
		AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(660026), count + 1);
	}

	private void BMFEFFGGCLI(KFEBKNPCMMG OIAPNLFMIFI)
	{
		OOGJAIHBLPG.CAODEIDDDED cAODEIDDDED = new OOGJAIHBLPG.CAODEIDDDED
		{
			JBNLGMDCFFI = HBIHPMJBDCB.IHCHOJFOAAJ,
			GLMHFKJLMDP = OIAPNLFMIFI.FPFOLIDNJCA
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessFunctionInfoDialog, cAODEIDDDED);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (NMHOLALFMLG == IMOLPBLPBNB.ShowPanel)
		{
			int num = Singleton<IKLGPGLPCHM>.Instance.DHONKFBBBDI();
			int num2 = Singleton<IKLGPGLPCHM>.Instance.GGBLFGOOOJE();
			if (num == 0 && num2 == 0)
			{
				Singleton<IKLGPGLPCHM>.Instance.DOBPAACKKAN((int errorCode) =>
				{
					if (errorCode == -1000001)
					{
						DLPLGNHPJKE.BLLBNFNCDLH();
					}
				});
			}
			else
			{
				DLPLGNHPJKE.JLJLBADHDBO(HOMJKCMHFCE.OEFJKLGKDEC(660035), "RoomExitTip", () =>
				{
					DLPLGNHPJKE.BLLBNFNCDLH();
				});
			}
		}
		else if (NMHOLALFMLG == IMOLPBLPBNB.Instructions)
		{
			OBBAHOMKLNP();
			if (JKGCDHFGLEF == -1)
			{
				DLPLGNHPJKE.DGCOGCFCDML();
			}
		}
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void MJNNEELLBIL(int JFDBEBMJNEE, CEJMNIIBLGD OIAPNLFMIFI)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessBlessInfoDialog);
	}

	private void FMBNCNKFAMG()
	{
		List<uint> list = Singleton<IKLGPGLPCHM>.Instance.ABEHPMLHEGP();
		GDJDFKPFPGI.KJKHOEOBEPE(list.Count > 0);
		PELEOCAHBEI.KJKHOEOBEPE(list.Count > 0);
		OHKAIAMIHAE.KJKHOEOBEPE(list.Count > 0);
		foreach (uint item in list)
		{
			KFEBKNPCMMG kFEBKNPCMMG = new KFEBKNPCMMG(GDJDFKPFPGI.JBJILGPFMHJ());
			kFEBKNPCMMG.PKBKGFGNFBL(item, BMFEFFGGCLI);
			MEDPAIMGLHC.Add(kFEBKNPCMMG);
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		if (IKLGPGLPCHM.LHKIHLPBPMC)
		{
			NMHOLALFMLG = IMOLPBLPBNB.BattleAnim;
			ADIKDFEAKNF = Singleton<IKLGPGLPCHM>.Instance.DJFIFHJPIDE(HBIHPMJBDCB.BJHIGAPDGBP);
			FFBDLCCICHC();
			BDFMHAAHNBM();
			MIGIDKIMPCE();
			ODDAPEMABAE.KJKHOEOBEPE(JLDANEKNAAH: false);
			OEFCOEKLHDI.KJKHOEOBEPE(JLDANEKNAAH: false);
			IKLGPGLPCHM.LHKIHLPBPMC = false;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(FAHAJLEKHAM.GMEnterMission, HPHJIFENFGC);
		foreach (BGIOIJJFIIK item in DAIDFCAOLMB)
		{
			item.MHEEICBDOEE();
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		foreach (KFEBKNPCMMG item2 in MEDPAIMGLHC)
		{
			item2.MHEEICBDOEE();
		}
		MEDPAIMGLHC.Clear();
	}

	private void BDFMHAAHNBM()
	{
		IOEGJBHDJDP.KJKHOEOBEPE(JLDANEKNAAH: false);
		HKBGGDMJFKF.KJKHOEOBEPE(JLDANEKNAAH: false);
		JLFPCPPABAN.KJKHOEOBEPE(JLDANEKNAAH: false);
		KFPHODBJGMN.KJKHOEOBEPE(JLDANEKNAAH: false);
		FOCFJHAFIMD.KJKHOEOBEPE(JLDANEKNAAH: false);
		GDJDFKPFPGI.KJKHOEOBEPE(JLDANEKNAAH: false);
		PELEOCAHBEI.KJKHOEOBEPE(JLDANEKNAAH: false);
		OHKAIAMIHAE.KJKHOEOBEPE(JLDANEKNAAH: false);
		IHPLCLABJPD.KJKHOEOBEPE(JLDANEKNAAH: false);
		AGLLMEMILMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void MAOHOFHNEPI()
	{
		List<uint> list = Singleton<IKLGPGLPCHM>.Instance.ABEHPMLHEGP();
		GDJDFKPFPGI.KJKHOEOBEPE(list.Count > 0);
		PELEOCAHBEI.KJKHOEOBEPE(list.Count > 0);
		OHKAIAMIHAE.KJKHOEOBEPE(list.Count > 0);
		foreach (uint item in list)
		{
			KFEBKNPCMMG kFEBKNPCMMG = new KFEBKNPCMMG(GDJDFKPFPGI.JBJILGPFMHJ());
			kFEBKNPCMMG.NJCKOJMJBFG(item, OKPKEGAAOOK);
			MEDPAIMGLHC.Add(kFEBKNPCMMG);
		}
	}

	private void MIGIDKIMPCE()
	{
		IOEGJBHDJDP.KJKHOEOBEPE(JLDANEKNAAH: true);
		MDPHBEDHNFI.text = HBIHPMJBDCB.LOFOELMBDBM.EFBNCCHMFCE;
		OMOMHONAKNK.HNDPPLHPJMJ.HPPEOIPPKFM hPPEOIPPKFM = Singleton<IKLGPGLPCHM>.Instance.JJFFBKHJBHF(HBIHPMJBDCB.IHCHOJFOAAJ);
		ODDAPEMABAE.KJKHOEOBEPE(JLDANEKNAAH: true);
		OEFCOEKLHDI.KJKHOEOBEPE(JLDANEKNAAH: true);
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(660015), hPPEOIPPKFM.GCICHIBJGAK);
		NLEOHFMBJJE.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(660016), hPPEOIPPKFM.PLOJGEPEHHL);
		if (HBIHPMJBDCB.CNIAKPFKFJF == 1)
		{
			IIFEABDNMHO.KJKHOEOBEPE(JLDANEKNAAH: true);
			HDHGLJNFBID.KJKHOEOBEPE(JLDANEKNAAH: false);
			ELEHDLHCPND.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (HBIHPMJBDCB.CNIAKPFKFJF == 2)
		{
			IIFEABDNMHO.KJKHOEOBEPE(JLDANEKNAAH: false);
			HDHGLJNFBID.KJKHOEOBEPE(JLDANEKNAAH: true);
			ELEHDLHCPND.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (HBIHPMJBDCB.CNIAKPFKFJF == 3)
		{
			IIFEABDNMHO.KJKHOEOBEPE(JLDANEKNAAH: false);
			HDHGLJNFBID.KJKHOEOBEPE(JLDANEKNAAH: false);
			ELEHDLHCPND.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void EKHCNGLIHIN()
	{
		List<uint> list = new List<uint>();
		if (!string.IsNullOrEmpty(CCIBFPNNJGO.IAODALOHIHI.OLNCLMIIDAK))
		{
			string[] array = HBIHPMJBDCB.OLNCLMIIDAK.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(',');
				if (array2.Length >= 2)
				{
					list.Add(uint.Parse(array2[0]));
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		JLFPCPPABAN.KJKHOEOBEPE(JLDANEKNAAH: true);
		string text = string.Empty;
		foreach (uint item in list)
		{
			AIDOIOPOLOD dataById = LKPKEOCIFAI.FJHDBJPCAKL.GetDataById(item);
			if (dataById != null)
			{
				text = text + dataById.BFMLOLHOLPC.EFBNCCHMFCE + "\n";
			}
		}
		if (text.EndsWith("\n"))
		{
			text = text.Substring(0, text.Length - 1);
		}
		LDIMAGLOLCN.text = text;
	}
}
