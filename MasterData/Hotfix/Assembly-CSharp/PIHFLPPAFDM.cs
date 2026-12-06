using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class PIHFLPPAFDM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GAPNAOCHGIF
	{
		public Action<string> NJJGBKBEEOJ;

		public string AEKPKNMDGKC;

		public GAPNAOCHGIF()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private Action<string> OHGNMLCHPAA;

	private string AEKPKNMDGKC;

	private bool DHHOFHECHDO;

	private int AEAAHLBGLLA;

	private bool DELNGCAICMK;

	public Button HLBCLDBCECP;

	public Button EKLHLCICAGO;

	public Button GDAFPBPJKPG;

	public Button DCIBENLFOJL;

	public RectTransform MDJONALGKGC;

	public Text ALECGJNLLNK;

	public Text PBNALMNMEMM;

	public InputField DDJAAPBEGEN;

	public Image LLLEKKKBBIO;

	public Text EHJJHDDOCPM;

	public RectTransform EMCGJHKDOPG;

	public RectTransform HIOPHBGNIJC;

	public PIHFLPPAFDM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		OHGNMLCHPAA = null;
		AEKPKNMDGKC = "";
		DHHOFHECHDO = false;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	public void GFDNHPHEGMI()
	{
		string text = DDJAAPBEGEN.text;
		if (text == "")
		{
			MHCKECCEIAH.LMNJKPJOPIG(60048);
			return;
		}
		int lPICDBNGGNO = 14;
		if (KBEBLHEANKM.BGFCEOICANL(text, lPICDBNGGNO))
		{
			DDJAAPBEGEN.text = KBEBLHEANKM.IEBJMHPDBMB(text, lPICDBNGGNO);
			MHCKECCEIAH.LMNJKPJOPIG(60078);
		}
		else if (text == AEKPKNMDGKC)
		{
			MHCKECCEIAH.LMNJKPJOPIG(7007);
		}
		else if (!KBEBLHEANKM.PJIEKKCBIHF(text))
		{
			MHCKECCEIAH.LMNJKPJOPIG(60049);
		}
		else if (!DHHOFHECHDO)
		{
			PDOCNHDPILG.DLPJCGHFIBL(KOMCKEPGAAF.JGABPEFOCHO(AEAAHLBGLLA));
		}
		else
		{
			OHGNMLCHPAA?.Invoke(text);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GAPNAOCHGIF gAPNAOCHGIF = MMCIMBBDCPD.CEGOMBCLFEM as GAPNAOCHGIF;
		OHGNMLCHPAA = gAPNAOCHGIF.NJJGBKBEEOJ;
		AEKPKNMDGKC = gAPNAOCHGIF.AEKPKNMDGKC;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
		{
			OONPCFFJLGJ();
		};
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = (GameObject BPHHALPPCME) =>
		{
			OONPCFFJLGJ();
		};
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = (GameObject BPHHALPPCME) =>
		{
			OONPCFFJLGJ();
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject BPHHALPPCME) =>
		{
			GFDNHPHEGMI();
		};
		DDJAAPBEGEN.text = AEKPKNMDGKC;
		DDJAAPBEGEN.onValidateInput = (string _text, int _index, char _addedChar) => HNPDKPBBNJF.JJAPGCKLAME(_text, _index, _addedChar);
		DDJAAPBEGEN.onValueChanged.AddListener((string IMBDBDFDNLH) =>
		{
			GEKCNFGGLHH();
		});
		DELNGCAICMK = Singleton<AccountNetCmdHandler>.Instance.GBKJBBCKIDI(6);
		GEKCNFGGLHH();
		OAEOJAPHKIM();
	}

	[CompilerGenerated]
	private void OBPKFAGAFPM(GameObject BPHHALPPCME)
	{
		OONPCFFJLGJ();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		OAEOJAPHKIM();
	}

	[CompilerGenerated]
	private void LIOCFCAJGFG(GameObject BPHHALPPCME)
	{
		OONPCFFJLGJ();
	}

	[CompilerGenerated]
	private void IDLNPODIIIB(string IMBDBDFDNLH)
	{
		GEKCNFGGLHH();
	}

	public void OONPCFFJLGJ()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		OAEOJAPHKIM();
	}

	public void OAEOJAPHKIM()
	{
		EMCGJHKDOPG.KJKHOEOBEPE(DELNGCAICMK);
		HIOPHBGNIJC.KJKHOEOBEPE(DELNGCAICMK);
		uint num = 0u;
		uint num2 = 0u;
		foreach (KeyValuePair<uint, uint> item in LKPKEOCIFAI.HJEOEEHIBHG.COAHJKPFDJH)
		{
			num = item.Key;
			num2 = item.Value;
		}
		LLLEKKKBBIO.sprite = APCFNMEIDEM.JDOODAFMHIC(num);
		EHJJHDDOCPM.text = num2.ToString();
		AEAAHLBGLLA = (int)num;
		DHHOFHECHDO = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(num, MDNIILLFDAD: false, 0L) >= num2;
		if (!DELNGCAICMK)
		{
			DHHOFHECHDO = true;
			EHJJHDDOCPM.text = HOMJKCMHFCE.OEFJKLGKDEC(490002);
		}
		EHJJHDDOCPM.color = (DHHOFHECHDO ? OGHFECDKBND.KOEGBLJCBEI : Color.red);
	}

	[CompilerGenerated]
	private void MNLDBPNKOLI(GameObject BPHHALPPCME)
	{
		OONPCFFJLGJ();
	}

	private void CABFAEFNFJI()
	{
		HLBCLDBCECP = MHCKECCEIAH.LAHMENLJLNI(MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpAction/BtnCancel")?.GetComponent<RectTransform>());
		EKLHLCICAGO = MHCKECCEIAH.LAHMENLJLNI(MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpAction/BtnConfirm")?.GetComponent<RectTransform>());
		GDAFPBPJKPG = MHCKECCEIAH.LAHMENLJLNI(MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpTop/GrpClose")?.GetComponent<RectTransform>());
		DCIBENLFOJL = MLLNNPOCEDM.transform.Find("Root/GrpBg/Btn_Close")?.GetComponent<Button>();
		MDJONALGKGC = MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpTextLimit")?.GetComponent<RectTransform>();
		ALECGJNLLNK = MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpTextLimit/GrpTextLimit/Text_Num")?.GetComponent<Text>();
		PBNALMNMEMM = MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpTextLimit/GrpTextLimit/Text_NumAll")?.GetComponent<Text>();
		DDJAAPBEGEN = MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpInputField/Btn_InputField")?.GetComponent<InputField>();
		LLLEKKKBBIO = MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpConsume/GrpGoldIcon/Img_Bg")?.GetComponent<Image>();
		EHJJHDDOCPM = MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpConsume/Text_CostNum")?.GetComponent<Text>();
		EMCGJHKDOPG = MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpConsume/GrpGoldIcon")?.GetComponent<RectTransform>();
		HIOPHBGNIJC = MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpConsume/TextConsume")?.GetComponent<RectTransform>();
	}

	public void GEKCNFGGLHH()
	{
		string text = DDJAAPBEGEN.text;
		ALECGJNLLNK.text = text.Length.ToString();
		PBNALMNMEMM.text = "/" + 7;
	}

	[CompilerGenerated]
	private void CDBPOIGJJHE(GameObject BPHHALPPCME)
	{
		GFDNHPHEGMI();
	}
}
