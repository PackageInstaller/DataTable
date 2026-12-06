using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ECDOEDOOFHF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private bool OOMPPBBIGEK;

	private Transform NIPFPNIJOLE;

	private IKNJDCOHGPN OFFKBMHLHEF;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator EOBHELMIIEL;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Text HFNPHAELKID;

	private Text MDJHMONOKAJ;

	private Text IMLGFNDPLLI;

	private GFButton MKOGEEPIDOH;

	private RectTransform PBPNGOOACLG;

	private GFButton KBFBINDEJJG;

	private GFButton NHHBPAODEGI;

	private Text LCBCPBBECKF;

	private RectTransform OCGNPJOCFHG;

	private GFButton DGOCDBAAALO;

	private Text CECDEJHJELE;

	private RectTransform NHKAGNOFANF;

	private GFButton AIOCOLFELLP;

	private void MPHPOEIDBEO(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2ExploreGradeDialog);
	}

	private void BLNADMDHGNK()
	{
		if (OFFKBMHLHEF != null)
		{
			HFNPHAELKID.text = OFFKBMHLHEF.AKFBPHIKGDJ.HKNGPGCCDAN();
			MDJHMONOKAJ.text = HOMJKCMHFCE.OEFJKLGKDEC(381165);
			IMLGFNDPLLI.text = OFFKBMHLHEF.AKFBPHIKGDJ.GNMMJGGLCFF();
			LCBCPBBECKF.text = OFFKBMHLHEF.GCMIOJAHOEB().ToString("D2");
			PBPNGOOACLG.gameObject.SetActive(OFFKBMHLHEF.KDLMMKDBNIE.HIIEBPJCGFN());
			NIPFPNIJOLE.gameObject.SetActive(OFFKBMHLHEF.CEFEFBPFNEF.HIIEBPJCGFN());
			OCGNPJOCFHG.gameObject.SetActive(OFFKBMHLHEF.DPGHKCCGPOF());
			if (OFFKBMHLHEF.GKOCPPCFGLO == null)
			{
				CECDEJHJELE.text = HOMJKCMHFCE.OEFJKLGKDEC(382017);
				NHKAGNOFANF.gameObject.SetActive(value: false);
			}
			else
			{
				CECDEJHJELE.text = HOMJKCMHFCE.OEFJKLGKDEC(381103);
				NHKAGNOFANF.gameObject.SetActive(value: true);
			}
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		BLNADMDHGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = NNHIIEKMBGE;
		MHCKECCEIAH.DCCGIKDBLPO(MKOGEEPIDOH).onClick = FMCLMDEAEJG;
		MHCKECCEIAH.DCCGIKDBLPO(KBFBINDEJJG).onClick = LPIEOEAHMAG;
		MHCKECCEIAH.DCCGIKDBLPO(NHHBPAODEGI).onClick = MPHPOEIDBEO;
		MHCKECCEIAH.DCCGIKDBLPO(DGOCDBAAALO).onClick = NFOEOPDDJKK;
		MHCKECCEIAH.DCCGIKDBLPO(AIOCOLFELLP).onClick = MAMELBONJGI;
		OFFKBMHLHEF = IKNJDCOHGPN.GMBACJEEACH();
		HFNPHAELKID.text = "";
		MDJHMONOKAJ.text = "";
		IMLGFNDPLLI.text = "";
		OLIMCCDAJAH();
		Singleton<MessageSystemEx>.Instance.AddListener(28009u, OKNHLCDBELN);
	}

	private void OKNHLCDBELN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DNNCGBAAKHH iDHNLKIIHLM = (DNNCGBAAKHH)DKMPBDOFJNA.PGLIFEADPLM;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2SettlementPanel, BMDCBNCGKEG.GOAEDJKLEPD.GHMPEKMPECH(iDHNLKIIHLM));
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		CABFAEFNFJI();
		NIPFPNIJOLE = KBFBINDEJJG.GetComponent<LuaBindingNew>().GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		OLIMCCDAJAH();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (OFFKBMHLHEF.PGCCFGIDJLM())
		{
			EOBHELMIIEL.NPLHKJDDACM("FadeIn");
		}
		OLIMCCDAJAH();
	}

	public ECDOEDOOFHF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_0007: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0008: Stack underflow*/ == ((double[])/*Error near IL_0007: Stack underflow*/)[/*Error near IL_0004: ldloc 45 (out-of-bounds)*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void ILOHEHILBDC(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			if (OOMPPBBIGEK)
			{
				OKPECGKGFLA.PNMDJKKDNNF(IHNMOEOLPGL.BBMMCEIGDCP, KLIDNCHMIGA);
			}
		}
		else
		{
			OOMPPBBIGEK = false;
			BBAHHKGOAOP.GHFBIPNAGJM(this, NGADOECMJMP: true);
		}
	}

	[CompilerGenerated]
	private void LJGONPNLELG(object BLBAOLKJKLI)
	{
		OFFKBMHLHEF.NMIHIOBMMLP();
		OLIMCCDAJAH();
	}

	private void OLIMCCDAJAH()
	{
		if (!OOMPPBBIGEK)
		{
			OOMPPBBIGEK = true;
			BBAHHKGOAOP.GHFBIPNAGJM(this, NGADOECMJMP: false);
			OKPECGKGFLA.JNAAJAMMLMF(IHNMOEOLPGL.BBMMCEIGDCP, ILOHEHILBDC);
		}
	}

	private void MAMELBONJGI(GameObject PJIBLJBPEAO)
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(3210018), HOMJKCMHFCE.OEFJKLGKDEC(381035), null, (object BLBAOLKJKLI) =>
		{
			OFFKBMHLHEF.NMIHIOBMMLP();
			OLIMCCDAJAH();
		});
	}

	private void NFOEOPDDJKK(GameObject PJIBLJBPEAO)
	{
		if (IHNMOEOLPGL.DPEMABFIJNJ(OFFKBMHLHEF.PFINJNBFBFG, AKDCDBBMJIM: true, OBBAHOMKLNP))
		{
			return;
		}
		if (OFFKBMHLHEF.GKOCPPCFGLO == null || OFFKBMHLHEF.GKOCPPCFGLO.GBAHOHHICCB == null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2DifficultyPanel);
			return;
		}
		HAMDIOKCGCD.MGHPCLGPFBN.JJENNNJELAG jJENNNJELAG = OFFKBMHLHEF.GKOCPPCFGLO.GBAHOHHICCB.APDEAGJFCDI;
		switch (jJENNNJELAG)
		{
		case HAMDIOKCGCD.MGHPCLGPFBN.JJENNNJELAG.Sect:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogue2SelectSectPanel);
			break;
		case HAMDIOKCGCD.MGHPCLGPFBN.JJENNNJELAG.Gun:
		{
			GGKFAGPOCLO.HEAKCGMBCIK lCHDHKPOFMB3 = GGKFAGPOCLO.HEAKCGMBCIK.GHMPEKMPECH(jJENNNJELAG);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogue2SelectPanel, lCHDHKPOFMB3);
			break;
		}
		case HAMDIOKCGCD.MGHPCLGPFBN.JJENNNJELAG.Chip:
		{
			GGKFAGPOCLO.HEAKCGMBCIK lCHDHKPOFMB2 = GGKFAGPOCLO.HEAKCGMBCIK.GHMPEKMPECH(jJENNNJELAG);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogue2SelectPanel, lCHDHKPOFMB2);
			break;
		}
		case HAMDIOKCGCD.MGHPCLGPFBN.JJENNNJELAG.Precious:
		{
			GGKFAGPOCLO.HEAKCGMBCIK lCHDHKPOFMB = GGKFAGPOCLO.HEAKCGMBCIK.GHMPEKMPECH(jJENNNJELAG);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogue2SelectPanel, lCHDHKPOFMB);
			break;
		}
		case HAMDIOKCGCD.MGHPCLGPFBN.JJENNNJELAG.Started:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogue2ChapterPanel);
			break;
		default:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2DifficultyPanel);
			break;
		case HAMDIOKCGCD.MGHPCLGPFBN.JJENNNJELAG.ConfirmStart:
			break;
		}
	}

	private void KLIDNCHMIGA(int CLPIBAHMDDP)
	{
		OOMPPBBIGEK = false;
		BBAHHKGOAOP.GHFBIPNAGJM(this, NGADOECMJMP: true);
		BLNADMDHGNK();
	}

	private void FMCLMDEAEJG(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(28009u, OKNHLCDBELN);
		base.FALCDMCOLAO();
		OOMPPBBIGEK = false;
	}

	private void LPIEOEAHMAG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2TalentPanel);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		MDJHMONOKAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LastTime");
		IMLGFNDPLLI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDetail");
		MKOGEEPIDOH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnGallery");
		PBPNGOOACLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GalleryRedPoint");
		KBFBINDEJJG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Talent");
		NHHBPAODEGI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Grade");
		LCBCPBBECKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GradeNum");
		OCGNPJOCFHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GradeRedPoint");
		DGOCDBAAALO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Explore");
		CECDEJHJELE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Explore");
		NHKAGNOFANF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Stop");
		AIOCOLFELLP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Stop");
	}

	private void NNHIIEKMBGE(GameObject PJIBLJBPEAO)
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
}
