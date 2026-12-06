using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FCOEJOLLIHD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class LMADPDHOJNM
	{
		public uint COPHNIIMEGK;

		public long ONICPOLHFEP;

		public LMADPDHOJNM(uint FFKOCPJABGH, long HAKHMKADMOO)
		{
			COPHNIIMEGK = FFKOCPJABGH;
			ONICPOLHFEP = HAKHMKADMOO;
		}
	}

	private uint LNELHJPOFHG;

	private long ODAHENDGBND;

	private int ABKJNAPPGOC;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private Dictionary<int, BLHPNPDCHLA> DHNEKNHCKBL = new Dictionary<int, BLHPNPDCHLA>();

	private List<NCOLLGIOMGE> ILGGFPCLDGM = new List<NCOLLGIOMGE>();

	private float FGCMPAFPBJP;

	private LuaBindingNew EBPOFLJGDIC;

	private UICountdown AEAEMNGPIFA;

	private SuperGridScrollerController DHLBLPFBGEK;

	private Text AMFPGGLMNAH;

	private SmoothMask HPCKLOCNBFE;

	private RectTransform KCPDPDDLBBB;

	private RectTransform MPNCOFNJBLE;

	private Button GDAFPBPJKPG;

	private GFButton NAOJFEMEPIJ;

	private RectTransform MDJMMBLOMJP;

	private GFButton HHLCCPMCHCB;

	private RectTransform JHMAABNFFJK;

	private RectTransform ENMINDNPMPG;

	private RectTransform BIADDINIJDP;

	private RectTransform MHIFIAKPLMI;

	private Text PJGLGMKFLAN;

	private RectTransform GOEHNPCKHMD;

	private RectTransform JJCGIKMOGBP;

	[CompilerGenerated]
	private void EBPBPACNCBP(object BPHHALPPCME)
	{
		DAJCDMAMFBD = null;
		GEGAOBODHOE();
		LKGPCNMGELL();
	}

	private void IAONOAHJMAL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0002: Expected I8, but got I4
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		((long[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 6L;
		if ((int)/*Error near IL_0005: Stack underflow*/ != 6)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((ushort[])/*Error near IL_0007: Stack underflow*/)[/*Error near IL_0006: Stack underflow*/ - /*Error near IL_0006: Stack underflow*/];
		/*Error near IL_0007: Unknown opcode: 0xBC*/;
	}

	private void DFCLAJHAKPH()
	{
		AEAEMNGPIFA.GMBABDPHHIL(ODAHENDGBND);
		AEAEMNGPIFA.LANABCFKEAD((bool NBGPKFCBCMC) =>
		{
			_ = ((byte[])/*Error near IL_0002: Stack underflow*/)[(object)null];
			/*Error near IL_0002: Unknown opcode: 0xC4*/;
		});
		JODBHGDFDHP();
	}

	private void HGLLOKCPLEN(GameObject PJIBLJBPEAO)
	{
		KCPJHJLMNHF dataById = LKPKEOCIFAI.GOLKNMDLNKE.GetDataById(Singleton<MMDKDKCBNDC>.Instance.HADLJHNHFNC);
		if (dataById != null)
		{
			uint num = uint.Parse(HOMJKCMHFCE.OMFPOKKFHHO(dataById.CJFGFGCJCJK).DPPENLJMBCA);
			uint gLMHFKJLMDP = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num).AFALBEJNOGK;
			IBJCENFDKEK.PGPCBGKGDNP jKDLNFGCMHA = new IBJCENFDKEK.PGPCBGKGDNP
			{
				GLMHFKJLMDP = gLMHFKJLMDP,
				NKDDOIAODFF = PJOKPBJCEIJ.IBHEFAGGOHF.UIClothesPreview,
				OPKMALFJPLH = num
			};
			FGOOMGOBHMK oGPFOJIEJMD = new FGOOMGOBHMK(gLMHFKJLMDP, num, jKDLNFGCMHA);
			Singleton<IHNCCNCGBBM>.Instance.KKGLEBGLMLO(OPAIOHOAACK.Barrack, oGPFOJIEJMD);
		}
	}

	private void IMEGMNLEKDE(LoopGridViewItem FDMMKGKDJHI)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		JODBHGDFDHP();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		LMADPDHOJNM lMADPDHOJNM = MMCIMBBDCPD.CEGOMBCLFEM as LMADPDHOJNM;
		ODAHENDGBND = lMADPDHOJNM.ONICPOLHFEP;
		CABFAEFNFJI();
		EAIELJDFLDI();
		PEFEECLIDJG();
		DHLBLPFBGEK.FNDPOPNPFMI = IMEGMNLEKDE;
		DHLBLPFBGEK.PLPAJEHLGFB = IBKHNIKNMJB;
		LayoutRebuilder.ForceRebuildLayoutImmediate(JJCGIKMOGBP);
		FGCMPAFPBJP = GOEHNPCKHMD.sizeDelta.x;
		DFCLAJHAKPH();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		DHLBLPFBGEK = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mTrans_TaskList");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		HPCKLOCNBFE = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mImage_ProgressBar");
		KCPDPDDLBBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mRewardItem");
		MPNCOFNJBLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StepRewards");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		NAOJFEMEPIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Preview");
		MDJMMBLOMJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Receive");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Receive");
		JHMAABNFFJK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Text");
		ENMINDNPMPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpState");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		MHIFIAKPLMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReceive");
		PJGLGMKFLAN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpIntegral");
		GOEHNPCKHMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mRectTrans_GrpRewardList");
		JJCGIKMOGBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBottom");
	}

	private void IIJNABFLMEH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JODBHGDFDHP();
	}

	private void JONMCMPPKML()
	{
		List<PCKJBOOBLFM> list = Singleton<MMDKDKCBNDC>.Instance.ACHCCCDNPPM;
		if (list == null)
		{
			return;
		}
		list.Sort((PCKJBOOBLFM a, PCKJBOOBLFM b) =>
		{
			int num5 = Singleton<MMDKDKCBNDC>.Instance.MHGFFEGFPMA(a.IHCHOJFOAAJ);
			int num6 = Singleton<MMDKDKCBNDC>.Instance.MHGFFEGFPMA(b.IHCHOJFOAAJ);
			if (num5 == num6)
			{
				return (int)(a.IHCHOJFOAAJ - b.IHCHOJFOAAJ);
			}
			return (num6 != 2 && num5 != 1) ? 1 : (-1);
		});
		DHLBLPFBGEK.OOBMAFNFHCM();
		ABKJNAPPGOC = Singleton<MMDKDKCBNDC>.Instance.PENEELOKGPC();
		AMFPGGLMNAH.text = ABKJNAPPGOC.ToString();
		CAHKFAEFHAB();
		GEGAOBODHOE();
		LKGPCNMGELL();
		List<INPNOHPAEKC> list2 = Singleton<MMDKDKCBNDC>.Instance.MIDICIBHNIH;
		if (ABKJNAPPGOC >= list2.get_Item(list2.Count - 1).KCEHAJMGDJI)
		{
			HPCKLOCNBFE.FillAmount = 1f;
			return;
		}
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		dictionary.Add(0, 0f);
		dictionary.Add(1, (FGCMPAFPBJP / 2f - 200f) / FGCMPAFPBJP);
		float num = (1f - dictionary.get_Item(1)) / (float)(list2.Count - 1);
		for (int num2 = 2; num2 <= list2.Count; num2++)
		{
			dictionary.Add(num2, dictionary.get_Item(1) + (float)(num2 - 1) * num);
		}
		int num3 = 0;
		for (int num4 = 0; num4 < list2.Count; num4++)
		{
			if (ABKJNAPPGOC > list2.get_Item(num4).IGIJMHFIDOM)
			{
				num3 = (int)list2.get_Item(num4).IGIJMHFIDOM;
				continue;
			}
			HPCKLOCNBFE.FillAmount = dictionary.get_Item(num4) + ((float)ABKJNAPPGOC - (float)num3) / (float)(list2.get_Item(num4).IGIJMHFIDOM - num3) * (dictionary.get_Item(num4 + 1) - dictionary.get_Item(num4));
			break;
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		List<PCKJBOOBLFM> list = Singleton<MMDKDKCBNDC>.Instance.ACHCCCDNPPM;
		if (list != null && FDMMKGKDJHI.DMLAAAJAFLL is BLHPNPDCHLA bLHPNPDCHLA)
		{
			PCKJBOOBLFM oMHKNCEOJCI = list.get_Item(JFDBEBMJNEE);
			bLHPNPDCHLA.PKBKGFGNFBL(oMHKNCEOJCI);
		}
	}

	private void ECFKHFCHIDP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(260010));
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void GEGAOBODHOE()
	{
		List<INPNOHPAEKC> list = Singleton<MMDKDKCBNDC>.Instance.MIDICIBHNIH;
		for (int i = 0; i < list.Count; i++)
		{
			if (ILGGFPCLDGM.get_Item(i) != null)
			{
				ILGGFPCLDGM.get_Item(i).GEGAOBODHOE();
			}
		}
	}

	private void JODBHGDFDHP()
	{
		new List<uint>();
		List<PCKJBOOBLFM> list = Singleton<MMDKDKCBNDC>.Instance.ACHCCCDNPPM;
		if (list != null)
		{
			DHLBLPFBGEK.NDHGHLJMJKB = list.Count;
			JONMCMPPKML();
		}
	}

	private void CAHKFAEFHAB()
	{
		List<INPNOHPAEKC> list = Singleton<MMDKDKCBNDC>.Instance.MIDICIBHNIH;
		int count = ILGGFPCLDGM.Count;
		if (count < list.Count)
		{
			for (int i = 0; i < list.Count - count; i++)
			{
				NCOLLGIOMGE item = new NCOLLGIOMGE(Object.Instantiate(KCPDPDDLBBB.gameObject, MPNCOFNJBLE).transform);
				ILGGFPCLDGM.Add(item);
			}
		}
		if (ILGGFPCLDGM.Count > list.Count)
		{
			for (int j = list.Count; j < ILGGFPCLDGM.Count; j++)
			{
				ILGGFPCLDGM.get_Item(j).IIOABMACGMK.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			HOHOPBDLHME(list.get_Item(k), list.Count, ILGGFPCLDGM.get_Item(k));
		}
	}

	[CompilerGenerated]
	private void MMIHCGCBNJF(bool NBGPKFCBCMC)
	{
		_ = ((byte[])/*Error near IL_0002: Stack underflow*/)[(object)null];
		/*Error near IL_0002: Unknown opcode: 0xC4*/;
	}

	public FCOEJOLLIHD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = OJCCDAKGFGH;
		MHCKECCEIAH.DCCGIKDBLPO(NAOJFEMEPIJ).onClick = HGLLOKCPLEN;
	}

	private void OJCCDAKGFGH(GameObject PJIBLJBPEAO)
	{
		uint iHCHOJFOAAJ = Singleton<MMDKDKCBNDC>.Instance.CCPKBKBPCHN();
		Singleton<MMDKDKCBNDC>.Instance.CBKAFMJMDBI(iHCHOJFOAAJ, checked((int ret) =>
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

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41001u, ECFKHFCHIDP);
		Singleton<MessageSystemEx>.Instance.AddListener(6005u, IAONOAHJMAL);
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, IAONOAHJMAL);
		Singleton<MessageSystemEx>.Instance.AddListener(41002u, CPMGMGCIDMA);
		Singleton<MessageSystemEx>.Instance.AddListener(6008u, IIJNABFLMEH);
	}

	private void HOHOPBDLHME(INPNOHPAEKC DMLAAAJAFLL, int PCFCHJHMJOA, NCOLLGIOMGE GLDNHPMNLLD)
	{
		GameObject gameObject = GLDNHPMNLLD.IIOABMACGMK.gameObject;
		gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		float num = -200f;
		float num2 = FGCMPAFPBJP / 2f + 200f;
		gameObject.transform.localPosition = new Vector3(num + num2 * (((float)DMLAAAJAFLL.IHCHOJFOAAJ - 1f) / (float)(PCFCHJHMJOA - 1)), gameObject.transform.localPosition.y, 0f);
		GLDNHPMNLLD.PKBKGFGNFBL(DMLAAAJAFLL);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(41001u, ECFKHFCHIDP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6005u, IAONOAHJMAL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, IAONOAHJMAL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41002u, CPMGMGCIDMA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6008u, IIJNABFLMEH);
		if (DAJCDMAMFBD != null)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
			DAJCDMAMFBD = null;
		}
		foreach (BLHPNPDCHLA value in DHNEKNHCKBL.Values)
		{
			value.MHEEICBDOEE();
		}
		DHNEKNHCKBL.Clear();
		for (int i = 0; i < ILGGFPCLDGM.Count; i++)
		{
			ILGGFPCLDGM.get_Item(i).MHEEICBDOEE();
		}
		ILGGFPCLDGM.Clear();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void CPMGMGCIDMA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			DAJCDMAMFBD = null;
			GEGAOBODHOE();
			LKGPCNMGELL();
		});
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		JONMCMPPKML();
	}

	private void LKGPCNMGELL()
	{
		uint num = Singleton<MMDKDKCBNDC>.Instance.CCPKBKBPCHN();
		Singleton<MMDKDKCBNDC>.Instance.PENEELOKGPC();
		if (num != 0)
		{
			INPNOHPAEKC dataById = LKPKEOCIFAI.GGENKCCFJAH.GetDataById(num);
			bool flag = Singleton<MMDKDKCBNDC>.Instance.MJLABAKPLKC();
			PJGLGMKFLAN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(470006), dataById.IGIJMHFIDOM);
			if (flag)
			{
				MDJMMBLOMJP.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				ENMINDNPMPG.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				BIADDINIJDP.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				MHIFIAKPLMI.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			}
			else
			{
				MDJMMBLOMJP.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				ENMINDNPMPG.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				BIADDINIJDP.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				MHIFIAKPLMI.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			}
		}
	}
}
