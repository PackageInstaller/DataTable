using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GEEEDMMOOMP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Button AHPKDCHMMLK;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform FIHEGKAMIAE;

	private void EMDMAMOGIJL()
	{
		Singleton<JBNKCOEAHKC>.Instance.GEBDBPNBOKH();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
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

	private void IPNFKGMIGKJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = OONPCFFJLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = IOEPIPMEMOF;
		DGLHHGFKGIJ dataById = LKPKEOCIFAI.IMKOKGEOHDF.GetDataById(Singleton<JBNKCOEAHKC>.Instance.KJCIKGFCDEP, ignoreEmpty: true);
		if (dataById != null)
		{
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH);
		}
		else
		{
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(Singleton<DKLFMKBIOFE>.Instance.IHKDMJPMDDO().MOLMKCBPIAH);
		}
		ALECGJNLLNK.text = Singleton<JBNKCOEAHKC>.Instance.EDFGEJADKBM.ToString();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		EMDMAMOGIJL();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IPNFKGMIGKJ();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		HEIOIBOCHLK();
	}

	public GEEEDMMOOMP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void IOEPIPMEMOF(GameObject PJIBLJBPEAO)
	{
		if (Singleton<JBNKCOEAHKC>.Instance.GEBDBPNBOKH())
		{
			return;
		}
		Singleton<JBNKCOEAHKC>.Instance.PLAAIIEBHJH((int o) =>
		{
			if (o == -1000001)
			{
				Singleton<FBMILMFLJFI>.Instance.BBJCHPLADFN();
			}
		});
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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
	}
}
