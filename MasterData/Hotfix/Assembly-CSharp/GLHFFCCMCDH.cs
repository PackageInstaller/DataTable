using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GLHFFCCMCDH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KCCCEGMKKFN
	{
		public uint NPGEMAJPHKP;

		public KCCCEGMKKFN(uint LMBPHODPKNH)
		{
			NPGEMAJPHKP = LMBPHODPKNH;
		}
	}

	public uint NPGEMAJPHKP;

	private Button NPOMFLOCIHH;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Button AHPKDCHMMLK;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform FIHEGKAMIAE;

	private RectTransform HDNOCBKKKCH;

	private RectTransform HCCCMKBBEIF;

	private RectTransform NHPLICBEJPA;

	private GFButton EHEHFLOKMCG;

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

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		EMDMAMOGIJL();
		MAIFJPCNBGP();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		HEIOIBOCHLK();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		HEIOIBOCHLK();
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public GLHFFCCMCDH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		KCCCEGMKKFN kCCCEGMKKFN = BLBAOLKJKLI.CEGOMBCLFEM as KCCCEGMKKFN;
		NPGEMAJPHKP = kCCCEGMKKFN.NPGEMAJPHKP;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void IPNFKGMIGKJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = OONPCFFJLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = IOEPIPMEMOF;
		NPOMFLOCIHH = NHPLICBEJPA.GetComponent<UIContainer>().BAELAHFIHKD();
		MHCKECCEIAH.DCCGIKDBLPO(NPOMFLOCIHH).onClick = FKKHFNPNKLA;
		MHCKECCEIAH.DCCGIKDBLPO(EHEHFLOKMCG).onClick = CBFDECDAMON;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = MCLMDBMMILG;
		NPPEDAMPGMG dataById = LKPKEOCIFAI.LLJNGPNJFCB.GetDataById(Singleton<NBKALKLCGJC>.Instance.KJCIKGFCDEP, ignoreEmpty: true);
		if (dataById != null)
		{
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH);
		}
		else
		{
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(Singleton<DKLFMKBIOFE>.Instance.IHKDMJPMDDO().MOLMKCBPIAH);
		}
		ALECGJNLLNK.text = Singleton<NBKALKLCGJC>.Instance.EDFGEJADKBM.ToString();
		MAIFJPCNBGP();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void MAIFJPCNBGP()
	{
		FOKECMLFFPN dataById = LKPKEOCIFAI.EBCBHEGHOFC.GetDataById(NPGEMAJPHKP);
		bool jLDANEKNAAH = false;
		if (dataById.NJOEKMNNHKL == 2)
		{
			Singleton<NBKALKLCGJC>.Instance.NPEJJBGHLMD(NPGEMAJPHKP);
			jLDANEKNAAH = Singleton<NBKALKLCGJC>.Instance.KCNIJFGPIBM();
		}
		Transform transform = MMJCJHGDHGJ.ELKJBCBJPNG(NPOMFLOCIHH.transform, "Trans_RedPoint");
		if (transform != null)
		{
			transform.KJKHOEOBEPE(jLDANEKNAAH);
		}
	}

	private void IOEPIPMEMOF(GameObject PJIBLJBPEAO)
	{
		Singleton<NBKALKLCGJC>.Instance.CINDMMCNCKP((int o) =>
		{
			if (o == -1000001)
			{
				Singleton<FBMILMFLJFI>.Instance.COPJEHPHKFD();
			}
		});
		Singleton<BNBBMLJDNKF>.Instance.DHMFNHAFLIH(Singleton<BNBBMLJDNKF>.Instance.DILCMLDDIIE, KLDJMLMACHB.IsoMiniGame);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IPNFKGMIGKJ();
	}

	private void FKKHFNPNKLA(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMiniGameRewardDialog, NPGEMAJPHKP);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void EMDMAMOGIJL()
	{
		Singleton<NBKALKLCGJC>.Instance.GEBDBPNBOKH();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private unsafe void CBFDECDAMON(GameObject PJIBLJBPEAO)
	{
		if (AKBBEMAHOBB.JFOFLEACLHM())
		{
			AKBBEMAHOBB.LBKGEJBOKOA();
			Singleton<BFCFEOIOHLE>.Instance.JFMDIINDDKD(2u, FLGNOCOJBGK.JDMJHNDKKEA.AGLOHJMFIBK.RankGun, null, (int code3) =>
			{
				//IL_0001: Invalid comparison between Unknown and I4
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				if ((int)/*Error near IL_0006: Stack underflow*/ <= (int)(*(byte*)(nint)/*Error near IL_0001: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0008: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = /*Error near IL_0009: Stack underflow*/- /*Error near IL_0009: Stack underflow*/;
					/*Error near IL_0009: Unknown opcode: 0xE2*/;
				}
			});
		}
		else
		{
			DFPNANHHJIJ lCHDHKPOFMB = new DFPNANHHJIJ
			{
				NCOMDIFMKLO = KMAGFDJFJOP.LobbyDoodlejump,
				BEBCKBIEIDE = Singleton<NBKALKLCGJC>.Instance.FOANHFLDAIN
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMiniGameRankDialog, lCHDHKPOFMB);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FIHEGKAMIAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpLine");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		NHPLICBEJPA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnReward");
		EHEHFLOKMCG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Rank");
	}

	private void MCLMDBMMILG(GameObject PJIBLJBPEAO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(41605u, null);
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}
}
