using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JBJDAHEKFPF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GEAMGMBIHOP
	{
		public string FHBPACPAFKK;

		public string BLFEEBACAFL;

		public Action NGACELKEAFH;

		public Action BMCDMFEHDPM;

		public bool CLOLDENPLMC;

		public Action FBBNKNOLJLF;

		public string PONGMBOFIMA;

		public int OEMKDFGJPLB;

		public KOOODOBOGBA.OFPKOLFGBEM HFAKLOGEFPC;

		public Action FEKCELFJMMA;

		public string MGLPIINHLCP;

		public GEAMGMBIHOP(string KCNHBAGLBLL, string DAGKDNMBOKK, Action JOCLBKEECAA, Action AJNMCAMNJAJ, bool EIEFPGOLEPL, string FEKDBLLCBHK, int LGGOALLCPPP = 208, KOOODOBOGBA.OFPKOLFGBEM LFBHJHMKJNO = KOOODOBOGBA.OFPKOLFGBEM.Default, Action BGIBPLPHKAF = null, Action CBMGOBAFECE = null)
		{
			FHBPACPAFKK = KCNHBAGLBLL;
			NGACELKEAFH = JOCLBKEECAA;
			BLFEEBACAFL = DAGKDNMBOKK;
			BMCDMFEHDPM = AJNMCAMNJAJ;
			CLOLDENPLMC = EIEFPGOLEPL;
			FBBNKNOLJLF = BGIBPLPHKAF;
			PONGMBOFIMA = FEKDBLLCBHK;
			OEMKDFGJPLB = LGGOALLCPPP;
			HFAKLOGEFPC = LFBHJHMKJNO;
			FEKCELFJMMA = CBMGOBAFECE;
		}
	}

	private GEAMGMBIHOP MEMIOLFKOCJ;

	private bool IEAEBIJHOHE;

	private bool GOMCAEGDIAM;

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Button GDAFPBPJKPG;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private Text EGGFMCMCMOK;

	private GFButton PGPGDMDFONA;

	private Text FHEABBCJPOI;

	private RectTransform CDCHLLMNFCA;

	private Text MDPHBEDHNFI;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void EAIELJDFLDI()
	{
		EKLHLCICAGO.HNHNMLLJGOI(GNIONKMLMDA);
		GDAFPBPJKPG.HNHNMLLJGOI(GPPHFCCOBHM);
		DFKHKPJCBEP.HNHNMLLJGOI(GPPHFCCOBHM);
		HLBCLDBCECP.HNHNMLLJGOI(GPPHFCCOBHM);
		PGPGDMDFONA.HNHNMLLJGOI(CKKKGBLMGOC);
	}

	private void CKKKGBLMGOC(GameObject PJIBLJBPEAO)
	{
		IEAEBIJHOHE = !IEAEBIJHOHE;
		CDCHLLMNFCA.KJKHOEOBEPE(IEAEBIJHOHE);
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		BLNADMDHGNK();
	}

	private void GNIONKMLMDA(GameObject PJIBLJBPEAO)
	{
		GOMCAEGDIAM = true;
		GPPHFCCOBHM(null);
		MEMIOLFKOCJ.NGACELKEAFH?.Invoke();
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		PGPGDMDFONA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Hint");
		FHEABBCJPOI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Toggle");
		CDCHLLMNFCA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgOn");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
	}

	private void GPPHFCCOBHM(GameObject PJIBLJBPEAO)
	{
		if (IEAEBIJHOHE)
		{
			if (MEMIOLFKOCJ.CLOLDENPLMC)
			{
				if (!string.IsNullOrEmpty(MEMIOLFKOCJ.BLFEEBACAFL))
				{
					if (!string.IsNullOrEmpty(MEMIOLFKOCJ.PONGMBOFIMA))
					{
						PlayerPrefs.SetString(MEMIOLFKOCJ.BLFEEBACAFL, MEMIOLFKOCJ.PONGMBOFIMA);
					}
					else
					{
						PlayerPrefs.SetString(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + MEMIOLFKOCJ.BLFEEBACAFL, "save");
					}
				}
			}
			else
			{
				MEMIOLFKOCJ.FBBNKNOLJLF?.Invoke();
			}
			if (GOMCAEGDIAM)
			{
				MEMIOLFKOCJ.FEKCELFJMMA?.Invoke();
			}
		}
		OBBAHOMKLNP();
		MEMIOLFKOCJ.BMCDMFEHDPM?.Invoke();
	}

	private void BLNADMDHGNK()
	{
		EGGFMCMCMOK.text = MEMIOLFKOCJ.FHBPACPAFKK;
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(MEMIOLFKOCJ.OEMKDFGJPLB);
		if (!string.IsNullOrEmpty(MEMIOLFKOCJ.MGLPIINHLCP))
		{
			FHEABBCJPOI.text = MEMIOLFKOCJ.MGLPIINHLCP;
		}
		else if (MEMIOLFKOCJ.CLOLDENPLMC)
		{
			FHEABBCJPOI.text = HOMJKCMHFCE.OEFJKLGKDEC(103079);
		}
		else
		{
			FHEABBCJPOI.text = HOMJKCMHFCE.OEFJKLGKDEC(1099);
		}
		IEAEBIJHOHE = false;
		GOMCAEGDIAM = false;
		CDCHLLMNFCA.KJKHOEOBEPE(IEAEBIJHOHE);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public JBJDAHEKFPF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		MEMIOLFKOCJ = BLBAOLKJKLI.CEGOMBCLFEM as GEAMGMBIHOP;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
