using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MMLBDFBPCML : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FJJFEFPANIN
	{
		public RepeatedField<PGCEMCDNEJI> NBGJBKAKGMN = new RepeatedField<PGCEMCDNEJI>();

		public Action BPNKIHNBAED;

		public bool OFDDMAPBCIO = true;

		public FJJFEFPANIN(RepeatedField<PGCEMCDNEJI> NMADCNHILHG, Action LBMGENDDBAI = null)
		{
			NBGJBKAKGMN = NMADCNHILHG;
			BPNKIHNBAED = LBMGENDDBAI;
		}
	}

	private RepeatedField<PGCEMCDNEJI> NMADCNHILHG = new RepeatedField<PGCEMCDNEJI>();

	private Action LBMGENDDBAI;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private List<HJIKIMIMEJH> BGALNJAPNDL = new List<HJIKIMIMEJH>();

	private List<GHPGLKOCDKK> HJHNNFLOHNG = new List<GHPGLKOCDKK>();

	private bool OGCOICLJJAF;

	private KLBCPHEONHC NKICBDHEOKE;

	private bool CIMDJDGDIOB;

	private static bool GGMCMPOKMME;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private HorizontalLayoutGroup NDPLPHFKPJB;

	private Image GCLAMIDCKEG;

	private ScrollRect PGFKJCCCPCB;

	private Text DCLHIBHKHKB;

	private Text BHLKDEBBJAB;

	private Text ALECGJNLLNK;

	private Button MDOKDHOMPNJ;

	private MonoFindChildFadeManager DJOINNDICLD;

	private CanvasGroup PAFEGIPLCBN;

	private RectTransform KFDFELAEJFH;

	private RectTransform CPJDIDHEJKG;

	private Button GELMJBIIPIG;

	private RectTransform HNEPKDHCIPD;

	private GFButton AFLCIAHIMLG;

	private ScrollListChild FNBPAHPKPHE;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void LJGGLKKDKPB(FJJFEFPANIN DMLAAAJAFLL)
	{
		GELMJBIIPIG.gameObject.JMHGAPHAOEO(DMLAAAJAFLL.OFDDMAPBCIO);
		HNEPKDHCIPD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (NKICBDHEOKE == null)
		{
			NKICBDHEOKE = new KLBCPHEONHC(FNBPAHPKPHE.GHHMGPGKEBD());
		}
		NKICBDHEOKE.PKBKGFGNFBL(0, 390427, OEPKELEFEKL);
		MHCKECCEIAH.DCCGIKDBLPO(GELMJBIIPIG).onClick = LADJJBPMKHH;
		MHCKECCEIAH.DCCGIKDBLPO(AFLCIAHIMLG).onClick = FMJLEJCMDBH;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void EGIKMLOHDBL(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < BGALNJAPNDL.Count)
		{
			BGALNJAPNDL.get_Item(JFDBEBMJNEE).GPAHFGCPCKK(HOMJKCMHFCE.OMFPOKKFHHO(NMADCNHILHG[JFDBEBMJNEE].HFECNFHCGGM).LLHOLOLDGHL);
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		if (LBMGENDDBAI != null)
		{
			LBMGENDDBAI();
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (OGCOICLJJAF)
		{
			PDOCNHDPILG.GCOIBHGFMOC();
		}
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		foreach (HJIKIMIMEJH item in BGALNJAPNDL)
		{
			item.MHEEICBDOEE();
		}
		BGALNJAPNDL.Clear();
		foreach (GHPGLKOCDKK item2 in HJHNNFLOHNG)
		{
			item2.MHEEICBDOEE();
		}
		HJHNNFLOHNG.Clear();
		KOLLBCBJPCF?.BMEMGGNDHLN();
		DJOINNDICLD.ABFGFMNBKDO -= EGIKMLOHDBL;
		NKICBDHEOKE?.MHEEICBDOEE();
		NKICBDHEOKE = null;
	}

	[CompilerGenerated]
	private void OMFAMKBBKHB(object BPHHALPPCME)
	{
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, MDOKDHOMPNJ);
		PAFEGIPLCBN.blocksRaycasts = true;
		IGGJIGCDGHA = null;
	}

	private void HKLGLKMCBLB()
	{
		HJHNNFLOHNG.Clear();
		List<PGCEMCDNEJI> list = new List<PGCEMCDNEJI>();
		foreach (PGCEMCDNEJI item in Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ())
		{
			list.Add(item);
		}
		list.Sort((PGCEMCDNEJI x, PGCEMCDNEJI y) => (int)(x.HFECNFHCGGM - y.HFECNFHCGGM));
		foreach (PGCEMCDNEJI item2 in list)
		{
			if (item2.HFECNFHCGGM == 16 || item2.HFECNFHCGGM == 47)
			{
				Transform transform = UnityEngine.Object.Instantiate(CPJDIDHEJKG.gameObject, KFDFELAEJFH).transform;
				GHPGLKOCDKK gHPGLKOCDKK = new GHPGLKOCDKK(transform);
				gHPGLKOCDKK.PKBKGFGNFBL(item2.HFECNFHCGGM, item2.MBDABOECGJH);
				transform.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				HJHNNFLOHNG.Add(gHPGLKOCDKK);
			}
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

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
	}

	private void LADJJBPMKHH(GameObject PJIBLJBPEAO)
	{
		DFLOMKNPCPD.OPNKANBOONI(KEOFKJALCNO.EMMGKHPFCFB.Lottery);
	}

	private void OEPKELEFEKL(int BPNAMLNEDMJ)
	{
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		FJJFEFPANIN fJJFEFPANIN = MMCIMBBDCPD.CEGOMBCLFEM as FJJFEFPANIN;
		NMADCNHILHG = fJJFEFPANIN.NBGJBKAKGMN;
		LBMGENDDBAI = fJJFEFPANIN.BPNKIHNBAED;
		CABFAEFNFJI();
		EAIELJDFLDI();
		AIBCGLFALKJ();
		HKLGLKMCBLB();
		BHLKDEBBJAB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		DJOINNDICLD.ABFGFMNBKDO += EGIKMLOHDBL;
		LJGGLKKDKPB(fJJFEFPANIN);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private static void BBGLPMGMIPL()
	{
		GGMCMPOKMME = false;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LKPKEOCIFAI.EKBDJOKEDPG.NKIIHGBLCLK, (object obj) =>
		{
			/*Error near IL_0001: Unknown opcode: 0xB2*/;
		});
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Singleton<EEDEOLNDCFF>.Instance.JDBNGLNILAF(GNPEIJIEMJM: false);
		PAFEGIPLCBN.blocksRaycasts = false;
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPHHALPPCME) =>
		{
			KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, MDOKDHOMPNJ);
			PAFEGIPLCBN.blocksRaycasts = true;
			IGGJIGCDGHA = null;
		});
	}

	public MMLBDFBPCML(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void AIBCGLFALKJ()
	{
		ScrollListChild component = NDPLPHFKPJB.transform.GetComponent<ScrollListChild>();
		BGALNJAPNDL.Clear();
		OGCOICLJJAF = false;
		uint kOKKEMABOMA = 0u;
		if (!(component != null))
		{
			return;
		}
		for (int i = 0; i < NMADCNHILHG.Count; i++)
		{
			PGCEMCDNEJI pGCEMCDNEJI = NMADCNHILHG[i];
			HJIKIMIMEJH hJIKIMIMEJH = new HJIKIMIMEJH(component.GHHMGPGKEBD());
			hJIKIMIMEJH.PKBKGFGNFBL(i, pGCEMCDNEJI);
			BGALNJAPNDL.Add(hJIKIMIMEJH);
			if (pGCEMCDNEJI.MDDFBDBEDLO != 0)
			{
				OGCOICLJJAF = true;
				kOKKEMABOMA = pGCEMCDNEJI.HFECNFHCGGM;
			}
		}
		if (OGCOICLJJAF)
		{
			PDOCNHDPILG.DPKEEBEJHHK(kOKKEMABOMA, 1);
		}
		DJOINNDICLD.enabled = false;
		DJOINNDICLD.enabled = true;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		NDPLPHFKPJB = EBPOFLJGDIC.GMBACJEEACH<HorizontalLayoutGroup>("mContent_Card");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		PGFKJCCCPCB = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mList_Card");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BHLKDEBBJAB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Next");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		DJOINNDICLD = EBPOFLJGDIC.GMBACJEEACH<MonoFindChildFadeManager>("mFade_Content");
		PAFEGIPLCBN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Root");
		KFDFELAEJFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DropRoot");
		CPJDIDHEJKG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Drop");
		GELMJBIIPIG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Share");
		HNEPKDHCIPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChatShare");
		AFLCIAHIMLG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CloseChatShare");
		FNBPAHPKPHE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_ChatShare");
	}

	static MMLBDFBPCML()
	{
		/*Error near IL_0001: Unknown opcode: 0xB2*/;
	}

	private void FMJLEJCMDBH(GameObject PJIBLJBPEAO)
	{
		HNEPKDHCIPD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}
}
