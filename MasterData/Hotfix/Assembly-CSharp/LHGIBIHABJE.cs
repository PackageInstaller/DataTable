using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LHGIBIHABJE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Action BPNKIHNBAED;

	private BGHLHDGGANB JPCDKDEOKMG;

	private bool DNDCMGGIKJM;

	private bool NPBPCCCKAEP;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text DCLHIBHKHKB;

	private TextMeshProUGUI HKBFFCPCLEB;

	private RectTransform HFGHFMJGDEH;

	private Text ALECGJNLLNK;

	private RectTransform EGPKPHOIFCI;

	private RectTransform LBJAMBJGDIO;

	private UguiTextFadeTMP CCFENEOJELN;

	private UIEffectNoiseSpectrum DDPMOHOGFID;

	private Button EBKJPOHGDOK;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<TextMeshProUGUI>("mText_Detail");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EGPKPHOIFCI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Audio");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
		CCFENEOJELN = EBPOFLJGDIC.GMBACJEEACH<UguiTextFadeTMP>("mTweenText_Details");
		DDPMOHOGFID = EBPOFLJGDIC.GMBACJEEACH<UIEffectNoiseSpectrum>("mUIEffectNoiseSpectrum_Effect");
		EBKJPOHGDOK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BGClose");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void GLKAPKAFOEO(object MDLJCPCEJCM)
	{
		NPBPCCCKAEP = true;
		CGBMGEDJEOK.HOJGFFBKCPA((int)JPCDKDEOKMG.EJEAFLAIJLG);
		DDPMOHOGFID.OBLKBNACOOA(1f);
		CCFENEOJELN.GOPNKEHHEGD(JPCDKDEOKMG.EFAOABPGIJN.EFBNCCHMFCE, () =>
		{
			DNDCMGGIKJM = true;
		});
	}

	public void PMFPKGHKKNI()
	{
		if (!DNDCMGGIKJM)
		{
			CCFENEOJELN.HBBBCLOIDPP();
			DNDCMGGIKJM = true;
		}
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterChrRecordDialog);
		if (BPNKIHNBAED != null)
		{
			BPNKIHNBAED();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		DNDCMGGIKJM = JPCDKDEOKMG.EJEAFLAIJLG == 0;
		if (JPCDKDEOKMG.EJEAFLAIJLG != 0)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object MDLJCPCEJCM) =>
			{
				NPBPCCCKAEP = true;
				CGBMGEDJEOK.HOJGFFBKCPA((int)JPCDKDEOKMG.EJEAFLAIJLG);
				DDPMOHOGFID.OBLKBNACOOA(1f);
				CCFENEOJELN.GOPNKEHHEGD(JPCDKDEOKMG.EFAOABPGIJN.EFBNCCHMFCE, () =>
				{
					DNDCMGGIKJM = true;
				});
			});
		}
		else
		{
			CCFENEOJELN.GOPNKEHHEGD(JPCDKDEOKMG.EFAOABPGIJN.EFBNCCHMFCE);
			CCFENEOJELN.HBBBCLOIDPP();
		}
	}

	[CompilerGenerated]
	private void KHKKANLFDJI(GameObject MDLJCPCEJCM)
	{
		if (!DNDCMGGIKJM)
		{
			CCFENEOJELN.HBBBCLOIDPP();
		}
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

	public void GEODFLMPBKA()
	{
		HFGHFMJGDEH.anchoredPosition = Vector2.zero;
		DCLHIBHKHKB.text = JPCDKDEOKMG.FGEANDDHBBM.EFBNCCHMFCE;
		HKBFFCPCLEB.text = "";
		ALECGJNLLNK.text = $"{JPCDKDEOKMG.HDLBLNMJEIF:00}";
		EGPKPHOIFCI.gameObject.SetActive(JPCDKDEOKMG.EJEAFLAIJLG != 0);
		LBJAMBJGDIO.gameObject.SetActive(JPCDKDEOKMG.EJEAFLAIJLG == 0);
	}

	public LHGIBIHABJE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			object[] array = BLBAOLKJKLI.CEGOMBCLFEM as object[];
			if (array.Length != 0)
			{
				BPNKIHNBAED = array[0] as Action;
			}
			if (array.Length > 1)
			{
				JPCDKDEOKMG = array[1] as BGHLHDGGANB;
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (NPBPCCCKAEP)
		{
			CGBMGEDJEOK.OBOBBICCALA((int)JPCDKDEOKMG.EJEAFLAIJLG);
		}
		NPBPCCCKAEP = false;
		JPCDKDEOKMG = null;
		DNDCMGGIKJM = false;
	}

	[CompilerGenerated]
	private void AFPDHPCCPHL()
	{
		DNDCMGGIKJM = true;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			PMFPKGHKKNI();
		};
		MHCKECCEIAH.DCCGIKDBLPO(EBKJPOHGDOK.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			if (!DNDCMGGIKJM)
			{
				CCFENEOJELN.HBBBCLOIDPP();
			}
		};
		GEODFLMPBKA();
	}

	[CompilerGenerated]
	private void FCHHKKICFOG(GameObject MDLJCPCEJCM)
	{
		PMFPKGHKKNI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
