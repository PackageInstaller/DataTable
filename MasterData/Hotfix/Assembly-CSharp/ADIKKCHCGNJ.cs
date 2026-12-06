using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ADIKKCHCGNJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class OPMIKGLCGGL
	{
		public ELCLECKEIGP.BBPACABGNMM NLJONKNPIAL;

		public uint NAJIIMOICOE;

		public bool AHLGHOCIAHN;

		public bool DAEMJHOIEDL;

		public uint GLMHFKJLMDP;

		public uint CFPDINLKEEA;

		public uint EGICNBHIPFO;

		public OPMIKGLCGGL(ELCLECKEIGP.BBPACABGNMM NLJONKNPIAL, uint NAJIIMOICOE, bool AHLGHOCIAHN, bool DAEMJHOIEDL, uint GLMHFKJLMDP, uint CFPDINLKEEA)
		{
			this.NLJONKNPIAL = NLJONKNPIAL;
			this.NAJIIMOICOE = NAJIIMOICOE;
			this.AHLGHOCIAHN = AHLGHOCIAHN;
			this.DAEMJHOIEDL = DAEMJHOIEDL;
			this.GLMHFKJLMDP = GLMHFKJLMDP;
			this.CFPDINLKEEA = CFPDINLKEEA;
			EGICNBHIPFO = (AHLGHOCIAHN ? ((ELCLECKEIGP.NNKFPFMNIHM)Singleton<ELCLECKEIGP>.Instance.BDHFLAHEKJI(NAJIIMOICOE)) : ((ELCLECKEIGP.NNKFPFMNIHM)Singleton<ELCLECKEIGP>.Instance.PMGJEKCEGKB(NAJIIMOICOE)))?.FMGBEOFMIDM ?? 0;
		}
	}

	[CompilerGenerated]
	private sealed class PFGKFEMNEHG
	{
		public ADIKKCHCGNJ _003C_003E4__this;

		public string spineName;

		public PFGKFEMNEHG()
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

		internal void ACKLCADGFBP(string path, Object o, object u)
		{
			GameObject gameObject = (GameObject)o;
			if (!(gameObject == null))
			{
				_003C_003E4__this.BDADFOGMDCG = gameObject;
				gameObject.transform.SetParent(_003C_003E4__this.LAAFPKIIJNJ, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				component.PBEDHJLFBHF(spineName);
				component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
				component.PADJHECFOCO(1, (_003C_003E4__this.BLBAOLKJKLI.AHLGHOCIAHN == _003C_003E4__this.BLBAOLKJKLI.DAEMJHOIEDL) ? "happy" : "cry", EIJJJNEBLLN: true);
			}
		}
	}

	private OPMIKGLCGGL BLBAOLKJKLI;

	private GameObject BDADFOGMDCG;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text EGGFMCMCMOK;

	private Text AINPMEKJEKG;

	private Text ALECGJNLLNK;

	private Button EACHODHHGIJ;

	private Button IGCGLLBDECK;

	private RectTransform INDJIGPILHB;

	private Animator KNLOEPNJDIK;

	private RectTransform LAAFPKIIJNJ;

	private RectTransform NDKDJMEBOGA;

	private void FHNEHABEBKD()
	{
		NDKDJMEBOGA.KJKHOEOBEPE(BLBAOLKJKLI.CFPDINLKEEA > BLBAOLKJKLI.EGICNBHIPFO);
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0006: Stack underflow*/ < ((long[])/*Error near IL_0004: Stack underflow*/)[3])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 3;
		/*Error near IL_0007: Unknown opcode: 0xF9*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		AINPMEKJEKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title_1");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EACHODHHGIJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnRestart");
		IGCGLLBDECK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnConfirm");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		LAAFPKIIJNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chr");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(IGCGLLBDECK).onClick = DHKANLEIBBF;
		ButtonEventTriggerListener.GMBACJEEACH(EACHODHHGIJ).onClick = FBFDCCKDONP;
		if (BLBAOLKJKLI.AHLGHOCIAHN)
		{
			MDPHBEDHNFI.text = (BLBAOLKJKLI.DAEMJHOIEDL ? HOMJKCMHFCE.OEFJKLGKDEC(802544) : HOMJKCMHFCE.OEFJKLGKDEC(802545));
		}
		else
		{
			MDPHBEDHNFI.text = (BLBAOLKJKLI.DAEMJHOIEDL ? HOMJKCMHFCE.OEFJKLGKDEC(808023) : HOMJKCMHFCE.OEFJKLGKDEC(808024));
		}
		EGGFMCMCMOK.text = MOMFNLKMOGK();
		ALECGJNLLNK.text = ((BLBAOLKJKLI.NLJONKNPIAL == ELCLECKEIGP.BBPACABGNMM.Treadmill) ? $"{BLBAOLKJKLI.CFPDINLKEEA}m" : BLBAOLKJKLI.CFPDINLKEEA.ToString());
		FHNEHABEBKD();
		if (BLBAOLKJKLI.NLJONKNPIAL == ELCLECKEIGP.BBPACABGNMM.Punch)
		{
			AINPMEKJEKG.text = HOMJKCMHFCE.OEFJKLGKDEC(808027);
		}
		else if (BLBAOLKJKLI.NLJONKNPIAL == ELCLECKEIGP.BBPACABGNMM.Bench)
		{
			AINPMEKJEKG.text = HOMJKCMHFCE.OEFJKLGKDEC(808028);
		}
		else if (BLBAOLKJKLI.NLJONKNPIAL == ELCLECKEIGP.BBPACABGNMM.Treadmill)
		{
			AINPMEKJEKG.text = HOMJKCMHFCE.OEFJKLGKDEC(808029);
		}
		IFOICOFPLGE(BLBAOLKJKLI.GLMHFKJLMDP);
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

	private void FBFDCCKDONP(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		Singleton<NBNIDKMHOMD>.Instance.EAIDHPFKKLK().BNBHFBPAMNB();
	}

	public ADIKKCHCGNJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is OPMIKGLCGGL bLBAOLKJKLI)
		{
			this.BLBAOLKJKLI = bLBAOLKJKLI;
		}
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private string MOMFNLKMOGK()
	{
		NFFLLALBLHM dataById = LKPKEOCIFAI.JCJCJBGHKCD.GetDataById(BLBAOLKJKLI.GLMHFKJLMDP);
		if (dataById == null)
		{
			LoggerHelper.Error($"Gym settlement npc place config is missing. gunId = {BLBAOLKJKLI.GLMHFKJLMDP}");
			return string.Empty;
		}
		return ((!BLBAOLKJKLI.AHLGHOCIAHN) ? (BLBAOLKJKLI.DAEMJHOIEDL ? dataById.FKCDJPFCGKP : dataById.OLAIGNBAMAH) : (BLBAOLKJKLI.DAEMJHOIEDL ? dataById.AKNGCNIJMLF : dataById.EAKDENFKMGB))?.EFBNCCHMFCE ?? string.Empty;
	}

	private void IFOICOFPLGE(uint GLMHFKJLMDP)
	{
		PFGKFEMNEHG CS_0024_003C_003E8__locals8 = new PFGKFEMNEHG();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CLHFHGJABNF cLHFHGJABNF = HOMJKCMHFCE.PJCFELKGNKN(GLMHFKJLMDP);
		if (cLHFHGJABNF == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals8.spineName = cLHFHGJABNF.ENLMGGLOEFO;
		Singleton<JIHMNDGPNMF>.Instance.PFBMNIEDBFB(CS_0024_003C_003E8__locals8.spineName, (string path, Object o, object u) =>
		{
			GameObject gameObject = (GameObject)o;
			if (!(gameObject == null))
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.BDADFOGMDCG = gameObject;
				gameObject.transform.SetParent(CS_0024_003C_003E8__locals8._003C_003E4__this.LAAFPKIIJNJ, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				component.PBEDHJLFBHF(CS_0024_003C_003E8__locals8.spineName);
				component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
				component.PADJHECFOCO(1, (CS_0024_003C_003E8__locals8._003C_003E4__this.BLBAOLKJKLI.AHLGHOCIAHN == CS_0024_003C_003E8__locals8._003C_003E4__this.BLBAOLKJKLI.DAEMJHOIEDL) ? "happy" : "cry", EIJJJNEBLLN: true);
			}
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BDADFOGMDCG);
	}
}
