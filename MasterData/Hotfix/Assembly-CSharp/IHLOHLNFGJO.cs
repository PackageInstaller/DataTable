using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IHLOHLNFGJO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class HBOJNJBHOCC
	{
		public long ONICPOLHFEP;

		public HBOJNJBHOCC(long HAKHMKADMOO)
		{
			ONICPOLHFEP = HAKHMKADMOO;
		}
	}

	[CompilerGenerated]
	private sealed class MLJONGOGHOO
	{
		public GKELDAKEHBC data;

		internal void HICNBIHLGOL(GameObject o)
		{
			Singleton<JGFHCLCHJPI>.Instance.MGDIFNJCDBG(data.IHCHOJFOAAJ, checked((int ret) =>
			{
				//IL_001c: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					if (/*Error near IL_001b: Stack underflow*/ == /*Error near IL_001b: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_001e: Stack underflow*/ < ((double[])/*Error near IL_001c: Stack underflow*/)[/*Error near IL_001c: Stack underflow*/])
					{
						/*Error: Invalid branch target*/;
					}
					_ = 8;
					_ = 5;
					/*Error: End of method reached without returning.*/;
				}
				_ = (nint)(byte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Unknown opcode: 0xC5*/;
			}));
		}

		public MLJONGOGHOO()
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

	private long HAKHMKADMOO;

	private KDAHCAJMLEB GLCELCBJOEK;

	private int AGACJLIEFAC;

	private int FDIMMLAFFKC;

	private int CHBLJOMNMGA;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private List<GHIPBCLHNMG> KMMFAPHPICP = new List<GHIPBCLHNMG>();

	private GHIPBCLHNMG ICEEOKIEEPA;

	private List<ICEJPPPJGGO> DHNEKNHCKBL = new List<ICEJPPPJGGO>();

	private List<GameObject> JKHLAKKHOOP = new List<GameObject>();

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform KEILLAHJCCJ;

	private UICountdown AEAEMNGPIFA;

	private AutoScrollFade EHMFICHCPGB;

	private Text AMFPGGLMNAH;

	private Image HPCKLOCNBFE;

	private RectTransform KCPDPDDLBBB;

	private RectTransform MPNCOFNJBLE;

	private Button GDAFPBPJKPG;

	private GFButton NAOJFEMEPIJ;

	private RectTransform MDJMMBLOMJP;

	private GFButton HHLCCPMCHCB;

	private RectTransform JHMAABNFFJK;

	private void HOHOPBDLHME(GKELDAKEHBC DMLAAAJAFLL, int PCFCHJHMJOA)
	{
		MLJONGOGHOO CS_0024_003C_003E8__locals7 = new MLJONGOGHOO();
		CS_0024_003C_003E8__locals7.data = DMLAAAJAFLL;
		GameObject gameObject = Object.Instantiate(KCPDPDDLBBB.gameObject, MPNCOFNJBLE);
		JKHLAKKHOOP.Add(gameObject);
		gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		Text component = gameObject.transform.Find("GrpText/Text_Num").GetComponent<Text>();
		Transform transform = gameObject.transform.Find("GrpItem/Root/Trans_GrpFinished");
		Transform transform2 = gameObject.transform.Find("GrpItem/Root/Trans_RedPoint");
		GFButton component2 = gameObject.transform.Find("GrpItem/Root").GetComponent<GFButton>();
		component.text = CS_0024_003C_003E8__locals7.data.LJNINEJPMPH.ToString();
		float num = -200f;
		float num2 = 593f;
		gameObject.transform.localPosition = new Vector3(num + num2 * (((float)CS_0024_003C_003E8__locals7.data.IHCHOJFOAAJ - 1f) / (float)(PCFCHJHMJOA - 1)), gameObject.transform.localPosition.y, 0f);
		uint num3 = 0u;
		foreach (KeyValuePair<uint, uint> item in CS_0024_003C_003E8__locals7.data.AGIAEBKPEIM)
		{
			num3 = item.Key;
		}
		transform.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		transform2.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		if (CHBLJOMNMGA >= CS_0024_003C_003E8__locals7.data.LJNINEJPMPH)
		{
			if (!Singleton<JGFHCLCHJPI>.Instance.IPLBONLPFBP(CS_0024_003C_003E8__locals7.data.IHCHOJFOAAJ))
			{
				transform2.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				MHCKECCEIAH.DCCGIKDBLPO(component2.gameObject).onClick = (GameObject o) =>
				{
					Singleton<JGFHCLCHJPI>.Instance.MGDIFNJCDBG(CS_0024_003C_003E8__locals7.data.IHCHOJFOAAJ, checked((int ret) =>
					{
						//IL_001c: Invalid comparison between Unknown and F8
						if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
						{
							if (/*Error near IL_001b: Stack underflow*/ == /*Error near IL_001b: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if ((double)/*Error near IL_001e: Stack underflow*/ < ((double[])/*Error near IL_001c: Stack underflow*/)[/*Error near IL_001c: Stack underflow*/])
							{
								/*Error: Invalid branch target*/;
							}
							_ = 8;
							_ = 5;
							/*Error: End of method reached without returning.*/;
						}
						_ = (nint)(byte)/*Error near IL_0003: Stack underflow*/;
						/*Error near IL_0004: Unknown opcode: 0xC5*/;
					}));
				};
			}
			else
			{
				transform.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				if (num3 != 0)
				{
					OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(num3);
					Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(component2.gameObject, oEDJAIAEONJ, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
				}
			}
		}
		else if (num3 != 0)
		{
			OIJFLKHENML oEDJAIAEONJ2 = HOMJKCMHFCE.OMFPOKKFHHO(num3);
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(component2.gameObject, oEDJAIAEONJ2, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		}
	}

	private void OJCCDAKGFGH(GameObject PJIBLJBPEAO)
	{
		Singleton<JGFHCLCHJPI>.Instance.FLALFAKEBDJ((int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				MDJMMBLOMJP.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				JHMAABNFFJK.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			}
		});
	}

	private void HNCAGCBCKOL(GHIPBCLHNMG OIAPNLFMIFI)
	{
		if (AGACJLIEFAC < OIAPNLFMIFI.JGHOMMNALCB)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260262));
			return;
		}
		if (ICEEOKIEEPA != null)
		{
			ICEEOKIEEPA.LIFGEAPPCNK(NGADOECMJMP: true);
		}
		OIAPNLFMIFI.LIFGEAPPCNK(NGADOECMJMP: false);
		ICEEOKIEEPA = OIAPNLFMIFI;
		JODBHGDFDHP();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		JONMCMPPKML();
	}

	private void IAONOAHJMAL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<JGFHCLCHJPI>.Instance.LPMJBJNIIGE();
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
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
		Singleton<MessageSystemEx>.Instance.RemoveListener(1442u, GEFMHFCNAME);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6005u, IAONOAHJMAL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, IAONOAHJMAL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6010u, CPMGMGCIDMA);
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		foreach (GHIPBCLHNMG item in KMMFAPHPICP)
		{
			item.MHEEICBDOEE();
		}
		KMMFAPHPICP.Clear();
		foreach (ICEJPPPJGGO item2 in DHNEKNHCKBL)
		{
			item2.MHEEICBDOEE();
		}
		DHNEKNHCKBL.Clear();
		foreach (GameObject item3 in JKHLAKKHOOP)
		{
			Object.Destroy(item3);
		}
		JKHLAKKHOOP.Clear();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	private void CPMGMGCIDMA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			IGGJIGCDGHA = null;
			DFCLAJHAKPH();
		});
	}

	[CompilerGenerated]
	private void FFENCHAMCHM(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			MDJMMBLOMJP.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			JHMAABNFFJK.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		HBOJNJBHOCC hBOJNJBHOCC = MMCIMBBDCPD.CEGOMBCLFEM as HBOJNJBHOCC;
		HAKHMKADMOO = hBOJNJBHOCC.ONICPOLHFEP;
		CABFAEFNFJI();
		EAIELJDFLDI();
		PEFEECLIDJG();
		DFCLAJHAKPH();
		MDJMMBLOMJP.gameObject.KLCJCELOAKB(!GLCELCBJOEK.BNDGBIHPLDH);
		JHMAABNFFJK.gameObject.KLCJCELOAKB(GLCELCBJOEK.BNDGBIHPLDH);
	}

	[CompilerGenerated]
	private void EBPBPACNCBP(object BPHHALPPCME)
	{
		IGGJIGCDGHA = null;
		DFCLAJHAKPH();
	}

	private void HGLLOKCPLEN(GameObject PJIBLJBPEAO)
	{
		EIGMLFHLNDF dataById = LKPKEOCIFAI.NBHPHDLPCCF.GetDataById(Singleton<JGFHCLCHJPI>.Instance.HADLJHNHFNC);
		int item = 0;
		foreach (KeyValuePair<uint, uint> item2 in dataById.AOMCIGNFIID)
		{
			item = (int)item2.Key;
		}
		List<int> aAKOKEIHKDG = new List<int> { item, 4, 1001 };
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
	}

	private void JODBHGDFDHP()
	{
		foreach (ICEJPPPJGGO item2 in DHNEKNHCKBL)
		{
			item2.MHEEICBDOEE();
		}
		DHNEKNHCKBL.Clear();
		List<uint> list = new List<uint>();
		MKOLBENHFPP dataById = LKPKEOCIFAI.AHABKGDNHJE.GetDataById(ICEEOKIEEPA.JGHOMMNALCB);
		for (int i = 0; i < dataById.PBBLNJONGKH.Count; i++)
		{
			uint item = dataById.PBBLNJONGKH[i];
			list.Add(item);
		}
		list.Sort((uint a, uint b) =>
		{
			int num = Singleton<JGFHCLCHJPI>.Instance.MHGFFEGFPMA(a);
			int num2 = Singleton<JGFHCLCHJPI>.Instance.MHGFFEGFPMA(b);
			if (num == num2)
			{
				return (int)(a - b);
			}
			return (num2 != 2 && num != 1) ? 1 : (-1);
		});
		ScrollListChild component = EHMFICHCPGB.GetComponent<ScrollListChild>();
		if (component != null)
		{
			foreach (uint item3 in list)
			{
				PPJNCJJBCOI dataById2 = LKPKEOCIFAI.JKDDBJEKGON.GetDataById(item3);
				ICEJPPPJGGO iCEJPPPJGGO = new ICEJPPPJGGO(component.GHHMGPGKEBD());
				iCEJPPPJGGO.PKBKGFGNFBL(dataById2, ICEEOKIEEPA.JGHOMMNALCB);
				DHNEKNHCKBL.Add(iCEJPPPJGGO);
			}
		}
		EHMFICHCPGB.enabled = false;
		EHMFICHCPGB.enabled = true;
		JONMCMPPKML();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void DFCLAJHAKPH()
	{
		AEAEMNGPIFA.GMBABDPHHIL(HAKHMKADMOO);
		AEAEMNGPIFA.LANABCFKEAD((bool NBGPKFCBCMC) =>
		{
			_ = ((byte[])/*Error near IL_0002: Stack underflow*/)[(object)null];
			/*Error near IL_0002: Unknown opcode: 0xC4*/;
		});
		GLCELCBJOEK = Singleton<JGFHCLCHJPI>.Instance.JLFDONGCECC();
		AGACJLIEFAC = (int)GLCELCBJOEK.DOPNCIPADBF;
		FDIMMLAFFKC = LKPKEOCIFAI.AHABKGDNHJE.GetList().Count;
		foreach (GHIPBCLHNMG item in KMMFAPHPICP)
		{
			item.MHEEICBDOEE();
		}
		KMMFAPHPICP.Clear();
		ScrollListChild component = KEILLAHJCCJ.GetComponent<ScrollListChild>();
		if (component != null)
		{
			for (int num = 1; num <= FDIMMLAFFKC; num++)
			{
				GHIPBCLHNMG gHIPBCLHNMG = new GHIPBCLHNMG(component.GHHMGPGKEBD());
				MKOLBENHFPP dataById = LKPKEOCIFAI.AHABKGDNHJE.GetDataById(num);
				gHIPBCLHNMG.PKBKGFGNFBL(num, JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM), HNCAGCBCKOL);
				gHIPBCLHNMG.CPLMKGKHOAA(AGACJLIEFAC < num);
				gHIPBCLHNMG.OHCIPMJEGKO(Singleton<JGFHCLCHJPI>.Instance.BIIGLKKOAMK(num));
				KMMFAPHPICP.Add(gHIPBCLHNMG);
			}
			KMMFAPHPICP.get_Item(Mathf.Min(FDIMMLAFFKC, AGACJLIEFAC) - 1).LIFGEAPPCNK(NGADOECMJMP: false);
			ICEEOKIEEPA = KMMFAPHPICP.get_Item(Mathf.Min(FDIMMLAFFKC, AGACJLIEFAC) - 1);
			JODBHGDFDHP();
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		JODBHGDFDHP();
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = OJCCDAKGFGH;
		MHCKECCEIAH.DCCGIKDBLPO(NAOJFEMEPIJ).onClick = HGLLOKCPLEN;
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KEILLAHJCCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTabBtn");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		EHMFICHCPGB = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mTrans_TaskContent");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		HPCKLOCNBFE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_ProgressBar");
		KCPDPDDLBBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mRewardItem");
		MPNCOFNJBLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StepRewards");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		NAOJFEMEPIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Preview");
		MDJMMBLOMJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Receive");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Receive");
		JHMAABNFFJK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Text");
	}

	[CompilerGenerated]
	private void FLEHLACHIEK(bool NBGPKFCBCMC)
	{
		_ = ((byte[])/*Error near IL_0002: Stack underflow*/)[(object)null];
		/*Error near IL_0002: Unknown opcode: 0xC4*/;
	}

	private void GEFMHFCNAME(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(260010));
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public IHLOHLNFGJO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void JONMCMPPKML()
	{
		for (int i = 1; i <= FDIMMLAFFKC; i++)
		{
			if (AGACJLIEFAC >= i)
			{
				KMMFAPHPICP.get_Item(i - 1).OHCIPMJEGKO(Singleton<JGFHCLCHJPI>.Instance.BIIGLKKOAMK(i));
				KMMFAPHPICP.get_Item(i - 1).LNNKGPBOHMF(Singleton<JGFHCLCHJPI>.Instance.PPKDELIOMIC(i));
			}
		}
		foreach (ICEJPPPJGGO item in DHNEKNHCKBL)
		{
			item.DNAPAKMOOCN();
		}
		CHBLJOMNMGA = Singleton<JGFHCLCHJPI>.Instance.GJDGBJEENDP();
		AMFPGGLMNAH.text = CHBLJOMNMGA.ToString();
		List<GKELDAKEHBC> list = LKPKEOCIFAI.LMGGGKNCJGO.GetList();
		int num = 0;
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		dictionary.Add(0, 0f);
		dictionary.Add(1, 0.24554707f);
		float num2 = (1f - dictionary.get_Item(1)) / 4f;
		for (int j = 2; j <= 5; j++)
		{
			dictionary.Add(j, dictionary.get_Item(1) + (float)(j - 1) * num2);
		}
		for (int k = 0; k < list.Count; k++)
		{
			if (CHBLJOMNMGA <= list.get_Item(k).LJNINEJPMPH)
			{
				HPCKLOCNBFE.fillAmount = dictionary.get_Item(k) + ((float)CHBLJOMNMGA - (float)num) / (float)(list.get_Item(k).LJNINEJPMPH - num) * (dictionary.get_Item(k + 1) - dictionary.get_Item(k));
				CAHKFAEFHAB();
				break;
			}
			num = (int)list.get_Item(k).LJNINEJPMPH;
		}
	}

	private void CAHKFAEFHAB()
	{
		List<GKELDAKEHBC> list = LKPKEOCIFAI.LMGGGKNCJGO.GetList();
		foreach (GameObject item in JKHLAKKHOOP)
		{
			Object.Destroy(item);
		}
		JKHLAKKHOOP.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			HOHOPBDLHME(list.get_Item(i), list.Count);
		}
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1442u, GEFMHFCNAME);
		Singleton<MessageSystemEx>.Instance.AddListener(6005u, IAONOAHJMAL);
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, IAONOAHJMAL);
		Singleton<MessageSystemEx>.Instance.AddListener(6010u, CPMGMGCIDMA);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
