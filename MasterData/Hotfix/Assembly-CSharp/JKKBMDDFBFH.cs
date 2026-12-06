using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class JKKBMDDFBFH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class LOFCBCMDFHI
	{
		public Action<string> NJJGBKBEEOJ;

		public Action EABBEAIOHII;

		public string AEKPKNMDGKC;

		public int AJKFCPJPDHH;

		public string OHDCDGHMLOG = "";

		public bool AMJAGHKLPGE = true;

		public string NDABNHDHFDK = "";

		public Action AKNLIKMFIPN;

		public bool NMEPBCDLOLK;

		public bool NIGJEEDICLP;

		public Func<string, bool> DGJOCNCPMFC;

		public bool EPDPKGGLBNF = true;
	}

	private Action<string> OHGNMLCHPAA;

	private Action OEJGMACPIOE;

	private string AEKPKNMDGKC;

	private bool DHHOFHECHDO;

	private int AEAAHLBGLLA;

	private int AJKFCPJPDHH;

	private Action DHPPKIDCCAF;

	private bool AHPHHFNNNAP;

	private bool KAOCDIEDBKD;

	private Func<string, bool> HKFCNACJECJ;

	private string DDJMEAIHOIJ;

	private bool NEAJPABKPOG = true;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private Button GDAFPBPJKPG;

	private Button DCIBENLFOJL;

	private RectTransform MDJONALGKGC;

	private Text ALECGJNLLNK;

	private Text PBNALMNMEMM;

	private InputField DDJAAPBEGEN;

	private Text MDPHBEDHNFI;

	private Transform HPHLFCIILOH;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		LOFCBCMDFHI lOFCBCMDFHI = MMCIMBBDCPD.CEGOMBCLFEM as LOFCBCMDFHI;
		OHGNMLCHPAA = lOFCBCMDFHI.NJJGBKBEEOJ;
		OEJGMACPIOE = lOFCBCMDFHI.EABBEAIOHII;
		AEKPKNMDGKC = lOFCBCMDFHI.AEKPKNMDGKC;
		AJKFCPJPDHH = ((lOFCBCMDFHI.AJKFCPJPDHH > 0) ? lOFCBCMDFHI.AJKFCPJPDHH : ((int)LKPKEOCIFAI.HJEOEEHIBHG.NDONOKHLHFI));
		DHPPKIDCCAF = lOFCBCMDFHI.AKNLIKMFIPN;
		AHPHHFNNNAP = lOFCBCMDFHI.NMEPBCDLOLK;
		KAOCDIEDBKD = lOFCBCMDFHI.NIGJEEDICLP;
		HKFCNACJECJ = lOFCBCMDFHI.DGJOCNCPMFC;
		NEAJPABKPOG = lOFCBCMDFHI.EPDPKGGLBNF;
		if (NEAJPABKPOG)
		{
			MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = (GameObject BPHHALPPCME) =>
			{
				OONPCFFJLGJ();
			};
		}
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		MDJONALGKGC.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (lOFCBCMDFHI.NDABNHDHFDK.Length > 0)
		{
			DDJAAPBEGEN.placeholder.GetComponent<Text>().text = lOFCBCMDFHI.NDABNHDHFDK;
		}
		DDJAAPBEGEN.text = AEKPKNMDGKC;
		if (lOFCBCMDFHI.OHDCDGHMLOG.Length > 0)
		{
			MDPHBEDHNFI.text = lOFCBCMDFHI.OHDCDGHMLOG;
		}
		DDJAAPBEGEN.onValueChanged.AddListener(GEKCNFGGLHH);
		if (lOFCBCMDFHI.AMJAGHKLPGE)
		{
			DDJAAPBEGEN.onValidateInput = (string _text, int _index, char _addedChar) => HNPDKPBBNJF.JJAPGCKLAME(_text, _index, _addedChar);
		}
		GEKCNFGGLHH();
	}

	protected override void LKOLLIOIEBI()
	{
		if (!KAOCDIEDBKD || !string.IsNullOrEmpty(DDJAAPBEGEN.text) || string.IsNullOrEmpty(GUIUtility.systemCopyBuffer) || HKFCNACJECJ == null)
		{
			return;
		}
		string systemCopyBuffer = GUIUtility.systemCopyBuffer;
		if (!systemCopyBuffer.Equals(DDJMEAIHOIJ))
		{
			DDJMEAIHOIJ = systemCopyBuffer;
			if (HKFCNACJECJ(systemCopyBuffer))
			{
				DDJAAPBEGEN.text = systemCopyBuffer;
			}
		}
	}

	public void GEKCNFGGLHH()
	{
		string text = DDJAAPBEGEN.text;
		ALECGJNLLNK.text = text.Length.ToString();
		PBNALMNMEMM.text = "/" + AJKFCPJPDHH;
	}

	public JKKBMDDFBFH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	public void GFDNHPHEGMI()
	{
		string text = DDJAAPBEGEN.text;
		if (KBEBLHEANKM.BGFCEOICANL(text, AJKFCPJPDHH))
		{
			DDJAAPBEGEN.text = KBEBLHEANKM.IEBJMHPDBMB(text, AJKFCPJPDHH);
			if (DHPPKIDCCAF == null)
			{
				PDOCNHDPILG.LMNJKPJOPIG(60079);
			}
			else
			{
				DHPPKIDCCAF?.Invoke();
			}
			return;
		}
		if (OHGNMLCHPAA != null)
		{
			OHGNMLCHPAA(text);
		}
		if (AHPHHFNNNAP)
		{
			OBBAHOMKLNP();
		}
	}

	[CompilerGenerated]
	private void EGHCJALGJKF(GameObject BPHHALPPCME)
	{
		OONPCFFJLGJ();
	}

	public void OONPCFFJLGJ()
	{
		OEJGMACPIOE?.Invoke();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void CABFAEFNFJI()
	{
		HLBCLDBCECP = MHCKECCEIAH.LAHMENLJLNI(MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpAction/BtnCancel"));
		EKLHLCICAGO = MHCKECCEIAH.LAHMENLJLNI(MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpAction/BtnConfirm"));
		GDAFPBPJKPG = MHCKECCEIAH.LAHMENLJLNI(MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpTop/Btn_Close"));
		DCIBENLFOJL = MLLNNPOCEDM.transform.Find("Root/GrpBg/Btn_CloseBg").GetComponent<Button>();
		MDJONALGKGC = MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpTextLimit").GetComponent<RectTransform>();
		ALECGJNLLNK = MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpTextLimit/GrpTextLimit/Text_Num").GetComponent<Text>();
		PBNALMNMEMM = MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpTextLimit/GrpTextLimit/Text_NumAll").GetComponent<Text>();
		MDPHBEDHNFI = MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpTop/GrpText/Title_Text").GetComponent<Text>();
		DDJAAPBEGEN = MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpInputField/Btn_InputField").GetComponent<InputField>();
		HPHLFCIILOH = MLLNNPOCEDM.transform.Find("Root/GrpDialog/GrpTextLimit");
	}

	[CompilerGenerated]
	private void NLBOAKODONP(GameObject BPHHALPPCME)
	{
		OONPCFFJLGJ();
	}

	[CompilerGenerated]
	private void CDDADBCGOIF(GameObject BPHHALPPCME)
	{
		OONPCFFJLGJ();
	}

	public void GEKCNFGGLHH(string AMODNFBENND)
	{
		if (AMODNFBENND.Length <= 0)
		{
			ALECGJNLLNK.text = "0";
			HPHLFCIILOH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			return;
		}
		HPHLFCIILOH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (KBEBLHEANKM.BGFCEOICANL(AMODNFBENND, AJKFCPJPDHH))
		{
			if (DHPPKIDCCAF == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390278), AJKFCPJPDHH));
			}
			else
			{
				DHPPKIDCCAF?.Invoke();
			}
		}
		string text = KBEBLHEANKM.IEBJMHPDBMB(AMODNFBENND, AJKFCPJPDHH);
		if (text != string.Empty)
		{
			DDJAAPBEGEN.text = text;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private void MLDOABIINLI(GameObject BPHHALPPCME)
	{
		GFDNHPHEGMI();
	}
}
