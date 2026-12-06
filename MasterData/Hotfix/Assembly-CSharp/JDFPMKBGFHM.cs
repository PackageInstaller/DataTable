using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JDFPMKBGFHM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private IIHFPFHDLIN IEHJGDFOIFB;

	private string PIJCILMIGLI = "";

	private LuaBindingNew EBPOFLJGDIC;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private GFInputField GPGCPCMAAML;

	private Text ALECGJNLLNK;

	private Text MNEPKPFCIKA;

	private Button MDOKDHOMPNJ;

	private Button GDAFPBPJKPG;

	private Text BIGBFHADIKG;

	private Text MDPHBEDHNFI;

	private Text PNDCIAEAIHM;

	private RectTransform NGAHDLCHJLE;

	private RectTransform HPHLFCIILOH;

	private void NHLOMINDDPJ(GameObject PJIBLJBPEAO)
	{
		if (PIJCILMIGLI.Length <= 0 && !IEHJGDFOIFB.JAFNBAJNEPD)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(390033));
			return;
		}
		if (!KBEBLHEANKM.PJIEKKCBIHF(PIJCILMIGLI))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(60049));
			return;
		}
		IEHJGDFOIFB.HPNJLGMHKAB?.Invoke(PIJCILMIGLI);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommanderNameModifyDialogV2);
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommanderNameModifyDialogV2);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CJCLFCMOKIO(string AMODNFBENND)
	{
		HPHLFCIILOH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (AMODNFBENND.Length <= 0)
		{
			PIJCILMIGLI = AMODNFBENND;
			ALECGJNLLNK.text = string.Concat(AMODNFBENND.Length);
			return;
		}
		if (KBEBLHEANKM.BGFCEOICANL(AMODNFBENND, IEHJGDFOIFB.ELFGOJGEBLJ))
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390278), IEHJGDFOIFB.ELFGOJGEBLJ));
		}
		string text = KBEBLHEANKM.IEBJMHPDBMB(AMODNFBENND, IEHJGDFOIFB.ELFGOJGEBLJ);
		if (text != string.Empty)
		{
			PIJCILMIGLI = text;
			ALECGJNLLNK.text = string.Concat(text.Length);
			GPGCPCMAAML.text = PIJCILMIGLI;
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = NHLOMINDDPJ;
		GPGCPCMAAML.onValueChanged.AddListener(CJCLFCMOKIO);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BIGBFHADIKG.text = HOMJKCMHFCE.OEFJKLGKDEC(390033);
		PIJCILMIGLI = ((IEHJGDFOIFB.FPPBIBCLBAP == null) ? "" : IEHJGDFOIFB.FPPBIBCLBAP);
		ALECGJNLLNK.text = string.Concat(PIJCILMIGLI.Length);
		GPGCPCMAAML.text = PIJCILMIGLI;
		MNEPKPFCIKA.text = "/" + IEHJGDFOIFB.ELFGOJGEBLJ;
		if (IEHJGDFOIFB.KAJFPHKNEKM.Length > 0)
		{
			MDPHBEDHNFI.text = IEHJGDFOIFB.KAJFPHKNEKM;
		}
		PNDCIAEAIHM.text = IEHJGDFOIFB.DINBAAFGIDJ;
		HLBCLDBCECP.transform.parent.gameObject.JMHGAPHAOEO(!IEHJGDFOIFB.LOHCILLPBHG);
		EKLHLCICAGO.transform.parent.gameObject.JMHGAPHAOEO(!IEHJGDFOIFB.LOHCILLPBHG);
		NGAHDLCHJLE.gameObject.JMHGAPHAOEO(IEHJGDFOIFB.LOHCILLPBHG);
		HPHLFCIILOH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		GPGCPCMAAML.interactable = !IEHJGDFOIFB.LOHCILLPBHG;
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	public JDFPMKBGFHM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as IIHFPFHDLIN;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		GPGCPCMAAML = EBPOFLJGDIC.GMBACJEEACH<GFInputField>("mInputField");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MNEPKPFCIKA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumAll");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		BIGBFHADIKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Placeholder");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		HPHLFCIILOH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpTextLimit");
	}
}
