using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PFPNIOLHBFH
{
	private uint CFFBHJNBPHF;

	private long DCAPNIDPBNK;

	private int KGBACMHMHDJ;

	private string JFOPEBIACPC;

	private uint EFOKMEKOLEM;

	private MKKFBLBNOOI LDCPNIMIOBP;

	private EBMBMFNADHC AGJGCDIDOIH;

	private bool CJJBJDJGHKA;

	private bool HEAPJCDEBIM;

	private string EHNHGNJECHP;

	private long ALFIADBAAEF;

	private string ENLGFDPGIIN;

	private uint DGINFJHPAMN;

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text PGNJGOFEKHH;

	private Text CACFOENHGOB;

	private Text NNLCONHENIE;

	private Text DMEDKHFICPF;

	private Text ONPPPBLBHAA;

	private Text CFLONPHMAKL;

	private GFButton FFMKONOGMHJ;

	private GFButton NLALDHGMEFJ;

	private RectTransform HDNOCBKKKCH;

	private RectTransform DLKGNKNFGEA;

	private RectTransform NABPEJGNHFA;

	private RectTransform MKHFPHFIEML;

	private Image DEHMAFFINHG;

	private RectTransform CPGCFLLBDBD;

	private Image MFHHKJBENNP;

	private Image KFLMEJFKILG;

	private Image FOBCCEGPHCE;

	private RectTransform GKDDENBLEGI;

	private RectTransform BDMILOKAAGE;

	private RectTransform AHNFHPELALJ;

	private RectTransform IOJGGDMPOND;

	private RectTransform HOIHCDAKOMG;

	private RectTransform DNCAIMHIPBK;

	private Image KNGEOLAIADA;

	private Image JOICMMBMLNG;

	private Image DKBABCCCKCB;

	private Text CPBEBCNFMED;

	private Text JEJNAEKOBMA;

	private Animator KNLOEPNJDIK;

	private Animator BKKIDEBFIJI;

	private void IDCHMNHMOIB()
	{
		if (AGJGCDIDOIH == EBMBMFNADHC.Locked)
		{
			Debug.LogError("UIBtn_ControlFightChapterItem.OnClickBtnScoresQuest() Should not be called when_state == ControlFightChapterItemState.Locked");
			return;
		}
		PDKLGOFHEIJ lCHDHKPOFMB = new PDKLGOFHEIJ(LDCPNIMIOBP);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlFightScoresQuestDialog, lCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.SendMessage(GHJFOOCMCDJ.ChapterPanelClosed, this, null);
	}

	public void MHEEICBDOEE()
	{
		if (!IIOABMACGMK.EJPJFEAICKE())
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private string EBMCDBOKCLI(long LMPKNNDBFFF)
	{
		_ = 1;
		/*Error near IL_0001: Unknown opcode: 0xC4*/;
	}

	public void GPAHFGCPCKK(Color HIOPHNPGFIM)
	{
		Color color = new Color(HIOPHNPGFIM.r, HIOPHNPGFIM.g, HIOPHNPGFIM.b, 1f);
		MFHHKJBENNP.color = color;
		KFLMEJFKILG.color = color;
		JOICMMBMLNG.color = color;
		DKBABCCCKCB.color = color;
		PGNJGOFEKHH.color = color;
		CACFOENHGOB.color = color;
		CPBEBCNFMED.color = color;
		JEJNAEKOBMA.color = color;
	}

	public void AGBIEHDPONB(GEBJCEIANIH BLBAOLKJKLI)
	{
		CFFBHJNBPHF = BLBAOLKJKLI.IAKANFPNIBJ;
		DCAPNIDPBNK = BLBAOLKJKLI.OLFFCCHBKAN;
		LDCPNIMIOBP = LKPKEOCIFAI.MGNLJAPJEDH.GetDataById(CFFBHJNBPHF);
		if (LDCPNIMIOBP.GHNANCLMLEJ.Count > 0)
		{
			KGBACMHMHDJ = (int)LDCPNIMIOBP.GHNANCLMLEJ.First().Key;
			JFOPEBIACPC = LKPKEOCIFAI.MGNLJAPJEDH.GetDataById(KGBACMHMHDJ).MOLMKCBPIAH.EFBNCCHMFCE;
			EFOKMEKOLEM = LDCPNIMIOBP.GHNANCLMLEJ.First().Value;
		}
		else
		{
			KGBACMHMHDJ = -1;
			JFOPEBIACPC = "";
			EFOKMEKOLEM = 0u;
		}
		if (LDCPNIMIOBP.NLCEOGLCJCH == 1)
		{
			if (LDCPNIMIOBP.IILPPJKCLIO == 4)
			{
				BDMILOKAAGE.gameObject.SetActive(value: true);
				AHNFHPELALJ.gameObject.SetActive(value: false);
				IOJGGDMPOND.gameObject.SetActive(value: false);
				HOIHCDAKOMG.gameObject.SetActive(value: false);
				DNCAIMHIPBK.gameObject.SetActive(value: false);
			}
			else if (LDCPNIMIOBP.IILPPJKCLIO == 5)
			{
				BDMILOKAAGE.gameObject.SetActive(value: false);
				AHNFHPELALJ.gameObject.SetActive(value: true);
				IOJGGDMPOND.gameObject.SetActive(value: false);
				HOIHCDAKOMG.gameObject.SetActive(value: false);
				DNCAIMHIPBK.gameObject.SetActive(value: false);
			}
			else if (LDCPNIMIOBP.IILPPJKCLIO == 6)
			{
				BDMILOKAAGE.gameObject.SetActive(value: false);
				AHNFHPELALJ.gameObject.SetActive(value: false);
				IOJGGDMPOND.gameObject.SetActive(value: true);
				HOIHCDAKOMG.gameObject.SetActive(value: false);
				DNCAIMHIPBK.gameObject.SetActive(value: false);
			}
			else if (LDCPNIMIOBP.IILPPJKCLIO == 7)
			{
				BDMILOKAAGE.gameObject.SetActive(value: false);
				AHNFHPELALJ.gameObject.SetActive(value: false);
				IOJGGDMPOND.gameObject.SetActive(value: false);
				HOIHCDAKOMG.gameObject.SetActive(value: true);
				DNCAIMHIPBK.gameObject.SetActive(value: false);
			}
			else
			{
				BDMILOKAAGE.gameObject.SetActive(value: false);
				AHNFHPELALJ.gameObject.SetActive(value: false);
				IOJGGDMPOND.gameObject.SetActive(value: false);
				HOIHCDAKOMG.gameObject.SetActive(value: false);
				DNCAIMHIPBK.gameObject.SetActive(value: false);
			}
		}
		else if (LDCPNIMIOBP.NLCEOGLCJCH == 2)
		{
			BDMILOKAAGE.gameObject.SetActive(value: false);
			AHNFHPELALJ.gameObject.SetActive(value: false);
			IOJGGDMPOND.gameObject.SetActive(value: false);
			HOIHCDAKOMG.gameObject.SetActive(value: false);
			DNCAIMHIPBK.gameObject.SetActive(value: true);
		}
		else
		{
			Debug.LogError($"Invalid _indexData.Type:{LDCPNIMIOBP.NLCEOGLCJCH} in UIBtn_ControlFightChapterItem.SetItemData()");
		}
		FOBCCEGPHCE.sprite = APCFNMEIDEM.DJPIJMGCPPB("ControlFight", LDCPNIMIOBP.PHDALECIGMP);
		GPAHFGCPCKK(Singleton<JMFPODHBGBC>.Instance.PDFDAHJJABG(CFFBHJNBPHF));
		OOBMAFNFHCM(null);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		NNLCONHENIE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UnlockNum1");
		DMEDKHFICPF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UnlockNum2");
		ONPPPBLBHAA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LockTime");
		CFLONPHMAKL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LockScore");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		NLALDHGMEFJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ScoresReward");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		NABPEJGNHFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unlock");
		MKHFPHFIEML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnlockLimit");
		DEHMAFFINHG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Lock");
		CPGCFLLBDBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTime");
		MFHHKJBENNP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line1");
		KFLMEJFKILG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line2");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		BDMILOKAAGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrow3");
		AHNFHPELALJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrow4");
		IOJGGDMPOND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrow5");
		HOIHCDAKOMG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrow6");
		DNCAIMHIPBK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrowLimit");
		KNGEOLAIADA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num");
		JOICMMBMLNG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Glow1");
		DKBABCCCKCB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Glow2");
		CPBEBCNFMED = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumGlow1");
		JEJNAEKOBMA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumGlow2");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		BKKIDEBFIJI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ScoresReward");
	}

	[CompilerGenerated]
	private void PPCFKKJHANF(GameObject PJIBLJBPEAO)
	{
		IDCHMNHMOIB();
	}

	private void OPAAEJKIKKJ()
	{
		if (AGJGCDIDOIH == EBMBMFNADHC.Locked)
		{
			PDOCNHDPILG.DLPJCGHFIBL(CJJBJDJGHKA ? EHNHGNJECHP : ENLGFDPGIIN);
		}
		else if (LDCPNIMIOBP.NLCEOGLCJCH == 1)
		{
			FJLKKKFKGOO lCHDHKPOFMB = new FJLKKKFKGOO(LDCPNIMIOBP, DCAPNIDPBNK);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlFightBattleDialog, lCHDHKPOFMB);
			Singleton<MessageSystemEx>.Instance.SendMessage(GHJFOOCMCDJ.ChapterPanelClosed, this, null);
		}
		else if (LDCPNIMIOBP.NLCEOGLCJCH == 2)
		{
			MJAMCFAOMLH lCHDHKPOFMB2 = new MJAMCFAOMLH(LDCPNIMIOBP);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlFightInfiniteBattleDialog, lCHDHKPOFMB2);
			Singleton<MessageSystemEx>.Instance.SendMessage(GHJFOOCMCDJ.ChapterPanelClosed, this, null);
		}
		else
		{
			Debug.LogError($"Invalid _indexData.Type:{LDCPNIMIOBP.NLCEOGLCJCH} in UIBtn_ControlFightChapterItem.OnClickBtnBattle()");
		}
	}

	public void EHMDJBPDNHP(string ADFAFGDMBLM)
	{
		KNLOEPNJDIK.ResetTrigger(ADFAFGDMBLM);
		if (ADFAFGDMBLM == "FadeIn")
		{
			BKKIDEBFIJI.ResetTrigger("FadeIn");
		}
		else if (ADFAFGDMBLM == "FadeOut")
		{
			BKKIDEBFIJI.ResetTrigger("FadeOut");
		}
	}

	private void OOBMAFNFHCM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AGJGCDIDOIH = EBMBMFNADHC.Invalid;
		CJJBJDJGHKA = false;
		if (KGBACMHMHDJ != -1 && Singleton<JMFPODHBGBC>.Instance.HPHPBOJMOCG((uint)KGBACMHMHDJ) < EFOKMEKOLEM)
		{
			AGJGCDIDOIH = EBMBMFNADHC.Locked;
			CJJBJDJGHKA = true;
		}
		ALFIADBAAEF = DCAPNIDPBNK + 86400 * LDCPNIMIOBP.OLFFCCHBKAN - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (ALFIADBAAEF > 0)
		{
			AGJGCDIDOIH = EBMBMFNADHC.Locked;
			HEAPJCDEBIM = true;
		}
		else
		{
			HEAPJCDEBIM = false;
		}
		if (AGJGCDIDOIH != EBMBMFNADHC.Locked)
		{
			if (Singleton<JMFPODHBGBC>.Instance.AFHDNEHHEBE(CFFBHJNBPHF))
			{
				AGJGCDIDOIH = EBMBMFNADHC.NeedGetReward;
			}
			else if (Singleton<JMFPODHBGBC>.Instance.EFJGGLONHIE(CFFBHJNBPHF))
			{
				AGJGCDIDOIH = EBMBMFNADHC.HasGotReward;
			}
			else
			{
				AGJGCDIDOIH = EBMBMFNADHC.NotThrough;
			}
		}
		if (AGJGCDIDOIH == EBMBMFNADHC.Locked)
		{
			NABPEJGNHFA.gameObject.SetActive(value: false);
			MKHFPHFIEML.gameObject.SetActive(value: false);
			DLKGNKNFGEA.gameObject.SetActive(value: true);
			KNGEOLAIADA.gameObject.SetActive(value: false);
			DEHMAFFINHG.gameObject.SetActive(value: true);
			NLALDHGMEFJ.gameObject.SetActive(value: false);
			if (CJJBJDJGHKA)
			{
				EHNHGNJECHP = HOMJKCMHFCE.OEFJKLGKDEC(3300022, JFOPEBIACPC, EFOKMEKOLEM);
				CFLONPHMAKL.gameObject.SetActive(value: true);
				CFLONPHMAKL.text = EHNHGNJECHP;
			}
			else
			{
				CFLONPHMAKL.gameObject.SetActive(value: false);
			}
			if (HEAPJCDEBIM)
			{
				ENLGFDPGIIN = HOMJKCMHFCE.OEFJKLGKDEC(3300023, EBMCDBOKCLI(ALFIADBAAEF));
				CPGCFLLBDBD.gameObject.SetActive(value: true);
				ONPPPBLBHAA.text = ENLGFDPGIIN;
			}
			else
			{
				CPGCFLLBDBD.gameObject.SetActive(value: false);
			}
			KNLOEPNJDIK.SetBool("Unlock", value: false);
		}
		else if (AGJGCDIDOIH == EBMBMFNADHC.NotThrough)
		{
			if (LDCPNIMIOBP.NLCEOGLCJCH == 1)
			{
				NABPEJGNHFA.gameObject.SetActive(value: true);
				MKHFPHFIEML.gameObject.SetActive(value: false);
			}
			else if (LDCPNIMIOBP.NLCEOGLCJCH == 2)
			{
				NABPEJGNHFA.gameObject.SetActive(value: false);
				MKHFPHFIEML.gameObject.SetActive(value: true);
			}
			else
			{
				Debug.LogError($"Invalid _indexData.Type:{LDCPNIMIOBP.NLCEOGLCJCH} in UIBtn_ControlFightChapterItem.Refresh()");
			}
			DLKGNKNFGEA.gameObject.SetActive(value: false);
			KNGEOLAIADA.gameObject.SetActive(value: true);
			KNGEOLAIADA.sprite = APCFNMEIDEM.DJPIJMGCPPB("ControlFight", LDCPNIMIOBP.BPMPCJGFGAH);
			DEHMAFFINHG.gameObject.SetActive(value: false);
			NLALDHGMEFJ.gameObject.SetActive(value: true);
			HDNOCBKKKCH.gameObject.SetActive(value: false);
			GKDDENBLEGI.gameObject.SetActive(value: false);
			KNLOEPNJDIK.SetBool("Unlock", value: true);
		}
		else if (AGJGCDIDOIH == EBMBMFNADHC.NeedGetReward)
		{
			if (LDCPNIMIOBP.NLCEOGLCJCH == 1)
			{
				NABPEJGNHFA.gameObject.SetActive(value: true);
				MKHFPHFIEML.gameObject.SetActive(value: false);
			}
			else if (LDCPNIMIOBP.NLCEOGLCJCH == 2)
			{
				NABPEJGNHFA.gameObject.SetActive(value: false);
				MKHFPHFIEML.gameObject.SetActive(value: true);
			}
			else
			{
				Debug.LogError($"Invalid _indexData.Type:{LDCPNIMIOBP.NLCEOGLCJCH} in UIBtn_ControlFightChapterItem.Refresh()");
			}
			DLKGNKNFGEA.gameObject.SetActive(value: false);
			KNGEOLAIADA.gameObject.SetActive(value: true);
			KNGEOLAIADA.sprite = APCFNMEIDEM.DJPIJMGCPPB("ControlFight", LDCPNIMIOBP.BPMPCJGFGAH);
			DEHMAFFINHG.gameObject.SetActive(value: false);
			NLALDHGMEFJ.gameObject.SetActive(value: true);
			HDNOCBKKKCH.gameObject.SetActive(value: true);
			GKDDENBLEGI.gameObject.SetActive(value: false);
			KNLOEPNJDIK.SetBool("Unlock", value: true);
		}
		else if (AGJGCDIDOIH == EBMBMFNADHC.HasGotReward)
		{
			if (LDCPNIMIOBP.NLCEOGLCJCH == 1)
			{
				NABPEJGNHFA.gameObject.SetActive(value: true);
				MKHFPHFIEML.gameObject.SetActive(value: false);
			}
			else if (LDCPNIMIOBP.NLCEOGLCJCH == 2)
			{
				NABPEJGNHFA.gameObject.SetActive(value: false);
				MKHFPHFIEML.gameObject.SetActive(value: true);
			}
			else
			{
				Debug.LogError($"Invalid _indexData.Type:{LDCPNIMIOBP.NLCEOGLCJCH} in UIBtn_ControlFightChapterItem.Refresh()");
			}
			DLKGNKNFGEA.gameObject.SetActive(value: false);
			KNGEOLAIADA.gameObject.SetActive(value: true);
			KNGEOLAIADA.sprite = APCFNMEIDEM.DJPIJMGCPPB("ControlFight", LDCPNIMIOBP.BPMPCJGFGAH);
			DEHMAFFINHG.gameObject.SetActive(value: false);
			NLALDHGMEFJ.gameObject.SetActive(value: true);
			HDNOCBKKKCH.gameObject.SetActive(value: false);
			GKDDENBLEGI.gameObject.SetActive(value: true);
			KNLOEPNJDIK.SetBool("Unlock", value: true);
		}
		else
		{
			Debug.LogError($"Invalid _state:{AGJGCDIDOIH} in UIBtn_ControlFightChapterItem.Refresh()");
		}
		HPPHKKKPFKF hPPHKKKPFKF = Singleton<JMFPODHBGBC>.Instance.AFEFBLCNOHI(CFFBHJNBPHF);
		if (hPPHKKKPFKF != null)
		{
			DGINFJHPAMN = hPPHKKKPFKF.JNMBCMFDCOD;
		}
		NNLCONHENIE.text = ((DGINFJHPAMN == 0) ? "-" : DGINFJHPAMN.ToString());
		DMEDKHFICPF.text = (LDCPNIMIOBP.KPHNDBDKJAB + LDCPNIMIOBP.EJHLDJMMOCH).ToString();
	}

	[CompilerGenerated]
	private void OJHKJAOHPAJ(GameObject PJIBLJBPEAO)
	{
		OPAAEJKIKKJ();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void CIAEDPEJOJI(string ADFAFGDMBLM)
	{
		KNLOEPNJDIK.SetTrigger(ADFAFGDMBLM);
		if (ADFAFGDMBLM == "FadeIn")
		{
			BKKIDEBFIJI.SetTrigger("FadeIn");
		}
		else if (ADFAFGDMBLM == "FadeOut")
		{
			BKKIDEBFIJI.SetTrigger("FadeOut");
		}
	}

	public PFPNIOLHBFH(Transform IIHMKDNGOAA, bool CJMLPMLMOKJ = false)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (CJMLPMLMOKJ)
		{
			FFMKONOGMHJ.interactable = false;
		}
		else
		{
			ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
			{
				OPAAEJKIKKJ();
			};
		}
		ButtonEventTriggerListener.GMBACJEEACH(NLALDHGMEFJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			IDCHMNHMOIB();
		};
	}
}
