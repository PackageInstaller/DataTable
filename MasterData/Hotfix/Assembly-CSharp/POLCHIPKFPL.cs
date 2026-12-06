using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class POLCHIPKFPL
{
	[CompilerGenerated]
	private sealed class JGKFBIMHELA
	{
		public POLCHIPKFPL _003C_003E4__this;

		public GHCJGELIJML group;

		public bool showTrack;

		public Action onTrack;

		public Action onShown;

		public JGKFBIMHELA()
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

		internal void EAMFNHLNALL(object _)
		{
			_003C_003E4__this.NDOLJEIMJJO = null;
			_003C_003E4__this.BNIFMAACGOC(group, showTrack, onTrack, onShown);
		}
	}

	[CompilerGenerated]
	private sealed class KKPFLJDPKNM
	{
		public int pendingCount;

		public Action onCompleted;

		internal void HOKBCBGDBNM()
		{
			pendingCount--;
			if (pendingCount <= 0)
			{
				onCompleted?.Invoke();
			}
		}

		public KKPFLJDPKNM()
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

	[CompilerGenerated]
	private sealed class NEMLAFMBPIP
	{
		public POLCHIPKFPL _003C_003E4__this;

		public Action callback;

		internal void EMLKPEEENDN(object _)
		{
			_003C_003E4__this.NDOLJEIMJJO = null;
			callback();
		}

		public NEMLAFMBPIP()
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

	private const float KLHOIAMLAOB = 2f;

	private const float PMLJGNLMALH = 0.25f;

	private const float DPIGHAJGNOF = 2.5f;

	private const float LEACBIHMCMF = 1f / 3f;

	private const float OHCCPKODIGJ = 11f / 15f;

	private const float JMEKLBBDNDP = 1f / 6f;

	private static readonly int GMDGODAIKAB = Animator.StringToHash("FadeIn");

	private static readonly int HGNDEOCFBMD = Animator.StringToHash("FadeOut");

	private readonly List<NOAALCPDPGM> ECJJANKHAHN = new List<NOAALCPDPGM>();

	private Text LHHOKFKKAJO;

	private Text PCKDFMAFIAM;

	private Animator PEAODNNGMKP;

	private Animator LOLJCIBHLLL;

	private Animator CLDGPFEODKH;

	private CanvasGroup GGENPICDANC;

	private AJKNCHEJGEA PKEECHOKNBG;

	private AJKNCHEJGEA HDNIHCNEGLA;

	private AJKNCHEJGEA EFJNBLCGFNH;

	private AJKNCHEJGEA OLBBLFIPKPD;

	private AJKNCHEJGEA NDOLJEIMJJO;

	private Action LNPLELKHPEH;

	private Action HBBFJGDJMPM;

	private Action ADJFDEAHOLB;

	private uint KLJGBFEILHP;

	public Action IIJEKMBCPEG;

	private JLAOALIBKFD MHEILDAKNGF;

	private JLAOALIBKFD DBHCAGDMCNI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ELHOEBDMGAJ;

	private Text NINLHBCDBEK;

	private ScrollListChild AHMOFOEOPHH;

	private GFButton FFMKONOGMHJ;

	private LuaBindingNew LKOGIIEIMMI;

	private LuaBindingNew CCMFMDPPOBN;

	private Animator KNLOEPNJDIK;

	private RectTransform PMHLCLCGONE;

	private RectTransform JNNBODEKCHF;

	private GFButton GLIELLLBFGJ;

	private Image GCLAMIDCKEG;

	private PCKeyComponent LCOCBHAGGAO;

	private PCKeyComponent IEHIEHPOJLK;

	private void PCFDOLBAOJO()
	{
		KLJGBFEILHP = 0u;
		RectTransform jNNBODEKCHF = JNNBODEKCHF;
		if ((object)jNNBODEKCHF != null)
		{
			jNNBODEKCHF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	private void GGJLCBKGJCM(Action JJKNCOLEFOO)
	{
		NEMLAFMBPIP CS_0024_003C_003E8__locals5 = new NEMLAFMBPIP();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		if (CS_0024_003C_003E8__locals5.callback != null)
		{
			NDOLJEIMJJO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(11f / 15f, (object _) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.NDOLJEIMJJO = null;
				CS_0024_003C_003E8__locals5.callback();
			});
		}
	}

	private void HEKKFGOFJJH(KeyCode CLPIBAHMDDP)
	{
		MHEILDAKNGF?.MHCBHMHCEJC(CLPIBAHMDDP.ToString());
	}

	[CompilerGenerated]
	private void PKDCKHGBNDI(object DMLAAAJAFLL)
	{
		OLBBLFIPKPD = null;
		LuaBindingNew cCMFMDPPOBN = CCMFMDPPOBN;
		if ((object)cCMFMDPPOBN != null)
		{
			cCMFMDPPOBN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		Action lNPLELKHPEH = LNPLELKHPEH;
		LNPLELKHPEH = null;
		lNPLELKHPEH?.Invoke();
	}

	private void FPOGDCNMHMD(int INLLLLLKLDA)
	{
		for (int i = INLLLLLKLDA; i < ECJJANKHAHN.Count; i++)
		{
			ECJJANKHAHN.get_Item(i).NBOILJEKBNC();
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		bool activeSelf = IIOABMACGMK.gameObject.activeSelf;
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		if (IDJOLHPECMD && !activeSelf)
		{
			PCLDBNCMLKO(KNLOEPNJDIK, MCHCBNJDIDL: true);
		}
	}

	private void LFPJKHDDFNL(GHCJGELIJML NLNIODAMACF, bool EOPABLPPNFD)
	{
		if (!(JNNBODEKCHF == null) && NLNIODAMACF != null)
		{
			bool flag = KLJGBFEILHP == NLNIODAMACF.NIGNAOPNOIE && JNNBODEKCHF.gameObject.activeSelf;
			HEPGLMGEHJD(NLNIODAMACF);
			KLJGBFEILHP = NLNIODAMACF.NIGNAOPNOIE;
			JNNBODEKCHF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			if (EOPABLPPNFD || !flag)
			{
				PCLDBNCMLKO(CLDGPFEODKH, MCHCBNJDIDL: true);
			}
		}
	}

	private static void PCLDBNCMLKO(Animator JODIKCJCEIP, bool MCHCBNJDIDL)
	{
		if (!(JODIKCJCEIP == null))
		{
			JODIKCJCEIP.ResetTrigger(GMDGODAIKAB);
			JODIKCJCEIP.ResetTrigger(HGNDEOCFBMD);
			JODIKCJCEIP.Play(MCHCBNJDIDL ? "FadeIn.FadeIn" : "FadeIn.FadeOut", JODIKCJCEIP.GetLayerIndex("FadeIn"), 0f);
			JODIKCJCEIP.Update(0f);
		}
	}

	public void BAEPGLHIDKG()
	{
		LNCFKCMJABB();
		BEFCILGJMFE();
		JPHGNOHHAMI();
		GFCJKCOJPEE(IDJOLHPECMD: false);
		for (int i = 0; i < ECJJANKHAHN.Count; i++)
		{
			ECJJANKHAHN.get_Item(i).BAEPGLHIDKG();
		}
	}

	public void LKHGGFCDJHF(Action HNLPNIFPNNG = null)
	{
		if (LKOGIIEIMMI == null)
		{
			HNLPNIFPNNG?.Invoke();
			return;
		}
		KLHBJJFHGPI();
		HBBFJGDJMPM = HNLPNIFPNNG;
		if (GGENPICDANC != null)
		{
			GGENPICDANC.alpha = 0f;
		}
		LKOGIIEIMMI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		LHHOKFKKAJO.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(2007057));
		if (PEAODNNGMKP != null)
		{
			PCLDBNCMLKO(PEAODNNGMKP, MCHCBNJDIDL: true);
		}
		else if (GGENPICDANC != null)
		{
			GGENPICDANC.alpha = 1f;
		}
		PKEECHOKNBG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPHHALPPCME) =>
		{
			PCLDBNCMLKO(PEAODNNGMKP, MCHCBNJDIDL: false);
			HDNIHCNEGLA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.25f, (object DMLAAAJAFLL) =>
			{
				BEFCILGJMFE(CIMFOCIHNGN: true);
			});
		});
	}

	private void JPHGNOHHAMI()
	{
		IDOMPNJJBIB();
		LuaBindingNew cCMFMDPPOBN = CCMFMDPPOBN;
		if ((object)cCMFMDPPOBN != null)
		{
			cCMFMDPPOBN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	[CompilerGenerated]
	private void FGOMCFLBMDE(object DMLAAAJAFLL)
	{
		BEFCILGJMFE(CIMFOCIHNGN: true);
	}

	private static bool OFKJCFHPNEB(GHCJGELIJML NLNIODAMACF)
	{
		if (NLNIODAMACF != null && (NLNIODAMACF.FGDGPFKEDMD == 1 || NLNIODAMACF.FGDGPFKEDMD == 2))
		{
			return NLNIODAMACF.ILAHBGFJOHN();
		}
		return false;
	}

	private string NJPLBOONJJG(uint CLJKOPMDEHI)
	{
		if (CLJKOPMDEHI == 0)
		{
			return HOMJKCMHFCE.OEFJKLGKDEC(2007031);
		}
		return LKPKEOCIFAI.AEICMOJFLEH.GetDataById(CLJKOPMDEHI)?.LOFOELMBDBM?.EFBNCCHMFCE ?? HOMJKCMHFCE.OEFJKLGKDEC(2007031);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ELHOEBDMGAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_QuestTitle");
		NINLHBCDBEK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BackNpc");
		AHMOFOEOPHH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Target");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		LKOGIIEIMMI = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mTrans_QuestRefresh");
		CCMFMDPPOBN = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mTrans_QuestComplete");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		PMHLCLCGONE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Track");
		GLIELLLBFGJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Track");
		JNNBODEKCHF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BackNpc");
		LCOCBHAGGAO = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKeyComponent_BtnTrackQuest");
		IEHIEHPOJLK = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKeyComponent_BtnQuestInfo");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	private void LNCFKCMJABB()
	{
		NDOLJEIMJJO?.OFCHJEBIIKP();
		NDOLJEIMJJO = null;
	}

	private void KLHBJJFHGPI()
	{
		PKEECHOKNBG?.OFCHJEBIIKP();
		HDNIHCNEGLA?.OFCHJEBIIKP();
		PKEECHOKNBG = null;
		HDNIHCNEGLA = null;
		HBBFJGDJMPM = null;
	}

	public void PKBKGFGNFBL(GHCJGELIJML NLNIODAMACF)
	{
		PKBKGFGNFBL(NLNIODAMACF, OFKJCFHPNEB(NLNIODAMACF), null, MNLMKCICONB: false);
	}

	[CompilerGenerated]
	private void GOBPNEDAOKI(object BPHHALPPCME)
	{
		PCLDBNCMLKO(LOLJCIBHLLL, MCHCBNJDIDL: false);
		OLBBLFIPKPD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f / 3f, (object DMLAAAJAFLL) =>
		{
			OLBBLFIPKPD = null;
			LuaBindingNew cCMFMDPPOBN = CCMFMDPPOBN;
			if ((object)cCMFMDPPOBN != null)
			{
				cCMFMDPPOBN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
			Action lNPLELKHPEH = LNPLELKHPEH;
			LNPLELKHPEH = null;
			lNPLELKHPEH?.Invoke();
		});
	}

	private void HEPGLMGEHJD(GHCJGELIJML NLNIODAMACF)
	{
		string fCMKJABEDAA = ((NLNIODAMACF != null && NLNIODAMACF.FGDGPFKEDMD == 1) ? HOMJKCMHFCE.OEFJKLGKDEC(2007066) : NJPLBOONJJG(NLNIODAMACF?.JGJAALBKNMA ?? 0));
		NINLHBCDBEK.IADCEMBKBHK(fCMKJABEDAA);
	}

	private void IDOMPNJJBIB()
	{
		EFJNBLCGFNH?.OFCHJEBIIKP();
		OLBBLFIPKPD?.OFCHJEBIIKP();
		EFJNBLCGFNH = null;
		OLBBLFIPKPD = null;
		LNPLELKHPEH = null;
	}

	private void GFCJKCOJPEE(bool IDJOLHPECMD, Action IKDNGHCDGAM = null)
	{
		ADJFDEAHOLB = (IDJOLHPECMD ? IKDNGHCDGAM : null);
		PMHLCLCGONE?.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void LCJFECJBHPO()
	{
		IIJEKMBCPEG?.Invoke();
	}

	public bool BPKCIELGDPM(uint MDGKPNMCALN, Action HNLPNIFPNNG = null)
	{
		for (int i = 0; i < ECJJANKHAHN.Count; i++)
		{
			if (ECJJANKHAHN.get_Item(i).AEBGIGLHENM == MDGKPNMCALN)
			{
				return ECJJANKHAHN.get_Item(i).KDEBDICFKIE(HNLPNIFPNNG);
			}
		}
		HNLPNIFPNNG?.Invoke();
		return false;
	}

	private void NADBDNLANGI()
	{
		PCKDFMAFIAM = CCMFMDPPOBN?.GMBACJEEACH<Text>("mText_Target");
		PCKDFMAFIAM.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(80067));
		LOLJCIBHLLL = CCMFMDPPOBN?.GMBACJEEACH<Animator>("mAnimator_LobbyMainQuestItem");
		CLDGPFEODKH = ((JNNBODEKCHF != null) ? JNNBODEKCHF.GetComponent<Animator>() : null);
		LuaBindingNew cCMFMDPPOBN = CCMFMDPPOBN;
		if ((object)cCMFMDPPOBN != null)
		{
			cCMFMDPPOBN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		RectTransform jNNBODEKCHF = JNNBODEKCHF;
		if ((object)jNNBODEKCHF != null)
		{
			jNNBODEKCHF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	private void JKIENIBEBKE()
	{
		/*Error: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public void CKDGIPLLPNE()
	{
		GFCJKCOJPEE(IDJOLHPECMD: false);
	}

	public bool NCDHHCJCGBE(Action HNLPNIFPNNG = null)
	{
		KKPFLJDPKNM CS_0024_003C_003E8__locals8 = new KKPFLJDPKNM();
		CS_0024_003C_003E8__locals8.onCompleted = HNLPNIFPNNG;
		CS_0024_003C_003E8__locals8.pendingCount = 0;
		for (int i = 0; i < ECJJANKHAHN.Count; i++)
		{
			if (ECJJANKHAHN.get_Item(i).KEGNIGCLIEJ)
			{
				CS_0024_003C_003E8__locals8.pendingCount++;
			}
		}
		if (CS_0024_003C_003E8__locals8.pendingCount == 0)
		{
			CS_0024_003C_003E8__locals8.onCompleted?.Invoke();
			return false;
		}
		Action hNLPNIFPNNG = () =>
		{
			CS_0024_003C_003E8__locals8.pendingCount--;
			if (CS_0024_003C_003E8__locals8.pendingCount <= 0)
			{
				CS_0024_003C_003E8__locals8.onCompleted?.Invoke();
			}
		};
		for (int num = 0; num < ECJJANKHAHN.Count; num++)
		{
			if (ECJJANKHAHN.get_Item(num).KEGNIGCLIEJ)
			{
				ECJJANKHAHN.get_Item(num).KDEBDICFKIE(hNLPNIFPNNG);
			}
		}
		return true;
	}

	[CompilerGenerated]
	private void OIIAIHDKJJG(object BPHHALPPCME)
	{
		PCLDBNCMLKO(PEAODNNGMKP, MCHCBNJDIDL: false);
		HDNIHCNEGLA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.25f, (object DMLAAAJAFLL) =>
		{
			BEFCILGJMFE(CIMFOCIHNGN: true);
		});
	}

	private void BNIFMAACGOC(GHCJGELIJML NLNIODAMACF, bool GIDBMMPBGGG, Action IKDNGHCDGAM, Action EJPHAPIFHIH)
	{
		if (NLNIODAMACF == null)
		{
			NBOILJEKBNC();
			EJPHAPIFHIH?.Invoke();
			return;
		}
		PKBKGFGNFBL(NLNIODAMACF);
		GFCJKCOJPEE(GIDBMMPBGGG, IKDNGHCDGAM);
		PCLDBNCMLKO(KNLOEPNJDIK, MCHCBNJDIDL: true);
		GGJLCBKGJCM(EJPHAPIFHIH);
	}

	private void MPJLIKCKPBC()
	{
		FFMKONOGMHJ.ABKMCKCGHPF(JKIENIBEBKE);
		GLIELLLBFGJ?.ABKMCKCGHPF(EMECOIPBNKJ);
	}

	private void AKFGCFIJOHO()
	{
		if (!(LKOGIIEIMMI == null))
		{
			LHHOKFKKAJO = LKOGIIEIMMI.GMBACJEEACH<Text>("mText_Target");
			PEAODNNGMKP = LKOGIIEIMMI.GMBACJEEACH<Animator>("mAnimator_LobbyMainQuestItem");
			GGENPICDANC = LKOGIIEIMMI.GetComponent<CanvasGroup>();
			LKOGIIEIMMI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			MKCGLHJAEJB();
		}
	}

	public POLCHIPKFPL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AKFGCFIJOHO();
		NADBDNLANGI();
		MPJLIKCKPBC();
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	private void BBEBDPJIAPM(KeyCode CLPIBAHMDDP)
	{
		DBHCAGDMCNI?.MHCBHMHCEJC(CLPIBAHMDDP.ToString());
	}

	private void PKBKGFGNFBL(GHCJGELIJML NLNIODAMACF, bool JNAODNLDOFA, ISet<uint> HMMAFIBLOHI, bool MNLMKCICONB)
	{
		if (NLNIODAMACF == null)
		{
			NBOILJEKBNC();
			return;
		}
		AGHHMENBCAK(IDJOLHPECMD: true);
		JPHGNOHHAMI();
		if (JNAODNLDOFA)
		{
			LFPJKHDDFNL(NLNIODAMACF, MNLMKCICONB);
		}
		else
		{
			PCFDOLBAOJO();
		}
		GFCJKCOJPEE(IDJOLHPECMD: false);
		ELHOEBDMGAJ.text = NLNIODAMACF.MOLMKCBPIAH;
		IReadOnlyList<BAFGDOHJGHK> readOnlyList = NLNIODAMACF.EHOMLJOEPPB();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			HNOGMECDACG(i).PKBKGFGNFBL(EOPABLPPNFD: HMMAFIBLOHI?.Contains(readOnlyList.get_Item(i).AEBGIGLHENM) ?? false, IEELGIJIDAL: readOnlyList.get_Item(i));
		}
		FPOGDCNMHMD(readOnlyList.Count);
		OOJNGADBFIK.IGGJPGDOCPM(NLNIODAMACF.NLCEOGLCJCH, out var ONKHCFCMHDE);
		string cBPHFOJGIMJ = ONKHCFCMHDE.CBPHFOJGIMJ;
		GCLAMIDCKEG.sprite = (string.IsNullOrEmpty(cBPHFOJGIMJ) ? null : APCFNMEIDEM.FMDKIMCMDMB(cBPHFOJGIMJ));
		GCLAMIDCKEG.color = ONKHCFCMHDE.BBNGAJEBFHD;
	}

	public void IKBIDHOFNHO(Action HNLPNIFPNNG = null)
	{
		if (CCMFMDPPOBN == null)
		{
			HNLPNIFPNNG?.Invoke();
			return;
		}
		IDOMPNJJBIB();
		LNPLELKHPEH = HNLPNIFPNNG;
		CCMFMDPPOBN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		PCLDBNCMLKO(LOLJCIBHLLL, MCHCBNJDIDL: true);
		EFJNBLCGFNH = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2.5f, (object BPHHALPPCME) =>
		{
			PCLDBNCMLKO(LOLJCIBHLLL, MCHCBNJDIDL: false);
			OLBBLFIPKPD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f / 3f, (object DMLAAAJAFLL) =>
			{
				OLBBLFIPKPD = null;
				LuaBindingNew cCMFMDPPOBN = CCMFMDPPOBN;
				if ((object)cCMFMDPPOBN != null)
				{
					cCMFMDPPOBN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
				}
				Action lNPLELKHPEH = LNPLELKHPEH;
				LNPLELKHPEH = null;
				lNPLELKHPEH?.Invoke();
			});
		});
	}

	public void MHEEICBDOEE()
	{
		DMAIBPDOCDD.LCCKJLDEKND.PDINEENNJFO(AMGPMBCLBIO.QuestInfo, HEKKFGOFJJH);
		DMAIBPDOCDD.LCCKJLDEKND.PDINEENNJFO(AMGPMBCLBIO.TrackQuest, BBEBDPJIAPM);
		for (int i = 0; i < ECJJANKHAHN.Count; i++)
		{
			ECJJANKHAHN.get_Item(i).MHEEICBDOEE();
		}
		ECJJANKHAHN.Clear();
		AHMOFOEOPHH?.PNIJEOPHBEE();
		BAEPGLHIDKG();
		GFButton fFMKONOGMHJ = FFMKONOGMHJ;
		if ((object)fFMKONOGMHJ != null)
		{
			fFMKONOGMHJ.ABKMCKCGHPF(null);
		}
		GFButton gLIELLLBFGJ = GLIELLLBFGJ;
		if ((object)gLIELLLBFGJ != null)
		{
			gLIELLLBFGJ.ABKMCKCGHPF(null);
		}
	}

	private void BEFCILGJMFE(bool CIMFOCIHNGN = false)
	{
		Action obj = (CIMFOCIHNGN ? HBBFJGDJMPM : null);
		KLHBJJFHGPI();
		LuaBindingNew lKOGIIEIMMI = LKOGIIEIMMI;
		if ((object)lKOGIIEIMMI != null)
		{
			lKOGIIEIMMI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		obj?.Invoke();
	}

	private void MKCGLHJAEJB()
	{
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC && IEHIEHPOJLK != null && LCOCBHAGGAO != null)
		{
			IEHIEHPOJLK.KJKHOEOBEPE(JLDANEKNAAH: true);
			LCOCBHAGGAO.KJKHOEOBEPE(JLDANEKNAAH: true);
			MHEILDAKNGF = new JLAOALIBKFD(IEHIEHPOJLK.GPJCOMGOKNB().transform);
			DBHCAGDMCNI = new JLAOALIBKFD(LCOCBHAGGAO.GPJCOMGOKNB().transform);
			DMAIBPDOCDD.LCCKJLDEKND.MFLKIGNCGGK(AMGPMBCLBIO.QuestInfo, HEKKFGOFJJH);
			DMAIBPDOCDD.LCCKJLDEKND.MFLKIGNCGGK(AMGPMBCLBIO.TrackQuest, BBEBDPJIAPM);
		}
	}

	public void NBOILJEKBNC()
	{
		LNCFKCMJABB();
		ELHOEBDMGAJ.text = string.Empty;
		FPOGDCNMHMD(0);
		BEFCILGJMFE();
		JPHGNOHHAMI();
		PCFDOLBAOJO();
		GFCJKCOJPEE(IDJOLHPECMD: false);
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void PADHJKMDHCN(GHCJGELIJML NLNIODAMACF, ISet<uint> HMMAFIBLOHI, bool JNAODNLDOFA, Action HNLPNIFPNNG = null)
	{
		PKBKGFGNFBL(NLNIODAMACF, JNAODNLDOFA, HMMAFIBLOHI, JNAODNLDOFA);
		LKHGGFCDJHF(HNLPNIFPNNG);
	}

	private NOAALCPDPGM HNOGMECDACG(int JFDBEBMJNEE)
	{
		while (ECJJANKHAHN.Count <= JFDBEBMJNEE)
		{
			NOAALCPDPGM nOAALCPDPGM = new NOAALCPDPGM(AHMOFOEOPHH.GHHMGPGKEBD());
			nOAALCPDPGM.IIJEKMBCPEG = () =>
			{
				IIJEKMBCPEG?.Invoke();
			};
			ECJJANKHAHN.Add(nOAALCPDPGM);
		}
		return ECJJANKHAHN.get_Item(JFDBEBMJNEE);
	}

	private void EMECOIPBNKJ()
	{
		ADJFDEAHOLB?.Invoke();
	}

	public void JFMKAHJOPFC(GHCJGELIJML NLNIODAMACF, bool GIDBMMPBGGG, Action IKDNGHCDGAM, Action LKNLDNJIPMP = null)
	{
		JGKFBIMHELA CS_0024_003C_003E8__locals15 = new JGKFBIMHELA();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.group = NLNIODAMACF;
		CS_0024_003C_003E8__locals15.showTrack = GIDBMMPBGGG;
		CS_0024_003C_003E8__locals15.onTrack = IKDNGHCDGAM;
		CS_0024_003C_003E8__locals15.onShown = LKNLDNJIPMP;
		LNCFKCMJABB();
		BEFCILGJMFE();
		JPHGNOHHAMI();
		PCFDOLBAOJO();
		if (!IIOABMACGMK.gameObject.activeSelf)
		{
			BNIFMAACGOC(CS_0024_003C_003E8__locals15.group, CS_0024_003C_003E8__locals15.showTrack, CS_0024_003C_003E8__locals15.onTrack, CS_0024_003C_003E8__locals15.onShown);
			return;
		}
		PCLDBNCMLKO(KNLOEPNJDIK, MCHCBNJDIDL: false);
		NDOLJEIMJJO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f / 6f, (object _) =>
		{
			CS_0024_003C_003E8__locals15._003C_003E4__this.NDOLJEIMJJO = null;
			CS_0024_003C_003E8__locals15._003C_003E4__this.BNIFMAACGOC(CS_0024_003C_003E8__locals15.group, CS_0024_003C_003E8__locals15.showTrack, CS_0024_003C_003E8__locals15.onTrack, CS_0024_003C_003E8__locals15.onShown);
		});
	}
}
