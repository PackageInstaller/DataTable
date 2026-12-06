using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PKPAMKKBCEK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint LNELHJPOFHG;

	private long ODAHENDGBND;

	private int ABKJNAPPGOC;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private Dictionary<int, BLHPNPDCHLA> DHNEKNHCKBL = new Dictionary<int, BLHPNPDCHLA>();

	private List<NCOLLGIOMGE> ILGGFPCLDGM = new List<NCOLLGIOMGE>();

	private float FGCMPAFPBJP;

	private float GKGLHJINMNI = 200f;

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

	private void CPMGMGCIDMA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			DAJCDMAMFBD = null;
			GEGAOBODHOE();
			LKGPCNMGELL();
		});
	}

	[CompilerGenerated]
	private void MMIHCGCBNJF(bool NBGPKFCBCMC)
	{
		_ = ((byte[])/*Error near IL_0002: Stack underflow*/)[(object)null];
		/*Error near IL_0002: Unknown opcode: 0xC4*/;
	}

	private void HGLLOKCPLEN(GameObject PJIBLJBPEAO)
	{
		KCPJHJLMNHF dataById = LKPKEOCIFAI.GOLKNMDLNKE.GetDataById(Singleton<MMDKDKCBNDC>.Instance.HADLJHNHFNC);
		if (dataById != null)
		{
			uint num = dataById.CJFGFGCJCJK;
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(num);
			if (oIJFLKHENML.PAPJDGEPNMB == 10)
			{
				List<int> aAKOKEIHKDG = new List<int>
				{
					(int)num,
					4,
					1001
				};
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
			}
			else
			{
				uint num2 = uint.Parse(oIJFLKHENML.DPPENLJMBCA);
				uint gLMHFKJLMDP = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num2).AFALBEJNOGK;
				IBJCENFDKEK.PGPCBGKGDNP jKDLNFGCMHA = new IBJCENFDKEK.PGPCBGKGDNP
				{
					GLMHFKJLMDP = gLMHFKJLMDP,
					NKDDOIAODFF = PJOKPBJCEIJ.IBHEFAGGOHF.UIClothesPreview,
					OPKMALFJPLH = num2
				};
				FGOOMGOBHMK oGPFOJIEJMD = new FGOOMGOBHMK(gLMHFKJLMDP, num2, jKDLNFGCMHA);
				Singleton<IHNCCNCGBBM>.Instance.KKGLEBGLMLO(OPAIOHOAACK.Barrack, oGPFOJIEJMD);
			}
		}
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
		GKGLHJINMNI = AMFPGGLMNAH.rectTransform.parent.GetComponent<RectTransform>().rect.width;
		List<INPNOHPAEKC> list2 = Singleton<MMDKDKCBNDC>.Instance.MIDICIBHNIH;
		CAHKFAEFHAB(list2);
		if (list2.Count == 0)
		{
			return;
		}
		GEGAOBODHOE();
		LKGPCNMGELL();
		if (ABKJNAPPGOC >= list2.get_Item(list2.Count - 1).KCEHAJMGDJI)
		{
			HPCKLOCNBFE.FillAmount = 1f;
			return;
		}
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		dictionary.Add(0, 0f);
		dictionary.Add(1, GKGLHJINMNI / FGCMPAFPBJP);
		float num = ((list2.Count > 1) ? ((1f - dictionary.get_Item(1)) / (float)(list2.Count - 1)) : 0f);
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

	private void IIJNABFLMEH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JODBHGDFDHP();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		FCOEJOLLIHD.LMADPDHOJNM lMADPDHOJNM = MMCIMBBDCPD.CEGOMBCLFEM as FCOEJOLLIHD.LMADPDHOJNM;
		LNELHJPOFHG = lMADPDHOJNM.COPHNIIMEGK;
		ODAHENDGBND = lMADPDHOJNM.ONICPOLHFEP;
		CABFAEFNFJI();
		EAIELJDFLDI();
		PEFEECLIDJG();
		DHLBLPFBGEK.FNDPOPNPFMI = IMEGMNLEKDE;
		DHLBLPFBGEK.PLPAJEHLGFB = IBKHNIKNMJB;
		LayoutRebuilder.ForceRebuildLayoutImmediate(JJCGIKMOGBP);
		FGCMPAFPBJP = GOEHNPCKHMD.rect.width;
		DFCLAJHAKPH();
	}

	private void LKGPCNMGELL()
	{
		uint num = Singleton<MMDKDKCBNDC>.Instance.CCPKBKBPCHN();
		Singleton<MMDKDKCBNDC>.Instance.PENEELOKGPC();
		if (num != 0)
		{
			INPNOHPAEKC dataById = LKPKEOCIFAI.GGENKCCFJAH.GetDataById(num);
			bool flag = Singleton<MMDKDKCBNDC>.Instance.MJLABAKPLKC();
			PJGLGMKFLAN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(470020), dataById.IGIJMHFIDOM);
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

	private void ECFKHFCHIDP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(260010));
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public PKPAMKKBCEK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	private void IMEGMNLEKDE(LoopGridViewItem FDMMKGKDJHI)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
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

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		JONMCMPPKML();
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41001u, ECFKHFCHIDP);
		Singleton<MessageSystemEx>.Instance.AddListener(6005u, IAONOAHJMAL);
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, IAONOAHJMAL);
		Singleton<MessageSystemEx>.Instance.AddListener(41002u, CPMGMGCIDMA);
		Singleton<MessageSystemEx>.Instance.AddListener(6008u, IIJNABFLMEH);
	}

	private void CAHKFAEFHAB(List<INPNOHPAEKC> PACLIKDJLDF)
	{
		int count = ILGGFPCLDGM.Count;
		if (count < PACLIKDJLDF.Count)
		{
			for (int i = 0; i < PACLIKDJLDF.Count - count; i++)
			{
				NCOLLGIOMGE item = new NCOLLGIOMGE(Object.Instantiate(KCPDPDDLBBB.gameObject, MPNCOFNJBLE).transform);
				ILGGFPCLDGM.Add(item);
			}
		}
		KCPDPDDLBBB.gameObject.SetActive(value: false);
		if (ILGGFPCLDGM.Count > PACLIKDJLDF.Count)
		{
			for (int j = PACLIKDJLDF.Count; j < ILGGFPCLDGM.Count; j++)
			{
				ILGGFPCLDGM.get_Item(j).IIOABMACGMK.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			}
		}
		float num = ((PACLIKDJLDF.Count > 1) ? ((FGCMPAFPBJP - GKGLHJINMNI) / (float)(PACLIKDJLDF.Count - 1)) : 0f);
		for (int k = 0; k < PACLIKDJLDF.Count; k++)
		{
			NCOLLGIOMGE nCOLLGIOMGE = ILGGFPCLDGM.get_Item(k);
			nCOLLGIOMGE.IIOABMACGMK.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			nCOLLGIOMGE.IIOABMACGMK.transform.localPosition = new Vector3(GKGLHJINMNI - FGCMPAFPBJP * 0.5f + (float)k * num, nCOLLGIOMGE.IIOABMACGMK.transform.localPosition.y, 0f);
			nCOLLGIOMGE.PKBKGFGNFBL(PACLIKDJLDF.get_Item(k));
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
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

	[CompilerGenerated]
	private void BNOCOECMBGL(object BPHHALPPCME)
	{
		DAJCDMAMFBD = null;
		GEGAOBODHOE();
		LKGPCNMGELL();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		JODBHGDFDHP();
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
}
