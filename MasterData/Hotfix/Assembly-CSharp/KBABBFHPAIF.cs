using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KBABBFHPAIF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private class AFAHIFLLBAD : global::ILIPKMFINDP<GKKMKIAHCJM>
	{
		private Text MDPHBEDHNFI;

		protected override void OHDNOGJGOEC(GKKMKIAHCJM GGFKMNJJDLE)
		{
			switch (GGFKMNJJDLE)
			{
			case GKKMKIAHCJM.Characters:
				MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(570123);
				break;
			case GKKMKIAHCJM.Votes:
				MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(570124);
				break;
			default:
				MDPHBEDHNFI.text = string.Empty;
				break;
			}
		}

		protected override void IBFLLHDMMKE()
		{
			base.IBFLLHDMMKE();
			Object.Destroy(OCJJGAOBAFC.gameObject);
		}

		public AFAHIFLLBAD(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			MDPHBEDHNFI = component.GMBACJEEACH<Text>("mText_Title");
		}
	}

	private enum GKKMKIAHCJM
	{
		Characters,
		Votes
	}

	private uint LNELHJPOFHG;

	private long ODAHENDGBND;

	private global::EPGIOMOOBAK<GKKMKIAHCJM, KBABBFHPAIF> FOIDBCKBKLC;

	private GKKMKIAHCJM EILMBDJGDED;

	private AJKNCHEJGEA FJDOPBCEMOH;

	private AJKNCHEJGEA NNJFNFLHPEH;

	private bool NKHFFHGNOHA;

	private bool COEKOEHHBNB;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HOCBFALEKIO;

	private Text LDIMAGLOLCN;

	private Text GNKBGIIPLIC;

	private Text DCLHIBHKHKB;

	private Text GAPBBEOBNKF;

	private Text PKFKHBDEMNG;

	private Text MJMIPKLNPOA;

	private Text NILJOMJJKHL;

	private Text CMBOOCPOCDK;

	private Text OALFBEMDMLE;

	private Text OMBLPEFKGDL;

	private Text PAHDKOBDHBP;

	private Text EKHBDBMKFPO;

	private Text MPHFOMLCILA;

	private Text ACGNCFKMIPG;

	private Text JADEBKGBJJI;

	private Text GMKMFJMJLDD;

	private Component OJOLLKNKCCF;

	private Button CLGCPGOHAND;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private ScrollListChild FEAMEJNNALG;

	private ScrollListChild OHCBNPGNGIL;

	private SuperGridScrollerController CMKMNMPAKDE;

	private SuperGridScrollerController BNBIKOOBJNC;

	private RectTransform PEJKICLDGMI;

	private RectTransform OGHNLJOBEIA;

	private RectTransform MGMBEFAGNKC;

	private UIReplaceSkin AOFHABOAIFM;

	[CompilerGenerated]
	private void JICNNFCMGPL(object BPHHALPPCME)
	{
		ELGLELLDFOG();
	}

	private void MALDCMAGMNB(GKKMKIAHCJM BNNEPNCJAHK, GKKMKIAHCJM FEEJEHECLHL)
	{
		EILMBDJGDED = FEEJEHECLHL;
	}

	private global::ILIPKMFINDP<GKKMKIAHCJM> LEDMDHLNKCJ(GKKMKIAHCJM PAPJDGEPNMB)
	{
		return new AFAHIFLLBAD(OHCBNPGNGIL.AGKMMNILDEP());
	}

	private void BLNADMDHGNK(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		uint num = Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(LNELHJPOFHG);
		MGMBEFAGNKC.KJKHOEOBEPE(num != 0);
		FOIDBCKBKLC.NAFEKOCCLMC<LDPLHKNPAOC>(GKKMKIAHCJM.Characters)?.OOBMAFNFHCM();
		FOIDBCKBKLC.NAFEKOCCLMC<IDPKEPAAHDK>(GKKMKIAHCJM.Votes)?.OOBMAFNFHCM();
	}

	private KBABBFHPAIF OAHHLCAIPAH(GKKMKIAHCJM PAPJDGEPNMB)
	{
		return this;
	}

	private void MMIIHANAGME()
	{
		FJDOPBCEMOH?.OFCHJEBIIKP();
		FJDOPBCEMOH = null;
	}

	private void OAGKKDKBHPC()
	{
		CPGFJPJHECE();
		NNJFNFLHPEH = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(ODAHENDGBND - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), (object BPHHALPPCME) =>
		{
			if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH() != this)
			{
				Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LLODOHKONNJ.NHKPCEKHMKG);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
			else
			{
				string title = HOMJKCMHFCE.OEFJKLGKDEC(64);
				string content = HOMJKCMHFCE.OEFJKLGKDEC(272001);
				MessageBox.ShowMidBtn(title, content, null, null, (object o2) =>
				{
					_ = 3;
					/*Error near IL_0001: Unknown opcode: 0xEC*/;
				});
			}
		});
	}

	public KBABBFHPAIF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (!(BLBAOLKJKLI.CEGOMBCLFEM is OPGFOPIMOPF oPGFOPIMOPF))
		{
			LoggerHelper.Error("传入参数类型错误");
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIWorldBossRankPanel);
		}
		else
		{
			LNELHJPOFHG = oPGFOPIMOPF.HADLJHNHFNC;
			ODAHENDGBND = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(LNELHJPOFHG)?.ONICPOLHFEP ?? 0;
		}
	}

	private void BDMOEGHEDFD()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(AFJBEEJGGLM.OnCampRankMsgReturned, HJLCJHKIPIM);
		Singleton<MessageSystemEx>.Instance.AddListener(AFJBEEJGGLM.OnPlatformRankMsgReturned, LLMMMGADMFI);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GNKBGIIPLIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Ranking");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		NILJOMJJKHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_2");
		CMBOOCPOCDK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score_1");
		OALFBEMDMLE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_3");
		OMBLPEFKGDL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score_2");
		PAHDKOBDHBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_4");
		EKHBDBMKFPO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Ranking_1");
		MPHFOMLCILA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_5");
		ACGNCFKMIPG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv_1");
		JADEBKGBJJI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Vote");
		GMKMFJMJLDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_1");
		OJOLLKNKCCF = EBPOFLJGDIC.GMBACJEEACH<Component>("mBtn_Player");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		FEAMEJNNALG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_2");
		OHCBNPGNGIL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopRightBtn");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		BNBIKOOBJNC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList_1");
		PEJKICLDGMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChr");
		OGHNLJOBEIA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpVote");
		MGMBEFAGNKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTopRightBtn");
		AOFHABOAIFM = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mUIReplaceSkin_WorldBossRankPanel");
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BLNADMDHGNK();
	}

	private void LLMMMGADMFI(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		BLNADMDHGNK();
		NKHFFHGNOHA = true;
		MMIIHANAGME();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (COEKOEHHBNB)
		{
			EHFMDPMJBKH();
			COEKOEHHBNB = false;
		}
	}

	private void ELGLELLDFOG()
	{
		if (NKHFFHGNOHA)
		{
			MMIIHANAGME();
			return;
		}
		Singleton<BNDNAEHHCIL>.Instance.JFBALIPCJAF(LNELHJPOFHG, () =>
		{
			LLMMMGADMFI();
		});
		MMIIHANAGME();
		FJDOPBCEMOH = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(10f, (object BPHHALPPCME) =>
		{
			ELGLELLDFOG();
		});
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIWorldBossRankPanel);
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA.gameObject).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(HKOJPDINBFE.gameObject).onClick = (GameObject go) =>
		{
			CPCHHGOFGPK.DFPNIAJFIDH(30070);
		};
	}

	private void EHFMDPMJBKH()
	{
		uint num = Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(LNELHJPOFHG);
		MGMBEFAGNKC.KJKHOEOBEPE(num != 0);
		FOIDBCKBKLC.NAFEKOCCLMC<IDPKEPAAHDK>(GKKMKIAHCJM.Votes)?.OOBMAFNFHCM();
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(AFJBEEJGGLM.OnCampRankMsgReturned, HJLCJHKIPIM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(AFJBEEJGGLM.OnPlatformRankMsgReturned, LLMMMGADMFI);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		LPGHBBNLIFA();
		BDMOEGHEDFD();
		ELGLELLDFOG();
		OAGKKDKBHPC();
		HFKAEGCLGKO.HODENJDBHLB(LNELHJPOFHG, AOFHABOAIFM);
	}

	private void CPGFJPJHECE()
	{
		NNJFNFLHPEH?.OFCHJEBIIKP();
		NNJFNFLHPEH = null;
	}

	private void HJLCJHKIPIM(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		COEKOEHHBNB = true;
	}

	protected override void FALCDMCOLAO()
	{
		MODICEEOPPK();
		CPGFJPJHECE();
		MMIIHANAGME();
		FOIDBCKBKLC.GCOIBHGFMOC();
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private void GJONEFMBFBN(object BPHHALPPCME)
	{
		if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH() != this)
		{
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LLODOHKONNJ.NHKPCEKHMKG);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			return;
		}
		string title = HOMJKCMHFCE.OEFJKLGKDEC(64);
		string content = HOMJKCMHFCE.OEFJKLGKDEC(272001);
		MessageBox.ShowMidBtn(title, content, null, null, (object o2) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
	}

	private void LPGHBBNLIFA()
	{
		BFMLDBBMELJ();
		PCPANOLKFGF();
		FOIDBCKBKLC.MLOGMAKDOEA(GKKMKIAHCJM.Votes);
		FOIDBCKBKLC.MLOGMAKDOEA(GKKMKIAHCJM.Characters);
		BLNADMDHGNK();
	}

	private void BFMLDBBMELJ()
	{
		FOIDBCKBKLC = new global::EPGIOMOOBAK<GKKMKIAHCJM, KBABBFHPAIF>();
		FOIDBCKBKLC.LPGHBBNLIFA(LEDMDHLNKCJ, PAJLEMDGHCA, OAHHLCAIPAH, MALDCMAGMNB);
	}

	[CompilerGenerated]
	private void NMPPMLOPPFE()
	{
		LLMMMGADMFI();
	}

	private global::ONKMKGKDLOA<KBABBFHPAIF> PAJLEMDGHCA(GKKMKIAHCJM PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			GKKMKIAHCJM.Characters => (global::ONKMKGKDLOA<KBABBFHPAIF>)new LDPLHKNPAOC(PEJKICLDGMI, LNELHJPOFHG, this), 
			GKKMKIAHCJM.Votes => new IDPKEPAAHDK(OGHNLJOBEIA, LNELHJPOFHG, this), 
			_ => null, 
		};
	}
}
