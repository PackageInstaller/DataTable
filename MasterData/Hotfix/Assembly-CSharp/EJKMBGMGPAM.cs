using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EJKMBGMGPAM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint LNELHJPOFHG;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BFMFOGPGICM;

	private Text PDBODOOLDOD;

	private Text PCANHGEDPMF;

	private Text KCHEJCEBMDM;

	private Text HPAAKOLALNF;

	private Text IIAFDHHBJAD;

	private Text KDCALCGJEHF;

	private Text IFAJHKBKGHB;

	private GFButton DBNEEIMKIFB;

	private GFButton JAFOFDBPNNN;

	private GFButton JKFKHKNFIEC;

	private GFButton FAMEFHPHDDO;

	private GFButton EHNABOGNEJG;

	private GFButton JJOLOAPGIEO;

	private Button MDOKDHOMPNJ;

	private Button EKLHLCICAGO;

	private RectTransform FAOBKJNLEEA;

	private RectTransform IEEDIANEOND;

	private GFInputField HBDMACGPJME;

	private GFInputField LDJPHMFOPGL;

	private GFInputField LKFOILAOICA;

	private GFInputField NABHLEIGOCP;

	public EJKMBGMGPAM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	private void ACMGMJDGJHH()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void OMPIFFLLIOJ(GameObject PJIBLJBPEAO)
	{
		CLMDJLLCKML();
	}

	private void JCJGCAIOBCM()
	{
		IEEDIANEOND.gameObject.SetActive(!IEEDIANEOND.gameObject.activeInHierarchy);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void KMCMMEICOFA()
	{
		LDJPHMFOPGL.text = "";
	}

	private void BHKMOJMIEKN()
	{
		LKFOILAOICA.text = "";
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			KNMJBGBOJFO kNMJBGBOJFO = (KNMJBGBOJFO)MMCIMBBDCPD.CEGOMBCLFEM;
			if (kNMJBGBOJFO != null)
			{
				LNELHJPOFHG = kNMJBGBOJFO.HADLJHNHFNC;
			}
			else
			{
				Debug.LogError("param == null in UIAnniversary1stSignInAddressDialog.OnInit()!");
			}
		}
		else
		{
			Debug.LogError("UIParam.UserData == null in UIAnniversary1stSignInAddressDialog.OnInit()!");
		}
		BFMFOGPGICM.text = HOMJKCMHFCE.OEFJKLGKDEC(395025);
		PCANHGEDPMF.text = HOMJKCMHFCE.OEFJKLGKDEC(395026);
		HPAAKOLALNF.text = HOMJKCMHFCE.OEFJKLGKDEC(395027);
		KDCALCGJEHF.text = HOMJKCMHFCE.OEFJKLGKDEC(395028);
		ButtonEventTriggerListener.GMBACJEEACH(DBNEEIMKIFB.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			CLMDJLLCKML();
		};
		ButtonEventTriggerListener.GMBACJEEACH(JAFOFDBPNNN.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KMCMMEICOFA();
		};
		ButtonEventTriggerListener.GMBACJEEACH(JKFKHKNFIEC.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			BHKMOJMIEKN();
		};
		ButtonEventTriggerListener.GMBACJEEACH(FAMEFHPHDDO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MAKJHFCEKFD();
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ACMGMJDGJHH();
		};
		ButtonEventTriggerListener.GMBACJEEACH(EKLHLCICAGO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EIAODNICODJ();
		};
		ButtonEventTriggerListener.GMBACJEEACH(EHNABOGNEJG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			NFDBEHKFCEG();
		};
		ButtonEventTriggerListener.GMBACJEEACH(JJOLOAPGIEO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JCJGCAIOBCM();
		};
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		DBNEEIMKIFB.gameObject.SetActive(PDBODOOLDOD.text != "");
		JAFOFDBPNNN.gameObject.SetActive(KCHEJCEBMDM.text != "");
		JKFKHKNFIEC.gameObject.SetActive(IIAFDHHBJAD.text != "");
		FAMEFHPHDDO.gameObject.SetActive(IFAJHKBKGHB.text != "");
	}

	[CompilerGenerated]
	private void NLCGEGHGJKF(GameObject PJIBLJBPEAO)
	{
		JCJGCAIOBCM();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void IBONEAKJIPI(GameObject PJIBLJBPEAO)
	{
		BHKMOJMIEKN();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BFMFOGPGICM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlaceholderName");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		PCANHGEDPMF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlaceholderTel");
		KCHEJCEBMDM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTel");
		HPAAKOLALNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlaceholderAddress");
		IIAFDHHBJAD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextAddress");
		KDCALCGJEHF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlaceholderContent");
		IFAJHKBKGHB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextContent");
		DBNEEIMKIFB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DeleteName");
		JAFOFDBPNNN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DeleteTel");
		JKFKHKNFIEC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DeleteAddress");
		FAMEFHPHDDO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DeleteContent");
		EHNABOGNEJG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Check1");
		JJOLOAPGIEO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Check2");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		FAOBKJNLEEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgCheck1");
		IEEDIANEOND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgCheck2");
		HBDMACGPJME = EBPOFLJGDIC.GMBACJEEACH<GFInputField>("mInputField_Name");
		LDJPHMFOPGL = EBPOFLJGDIC.GMBACJEEACH<GFInputField>("mInputField_Tel");
		LKFOILAOICA = EBPOFLJGDIC.GMBACJEEACH<GFInputField>("mInputField_Address");
		NABHLEIGOCP = EBPOFLJGDIC.GMBACJEEACH<GFInputField>("mInputField_Content");
	}

	[CompilerGenerated]
	private void IBINILJJFAA(GameObject PJIBLJBPEAO)
	{
		EIAODNICODJ();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private void GDCAPBDIOMM(GameObject PJIBLJBPEAO)
	{
		KMCMMEICOFA();
	}

	[CompilerGenerated]
	private void FLMLECDODNE(GameObject PJIBLJBPEAO)
	{
		NFDBEHKFCEG();
	}

	private void MAKJHFCEKFD()
	{
		NABHLEIGOCP.text = "";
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

	[CompilerGenerated]
	private void AHADKIFBMAI(GameObject PJIBLJBPEAO)
	{
		MAKJHFCEKFD();
	}

	private void CLMDJLLCKML()
	{
		HBDMACGPJME.text = "";
	}

	private void EIAODNICODJ()
	{
		if (JPGGJIDOMLD())
		{
			LBBPNMMOCBE lCHDHKPOFMB = new LBBPNMMOCBE(LNELHJPOFHG, PDBODOOLDOD.text, KCHEJCEBMDM.text, IIAFDHHBJAD.text, IFAJHKBKGHB.text);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAnniversary1stSignInAddressConfirmDialog, lCHDHKPOFMB);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private bool JPGGJIDOMLD()
	{
		if (!FAOBKJNLEEA.gameObject.activeInHierarchy || !IEEDIANEOND.gameObject.activeInHierarchy)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(395022));
			return false;
		}
		if (PDBODOOLDOD.text == "" || IFAJHKBKGHB.text == "")
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(395023));
			return false;
		}
		return true;
	}

	private void NFDBEHKFCEG()
	{
		FAOBKJNLEEA.gameObject.SetActive(!FAOBKJNLEEA.gameObject.activeInHierarchy);
	}

	[CompilerGenerated]
	private void CBBDPDFLNAD(GameObject PJIBLJBPEAO)
	{
		ACMGMJDGJHH();
	}
}
