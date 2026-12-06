using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BAOFEJCHNHM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int PBPBNIGPHEK;

	private DCHFAAAKGAK BJJAABACFDP;

	private float IKHDDKFOOLJ;

	private StcTableDataMap<CLFGGKBHAAP> HIOIJEJNKFD;

	private System.Random HIBBBJFCMJO;

	private bool NGNCMJBNEPG;

	private bool PPDPGBLOFAA;

	private Color OCCJMNNAOPJ;

	private bool KPMKANIAFEF;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text GAOKJFNMCKA;

	private Text OMEABNGAPNJ;

	private Text BDLDDBOMOHF;

	private Text MJFJHNOJOME;

	private Text DICDNIHKPEO;

	private Text KAAOJEJKIKF;

	private Text GAAKKBAOCLP;

	private GFButton DJOJLMPHNEB;

	private GFButton IMBMGCFBEDD;

	private GFButton PJLOIMMGEFO;

	private Button AHPKDCHMMLK;

	private GFInputField GPGCPCMAAML;

	private Button GDAFPBPJKPG;

	private GFButton BEMDEIOLLIP;

	private Component DBLPMMMFMPK;

	private RectTransform LKIKCOBHFLL;

	private RectTransform LJMBNAEJCJF;

	private void ENGADFKMDHK()
	{
		OBBAHOMKLNP();
		BJJAABACFDP = DCHFAAAKGAK.None;
		PBPBNIGPHEK = 101;
	}

	[CompilerGenerated]
	private void JIKGIGNKFGF(GameObject BPHHALPPCME)
	{
		COKFDBMFOJN();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		KPMKANIAFEF = false;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		KPMKANIAFEF = false;
	}

	[CompilerGenerated]
	private void NKDKKHDINEA(GameObject BPHHALPPCME)
	{
		MGLGCFAJKEM();
	}

	private void COKFDBMFOJN()
	{
		DCHFAAAKGAK pAPJDGEPNMB = ((BJJAABACFDP == DCHFAAAKGAK.Male) ? DCHFAAAKGAK.Female : DCHFAAAKGAK.Male);
		LDOLACFEMCC(pAPJDGEPNMB);
	}

	[CompilerGenerated]
	private void HHMEDIFGHEE(GameObject BPHHALPPCME)
	{
		LDOLACFEMCC(DCHFAAAKGAK.Female);
	}

	private char DOFELPAKDAN(string EFAOABPGIJN, int NLAOEIJANAF, char MLPHOOFFKLE)
	{
		return HNPDKPBBNJF.JJAPGCKLAME(EFAOABPGIJN, NLAOEIJANAF, MLPHOOFFKLE);
	}

	private void KGCFLHBIACL()
	{
		GPGCPCMAAML.selectionFocusPosition = GPGCPCMAAML.text.Length;
		GPGCPCMAAML.ActivateInputField();
		GPGCPCMAAML.Select();
		GPGCPCMAAML.ForceLabelUpdate();
	}

	[CompilerGenerated]
	private void JEPFFIOMLEP(GameObject BPHHALPPCME)
	{
		GFDNHPHEGMI();
	}

	private void EMLCJEPDFBO()
	{
		BJJAABACFDP = DCHFAAAKGAK.Male;
		DJOJLMPHNEB.interactable = BJJAABACFDP != DCHFAAAKGAK.Male;
		IMBMGCFBEDD.interactable = BJJAABACFDP != DCHFAAAKGAK.Female;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GAOKJFNMCKA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text1");
		OMEABNGAPNJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text2");
		BDLDDBOMOHF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text3");
		MJFJHNOJOME = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text4");
		DICDNIHKPEO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumMonth");
		KAAOJEJKIKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text5");
		GAAKKBAOCLP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumDay");
		DJOJLMPHNEB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Man");
		IMBMGCFBEDD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Woman");
		PJLOIMMGEFO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BirthDaySel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		GPGCPCMAAML = EBPOFLJGDIC.GMBACJEEACH<GFInputField>("mInputField");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		BEMDEIOLLIP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Random");
		DBLPMMMFMPK = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_InputCaret");
		LKIKCOBHFLL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextMonth");
		LJMBNAEJCJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextDay");
	}

	public BAOFEJCHNHM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181865092658723E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (KPMKANIAFEF)
		{
			KGCFLHBIACL();
		}
	}

	private void NNMPJJNFJHM(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1370u, BJJAABACFDP);
			ENGADFKMDHK();
			Singleton<AccountNetCmdHandler>.Instance.DNJOCOMFLKN(NGNCMJBNEPG);
		}
	}

	private void FHMHBCMFBKA()
	{
		if (HIOIJEJNKFD.Count > 0)
		{
			int index = HIBBBJFCMJO.Next(0, (int)HIOIJEJNKFD.Count - 1);
			GPGCPCMAAML.text = HIOIJEJNKFD.GetDataByIndex(index).LOFOELMBDBM.EFBNCCHMFCE;
		}
	}

	private void DKFCCNBHKHK(uint AAKJGIKOJIA)
	{
		PBPBNIGPHEK = (int)AAKJGIKOJIA;
		if (PBPBNIGPHEK < 0)
		{
			DICDNIHKPEO.text = "--";
			GAAKKBAOCLP.text = "--";
			return;
		}
		int num = (int)AAKJGIKOJIA / 100;
		int num2 = (int)AAKJGIKOJIA % 100;
		DICDNIHKPEO.text = $"{num:D2}";
		GAAKKBAOCLP.text = $"{num2:D2}";
	}

	[CompilerGenerated]
	private void AKIIEFIOJPL(GameObject BPHHALPPCME)
	{
		LDOLACFEMCC(DCHFAAAKGAK.Male);
	}

	private void EOMKMIOKPGK()
	{
		if (PPDPGBLOFAA)
		{
			PPDPGBLOFAA = false;
			GPGCPCMAAML.text = "";
			GAOKJFNMCKA.color = OCCJMNNAOPJ;
			GPGCPCMAAML.selectionFocusPosition = 0;
			GPGCPCMAAML.ActivateInputField();
			GPGCPCMAAML.Select();
			GPGCPCMAAML.ForceLabelUpdate();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PBPBNIGPHEK = 101;
		BJJAABACFDP = DCHFAAAKGAK.None;
		IKHDDKFOOLJ = 0f;
		LKPKEOCIFAI.JKPMHPIHEAM.ForcePreLoadAll();
		HIOIJEJNKFD = LKPKEOCIFAI.JKPMHPIHEAM;
		NGNCMJBNEPG = false;
		PPDPGBLOFAA = true;
		MHCKECCEIAH.DCCGIKDBLPO(DJOJLMPHNEB).onClick = (GameObject BPHHALPPCME) =>
		{
			LDOLACFEMCC(DCHFAAAKGAK.Male);
		};
		MHCKECCEIAH.DCCGIKDBLPO(IMBMGCFBEDD).onClick = (GameObject BPHHALPPCME) =>
		{
			LDOLACFEMCC(DCHFAAAKGAK.Female);
		};
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = (GameObject BPHHALPPCME) =>
		{
			GFDNHPHEGMI();
		};
		MHCKECCEIAH.DCCGIKDBLPO(PJLOIMMGEFO).onClick = (GameObject BPHHALPPCME) =>
		{
			MGLGCFAJKEM();
		};
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
		{
			COKFDBMFOJN();
		};
		MHCKECCEIAH.DCCGIKDBLPO(BEMDEIOLLIP).onClick = (GameObject BPHHALPPCME) =>
		{
			FHMHBCMFBKA();
		};
		HIBBBJFCMJO = new System.Random();
		EMLCJEPDFBO();
		DKFCCNBHKHK((uint)PBPBNIGPHEK);
		GPGCPCMAAML.onValidateInput = DOFELPAKDAN;
		GPGCPCMAAML.text = HOMJKCMHFCE.OEFJKLGKDEC(100);
		OCCJMNNAOPJ = GAOKJFNMCKA.color;
		GAOKJFNMCKA.color = OGHFECDKBND.EBCBKBJMFFD;
		GPGCPCMAAML.Select();
		GPGCPCMAAML.ActivateInputField();
		GPGCPCMAAML.FKMOPLFDHKC(EOMKMIOKPGK);
		KPMKANIAFEF = true;
		if (KBEBLHEANKM.BAJCCPMCAIN())
		{
			LKIKCOBHFLL.KJKHOEOBEPE(JLDANEKNAAH: false);
			LJMBNAEJCJF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void LDOLACFEMCC(DCHFAAAKGAK PAPJDGEPNMB)
	{
		if (BJJAABACFDP == PAPJDGEPNMB)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup - IKHDDKFOOLJ < 0.1f)
		{
			return;
		}
		IKHDDKFOOLJ = realtimeSinceStartup;
		DJOJLMPHNEB.interactable = PAPJDGEPNMB != DCHFAAAKGAK.Male;
		IMBMGCFBEDD.interactable = PAPJDGEPNMB != DCHFAAAKGAK.Female;
		switch (PAPJDGEPNMB)
		{
		case DCHFAAAKGAK.Male:
			if (BJJAABACFDP != DCHFAAAKGAK.None)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1372u, null);
			}
			break;
		case DCHFAAAKGAK.Female:
			Singleton<MessageSystemEx>.Instance.SendMessage(1371u, null);
			break;
		}
		BJJAABACFDP = PAPJDGEPNMB;
	}

	private void MGLGCFAJKEM()
	{
		MEPKHAPINJC.LCKCLOLFOPE(PBPBNIGPHEK, DKFCCNBHKHK, HFAKLOGEFPC, NGNCMJBNEPG, FJCNIKPEGNH);
	}

	private void FJCNIKPEGNH(bool BLHNJHGKCPH)
	{
		NGNCMJBNEPG = BLHNJHGKCPH;
	}

	private void GFDNHPHEGMI()
	{
		string text = GPGCPCMAAML.text;
		if (string.IsNullOrEmpty(text))
		{
			PDOCNHDPILG.LMNJKPJOPIG(60048);
			return;
		}
		int lPICDBNGGNO = 14;
		if (KBEBLHEANKM.BGFCEOICANL(text, lPICDBNGGNO))
		{
			GPGCPCMAAML.text = KBEBLHEANKM.IEBJMHPDBMB(text, lPICDBNGGNO);
			PDOCNHDPILG.LMNJKPJOPIG(60078);
		}
		else if (!KBEBLHEANKM.PJIEKKCBIHF(text))
		{
			PDOCNHDPILG.LMNJKPJOPIG(60077);
		}
		else if (BJJAABACFDP < DCHFAAAKGAK.Male)
		{
			PDOCNHDPILG.LMNJKPJOPIG(60059);
		}
		else if (PBPBNIGPHEK < 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(60063);
		}
		else
		{
			Singleton<AccountNetCmdHandler>.Instance.LHADHOMOPJJ(text, (uint)BJJAABACFDP, (uint)PBPBNIGPHEK, NNMPJJNFJHM);
		}
	}

	[CompilerGenerated]
	private void EMCPDPENDBI(GameObject BPHHALPPCME)
	{
		FHMHBCMFBKA();
	}
}
