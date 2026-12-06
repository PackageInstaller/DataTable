using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MIFBFDLPLFP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private static string JNJIIEIHKGC = "Activity/ChrGive/{0}/ChrGiveBg_{0}.prefab";

	private uint LNELHJPOFHG;

	private long ODAHENDGBND;

	private int ABKJNAPPGOC;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private Dictionary<int, BLHPNPDCHLA> DHNEKNHCKBL = new Dictionary<int, BLHPNPDCHLA>();

	private List<NCOLLGIOMGE> ILGGFPCLDGM = new List<NCOLLGIOMGE>();

	private float FGCMPAFPBJP;

	private float GKGLHJINMNI = 200f;

	private GameObject MFNDEJIHDDI;

	private Animator GPINKAOGEFB;

	private KCPJHJLMNHF EAIBFEPHGNG;

	private RepeatedField<uint> AGKFNBGEHBJ;

	private TweenerCore<float, float, FloatOptions> KCKJPMIGIFL;

	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private static readonly int FLPJGEBEKOJ = Animator.StringToHash("change");

	private LuaBindingNew EBPOFLJGDIC;

	private Text AMFPGGLMNAH;

	private Text PJGLGMKFLAN;

	private Text DCLHIBHKHKB;

	private GFButton NAOJFEMEPIJ;

	private Button GDAFPBPJKPG;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HLCPHHNFPDO;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController DHLBLPFBGEK;

	private UICountdown AEAEMNGPIFA;

	private SmoothMask HPCKLOCNBFE;

	private RectTransform KCPDPDDLBBB;

	private RectTransform MPNCOFNJBLE;

	private RectTransform GOEHNPCKHMD;

	private RectTransform JJCGIKMOGBP;

	private RectTransform MPMAHPLIGFB;

	private RectTransform ENMINDNPMPG;

	private RectTransform BIADDINIJDP;

	private RectTransform MHIFIAKPLMI;

	private RectTransform EDOGGLLBNCF;

	private Text KBOMLNAKKAE;

	private Text EABBMBCPHCK;

	private RectTransform ICFOGKGLKPA;

	private Image GBFOHBFDIOM;

	private Image GMAJHGAKANP;

	private Image DFPALKFMADL;

	private Image HOCEKCCHEGA;

	private Image NEBLCPIPIOA;

	private Image MNLDHFIJELO;

	private Image GELGDKNKMBI;

	private Image BFCJILNKFDC;

	private Text PKLOCPCPDFD;

	private Animator MDLLMPNNNEL;

	private Text HBDGPAMNMLH;

	private void CEIGDKLHHHM(string FMFEGLDFNON)
	{
		GBFOHBFDIOM.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Sprites/Activity/ChrGive/" + FMFEGLDFNON, "Img_ChrGivePanel_TitleDeco");
		GMAJHGAKANP.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Sprites/Activity/ChrGive/" + FMFEGLDFNON, "Img_ChrGivePanel_ProgressBg");
		DFPALKFMADL.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Sprites/Activity/ChrGive/" + FMFEGLDFNON, "Img_ChrGivePanel_Progress");
		NEBLCPIPIOA.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Sprites/Activity/ChrGive/" + FMFEGLDFNON, "Img_ChrGivePanel_ProgressDot2");
		MNLDHFIJELO.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Sprites/Activity/ChrGive/" + FMFEGLDFNON, "Img_ChrGivePanel_ProgressDot1");
		GELGDKNKMBI.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Sprites/Activity/ChrGive/" + FMFEGLDFNON, "Img_ChrGivePanel_NameBg");
		BFCJILNKFDC.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Sprites/Activity/ChrGive/" + FMFEGLDFNON, "Img_ChrGivePanel_QuestDeco");
	}

	private void JODBHGDFDHP()
	{
		new List<uint>();
		List<PCKJBOOBLFM> list = Singleton<MMDKDKCBNDC>.Instance.ACHCCCDNPPM;
		if (list != null)
		{
			DHLBLPFBGEK.NDHGHLJMJKB = list.Count;
			JJJALMAKBKK();
		}
	}

	private void ABKGGGFNJMI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(EAIBFEPHGNG.CJFGFGCJCJK);
		NAOJFEMEPIJ.KJKHOEOBEPE(oIJFLKHENML.PAPJDGEPNMB == 10 || oIJFLKHENML.PAPJDGEPNMB == 13);
		MHCKECCEIAH.DCCGIKDBLPO(NAOJFEMEPIJ).onClick = HGLLOKCPLEN;
	}

	private void DFCLAJHAKPH()
	{
		string text = LCMKCEJGABD(3);
		if (!string.IsNullOrEmpty(text))
		{
			AEAEMNGPIFA.GJLDJFJBMNM(text);
		}
		AEAEMNGPIFA.GMBABDPHHIL(ODAHENDGBND);
		AEAEMNGPIFA.LANABCFKEAD((bool NBGPKFCBCMC) =>
		{
			_ = ((byte[])/*Error near IL_0002: Stack underflow*/)[(object)null];
			/*Error near IL_0002: Unknown opcode: 0xC4*/;
		});
		JODBHGDFDHP();
	}

	private string LCMKCEJGABD(int JFDBEBMJNEE)
	{
		if (EAIBFEPHGNG != null)
		{
			if (AGKFNBGEHBJ == null)
			{
				AGKFNBGEHBJ = LKPKEOCIFAI.DJMAMIBPPCI.GetDataById(EAIBFEPHGNG.DAJEJNAGDLM).BJHIGAPDGBP;
			}
			if (JFDBEBMJNEE > 0 && JFDBEBMJNEE <= AGKFNBGEHBJ.Count)
			{
				return LKPKEOCIFAI.EGACLIHFKDP.GetDataById(AGKFNBGEHBJ[JFDBEBMJNEE - 1]).NHIJNFCHPLL.EFBNCCHMFCE;
			}
		}
		return string.Empty;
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(41001u, ECFKHFCHIDP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6005u, IAONOAHJMAL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, IAONOAHJMAL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, BEELJPFHPGB);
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
		if (MFNDEJIHDDI != null)
		{
			Object.Destroy(MFNDEJIHDDI);
			MFNDEJIHDDI = null;
			GPINKAOGEFB = null;
		}
		IBGBGJFEIPH();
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		if (MFNDEJIHDDI != null)
		{
			GPINKAOGEFB.SetBool(EKPALGJNNIE, value: false);
			GPINKAOGEFB.SetBool(JFDGPGHLCKL, value: true);
		}
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41001u, ECFKHFCHIDP);
		Singleton<MessageSystemEx>.Instance.AddListener(6005u, IAONOAHJMAL);
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, IAONOAHJMAL);
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, BEELJPFHPGB);
		Singleton<MessageSystemEx>.Instance.AddListener(41002u, CPMGMGCIDMA);
		Singleton<MessageSystemEx>.Instance.AddListener(6008u, IIJNABFLMEH);
	}

	private void JONMCMPPKML(bool AHGHDAOFKAE = false)
	{
		int num = Singleton<MMDKDKCBNDC>.Instance.PENEELOKGPC();
		if (num == ABKJNAPPGOC)
		{
			AHGHDAOFKAE = false;
		}
		ABKJNAPPGOC = num;
		AMFPGGLMNAH.text = PKLOCPCPDFD.text;
		PKLOCPCPDFD.text = string.Format(LCMKCEJGABD(6), ABKJNAPPGOC);
		if (AHGHDAOFKAE)
		{
			MDLLMPNNNEL.SetTrigger(FLPJGEBEKOJ);
		}
		GKGLHJINMNI = ICFOGKGLKPA.rect.width;
		List<INPNOHPAEKC> list = Singleton<MMDKDKCBNDC>.Instance.MIDICIBHNIH;
		CAHKFAEFHAB(list);
		if (list.Count == 0)
		{
			return;
		}
		GEGAOBODHOE();
		LKGPCNMGELL();
		if (ABKJNAPPGOC >= list.get_Item(list.Count - 1).KCEHAJMGDJI)
		{
			AADLLOJLMIH(1f, AHGHDAOFKAE ? 1 : 0);
			return;
		}
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		dictionary.Add(0, 0f);
		dictionary.Add(1, GKGLHJINMNI / FGCMPAFPBJP);
		float num2 = ((list.Count > 1) ? ((1f - dictionary.get_Item(1)) / (float)(list.Count - 1)) : 0f);
		for (int i = 2; i <= list.Count; i++)
		{
			dictionary.Add(i, dictionary.get_Item(1) + (float)(i - 1) * num2);
		}
		int num3 = 0;
		for (int j = 0; j < list.Count; j++)
		{
			if (ABKJNAPPGOC > list.get_Item(j).IGIJMHFIDOM)
			{
				num3 = (int)list.get_Item(j).IGIJMHFIDOM;
				continue;
			}
			float iMBDBDFDNLH = dictionary.get_Item(j) + ((float)ABKJNAPPGOC - (float)num3) / (float)(list.get_Item(j).IGIJMHFIDOM - num3) * (dictionary.get_Item(j + 1) - dictionary.get_Item(j));
			AADLLOJLMIH(iMBDBDFDNLH, AHGHDAOFKAE ? 1 : 0);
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

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void IIJNABFLMEH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JODBHGDFDHP();
	}

	[CompilerGenerated]
	private void HBFMJPMILGN(float NECKPKCEBJM)
	{
		HPCKLOCNBFE.FillAmount = NECKPKCEBJM;
	}

	private void AADLLOJLMIH(float IMBDBDFDNLH, float LMPKNNDBFFF = 0f)
	{
		IBGBGJFEIPH();
		if (LMPKNNDBFFF <= 0f)
		{
			HPCKLOCNBFE.FillAmount = IMBDBDFDNLH;
			return;
		}
		KCKJPMIGIFL = DOTween.To(() => HPCKLOCNBFE.FillAmount, (float NECKPKCEBJM) =>
		{
			HPCKLOCNBFE.FillAmount = NECKPKCEBJM;
		}, IMBDBDFDNLH, 1f);
	}

	private void LKGPCNMGELL()
	{
		uint num = Singleton<MMDKDKCBNDC>.Instance.CCPKBKBPCHN();
		if (num != 0)
		{
			INPNOHPAEKC dataById = LKPKEOCIFAI.GGENKCCFJAH.GetDataById(num);
			bool flag = Singleton<MMDKDKCBNDC>.Instance.MJLABAKPLKC();
			PJGLGMKFLAN.text = string.Format(LCMKCEJGABD(7), dataById.IGIJMHFIDOM);
			if (flag)
			{
				ENMINDNPMPG.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				BIADDINIJDP.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				MHIFIAKPLMI.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			}
			else
			{
				ENMINDNPMPG.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				BIADDINIJDP.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				MHIFIAKPLMI.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			}
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void BMKGJNHJKBJ(object BPHHALPPCME)
	{
		DAJCDMAMFBD = null;
		GEGAOBODHOE();
		LKGPCNMGELL();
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		FCOEJOLLIHD.LMADPDHOJNM lMADPDHOJNM = MMCIMBBDCPD.CEGOMBCLFEM as FCOEJOLLIHD.LMADPDHOJNM;
		LNELHJPOFHG = lMADPDHOJNM.COPHNIIMEGK;
		ODAHENDGBND = lMADPDHOJNM.ONICPOLHFEP;
		CABFAEFNFJI();
		EAIBFEPHGNG = LKPKEOCIFAI.GOLKNMDLNKE.GetDataById(Singleton<MMDKDKCBNDC>.Instance.HADLJHNHFNC);
		ABKGGGFNJMI();
		PEFEECLIDJG();
		DHLBLPFBGEK.FNDPOPNPFMI = IMEGMNLEKDE;
		DHLBLPFBGEK.PLPAJEHLGFB = IBKHNIKNMJB;
		LayoutRebuilder.ForceRebuildLayoutImmediate(JJCGIKMOGBP);
		LayoutRebuilder.ForceRebuildLayoutImmediate(ICFOGKGLKPA);
		FGCMPAFPBJP = GOEHNPCKHMD.rect.width;
		if (EAIBFEPHGNG != null)
		{
			string text = string.Format(JNJIIEIHKGC, EAIBFEPHGNG.DHFDLIIJLKP);
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(text, MOAEJIFDJCF: false);
			if (gameObject != null)
			{
				if (EDOGGLLBNCF.childCount > 0)
				{
					LHNGKALMHLN.FEGOPPKBHKH(EDOGGLLBNCF);
				}
				MFNDEJIHDDI = Object.Instantiate(gameObject, EDOGGLLBNCF, worldPositionStays: false);
				GPINKAOGEFB = MFNDEJIHDDI.transform.GetComponent<Animator>();
			}
			else
			{
				Debug.LogError($"背景预制体找不到， ActivityId:{LNELHJPOFHG}， 路径GRP_BG_PATH：{text}");
			}
			KBOMLNAKKAE.text = LCMKCEJGABD(1);
			EABBMBCPHCK.text = LCMKCEJGABD(5);
			DCLHIBHKHKB.text = LCMKCEJGABD(8);
			CPCHHGOFGPK.IMGOILCMHMB(EAIBFEPHGNG.KBACEINNKIC, GDAFPBPJKPG.transform);
			CPCHHGOFGPK.IMGOILCMHMB(EAIBFEPHGNG.KBACEINNKIC, MKFMPMFFOLA.transform);
			CEIGDKLHHHM(EAIBFEPHGNG.BCOCAKLHABK);
		}
		DFCLAJHAKPH();
	}

	private void JJJALMAKBKK()
	{
		OIEMOMDIECJ();
		JONMCMPPKML();
	}

	private void OIEMOMDIECJ()
	{
		List<PCKJBOOBLFM> list = Singleton<MMDKDKCBNDC>.Instance.ACHCCCDNPPM;
		if (list == null)
		{
			return;
		}
		list.Sort((PCKJBOOBLFM a, PCKJBOOBLFM b) =>
		{
			int num = Singleton<MMDKDKCBNDC>.Instance.MHGFFEGFPMA(a.IHCHOJFOAAJ);
			int num2 = Singleton<MMDKDKCBNDC>.Instance.MHGFFEGFPMA(b.IHCHOJFOAAJ);
			if (num == num2)
			{
				return (int)(a.IHCHOJFOAAJ - b.IHCHOJFOAAJ);
			}
			return (num2 != 2 && num != 1) ? 1 : (-1);
		});
		DHLBLPFBGEK.OOBMAFNFHCM();
	}

	private void IAONOAHJMAL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<MMDKDKCBNDC>.Instance.LPMJBJNIIGE();
		Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		OIEMOMDIECJ();
	}

	[CompilerGenerated]
	private float DINHIABHKOC()
	{
		return HPCKLOCNBFE.FillAmount;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		JJJALMAKBKK();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		if (MFNDEJIHDDI != null)
		{
			GPINKAOGEFB.SetBool(JFDGPGHLCKL, value: false);
			GPINKAOGEFB.SetBool(EKPALGJNNIE, value: true);
		}
		JODBHGDFDHP();
	}

	private void IMEGMNLEKDE(LoopGridViewItem FDMMKGKDJHI)
	{
		BLHPNPDCHLA bLHPNPDCHLA = new BLHPNPDCHLA(FDMMKGKDJHI.transform);
		if (EAIBFEPHGNG != null)
		{
			bLHPNPDCHLA.JIFODDGFOKN(EAIBFEPHGNG.BCOCAKLHABK);
		}
		FDMMKGKDJHI.DMLAAAJAFLL = bLHPNPDCHLA;
	}

	private void HGLLOKCPLEN(GameObject PJIBLJBPEAO)
	{
		if (EAIBFEPHGNG != null)
		{
			uint num = EAIBFEPHGNG.CJFGFGCJCJK;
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

	private void IBGBGJFEIPH()
	{
		if (KCKJPMIGIFL != null && !KCKJPMIGIFL.IsComplete())
		{
			KCKJPMIGIFL.Kill();
			KCKJPMIGIFL = null;
		}
	}

	public MIFBFDLPLFP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	[CompilerGenerated]
	private void FKEFPENKPBI(bool NBGPKFCBCMC)
	{
		_ = ((byte[])/*Error near IL_0002: Stack underflow*/)[(object)null];
		/*Error near IL_0002: Unknown opcode: 0xC4*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		PJGLGMKFLAN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpIntegral");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		NAOJFEMEPIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Preview");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HLCPHHNFPDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_1");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		DHLBLPFBGEK = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mTrans_TaskList");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		HPCKLOCNBFE = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mImage_ProgressBar");
		KCPDPDDLBBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mRewardItem");
		MPNCOFNJBLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StepRewards");
		GOEHNPCKHMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mRectTrans_GrpRewardList");
		JJCGIKMOGBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBottom");
		MPMAHPLIGFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Preview");
		ENMINDNPMPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpState");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		MHIFIAKPLMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReceive");
		EDOGGLLBNCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBg");
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
		EABBMBCPHCK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemName");
		ICFOGKGLKPA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpQuest");
		GBFOHBFDIOM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Deco");
		GMAJHGAKANP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBg");
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar");
		HOCEKCCHEGA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GrpOpenFrame");
		NEBLCPIPIOA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GrpComplete");
		MNLDHFIJELO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GrpNone");
		GELGDKNKMBI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GrpStateBg");
		BFCJILNKFDC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QuestDecoL");
		PKLOCPCPDFD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ProgressValueTarget");
		MDLLMPNNNEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_ProgressValueText");
		HBDGPAMNMLH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Received");
	}

	private void BEELJPFHPGB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<MMDKDKCBNDC>.Instance.LPMJBJNIIGE();
		JONMCMPPKML(AHGHDAOFKAE: true);
	}
}
