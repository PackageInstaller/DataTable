using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AJNNPIACJOM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int DNOLKMIOALI;

	private RolePublicCmdData APOGHFCBNIE;

	private OLDEEANKNNL KAPPPNFJGGM;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Text BIDCPPBNHIF;

	private Text GAPBBEOBNKF;

	private Text LGOGPEMOLDN;

	private Button EKLHLCICAGO;

	private GFInputField FLONFCAKHEP;

	private ScrollListChild LOBMHNBMPHA;

	public void DBBPPHOCLEC()
	{
		BIDCPPBNHIF.text = APOGHFCBNIE.MOLMKCBPIAH;
		GAPBBEOBNKF.text = APOGHFCBNIE.CBLHHMLLKCE.ToString();
		LGOGPEMOLDN.text = APOGHFCBNIE.FMMHLGLPKKM.ToString();
		KAPPPNFJGGM.ILIHPGHBMPM(APOGHFCBNIE.GDCAAELMKBE, APOGHFCBNIE.FNECFFMCLPM == CKAPHICAFCE.Female);
		KAPPPNFJGGM.LPIAEEAFBBO(APOGHFCBNIE.KAPPEHLAOFG);
		FLONFCAKHEP.text = "";
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		if (string.IsNullOrEmpty(FLONFCAKHEP.text))
		{
			MHCKECCEIAH.LMNJKPJOPIG(260004);
		}
		else if (!string.IsNullOrEmpty(FLONFCAKHEP.text))
		{
			Debug.Log(FLONFCAKHEP.text);
			Singleton<AccountNetCmdHandler>.Instance.HDKCIAGMBDP(FLONFCAKHEP.text);
		}
	}

	public void GEKCNFGGLHH()
	{
		string text = FLONFCAKHEP.text;
		text = text.Replace("\r", "");
		text = text.Replace("\n", "");
		FLONFCAKHEP.text = text;
	}

	private void FGJBANIBOHB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(FLONFCAKHEP).onClick = AOPCNPELLHP;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = DHKANLEIBBF;
	}

	private void AOPCNPELLHP(GameObject PJIBLJBPEAO)
	{
		GEKCNFGGLHH();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		KAPPPNFJGGM?.MHEEICBDOEE();
		KAPPPNFJGGM = null;
		APOGHFCBNIE = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(1210u, EDOGHMGIDNE);
	}

	public AJNNPIACJOM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		BIDCPPBNHIF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SetTime");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		LGOGPEMOLDN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Uid");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		FLONFCAKHEP = EBPOFLJGDIC.GMBACJEEACH<GFInputField>("mInput_Field");
		LOBMHNBMPHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_PlayerAvatar");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		APOGHFCBNIE = MMCIMBBDCPD.CEGOMBCLFEM as RolePublicCmdData;
		CABFAEFNFJI();
		KAPPPNFJGGM = new OLDEEANKNNL(LOBMHNBMPHA.JBJILGPFMHJ());
		KAPPPNFJGGM.AEODKCAPBCM(NMBFAHLNFFF: false);
		FGJBANIBOHB();
		DBBPPHOCLEC();
		Singleton<MessageSystemEx>.Instance.AddListener(1210u, EDOGHMGIDNE);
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

	public void EDOGHMGIDNE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA == null || DKMPBDOFJNA.PGLIFEADPLM == null)
		{
			return;
		}
		int num = (int)DKMPBDOFJNA.PGLIFEADPLM;
		if (num == DNOLKMIOALI)
		{
			MHCKECCEIAH.MEHAAEBGLAJ(260001);
			FLONFCAKHEP.text = "";
			return;
		}
		FDHMHEKLHKL dataById = LKPKEOCIFAI.IOLNLHIDCDK.GetDataById((num < 0) ? (-num) : num);
		if (dataById != null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(dataById.NHIJNFCHPLL.EFBNCCHMFCE);
		}
	}
}
