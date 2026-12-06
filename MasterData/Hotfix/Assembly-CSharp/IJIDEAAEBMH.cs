using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IJIDEAAEBMH
{
	[CompilerGenerated]
	private sealed class ECJFFLFGFCO
	{
		public Action closeCallback;

		public IJIDEAAEBMH _003C_003E4__this;

		internal void JMADJKIHBGP()
		{
			closeCallback?.Invoke();
			_003C_003E4__this.ENGADFKMDHK();
		}

		public ECJFFLFGFCO()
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

	public CCLIEPEBJPB GOOJKACKHMK;

	private EJNIMGOPKGL OMBHOKNNIDP;

	private Transform IGCMLFPNIFG;

	private Transform OAPBHHHGOAE;

	private UIBlockHepler KIEOHEEKFOF;

	private GameObject COKELMKPMAO;

	private GameObject JOHIDFBLOFH;

	public PEPEJFAMIFF AJFFIPEEMKH;

	public int NNLAPDMAPMA = 1;

	private const string PKJAFLNHDMA = "efefef";

	private const string FLGJDBEJJJG = "f0af14";

	protected KLKAKCLCFMO JFENADMJAHN => Singleton<KLKAKCLCFMO>.Instance;

	protected unsafe void EOMBPJBPMFH(GameObject DCAJJALHFBJ, Color DEMILDDLMBN = default(Color))
	{
		//IL_0009: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_000e: Stack underflow*/ <= 6.7138615E-07f)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000e: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0024: Stack underflow*/ = /*Error near IL_0024: Stack underflow*/;
		/*Error near IL_0024: Unknown opcode: 0xF7*/;
	}

	private void PFLFKMFFHJP()
	{
		OMBHOKNNIDP = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(GOOJKACKHMK.CMJCEJMNODO);
		EPNHOJCKGEP dataById = LKPKEOCIFAI.DDJCIOEBNLP.GetDataById(OMBHOKNNIDP.PAPJDGEPNMB);
		AJFFIPEEMKH.DCLHIBHKHKB.text = OMBHOKNNIDP.LOFOELMBDBM.EFBNCCHMFCE;
		AJFFIPEEMKH.POLLHGLNHMB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AJFFIPEEMKH.OGPNECGCLGP.color = HOMJKCMHFCE.BNKHNBLJLLJ(OMBHOKNNIDP.LLHOLOLDGHL);
		AJFFIPEEMKH.GCOAFIOCDJL.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), GOOJKACKHMK.CBLHHMLLKCE);
		AJFFIPEEMKH.JHLCGCEPODD.text = "/" + GOOJKACKHMK.PCMMOEJPPCC;
		OOPDMIHAANC();
		FKCAIBGDLBP();
		JIIMFJGCIKC();
		EMMBAEOHFCG();
		FDDEAMOODAJ();
		ANCLIBFHOFI();
	}

	protected internal IJIDEAAEBMH(Transform HPJNLNJFDIB)
	{
		OAPBHHHGOAE = HPJNLNJFDIB;
		IGCMLFPNIFG = HPJNLNJFDIB;
	}

	private void CIDLBFBHLJA()
	{
		RectTransform rectTransform = AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("transUse") as RectTransform;
		Text text = AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("txtGun") as Text;
		if (OMBHOKNNIDP.HFEHAIICHFN != 0)
		{
			CLHFHGJABNF dataById = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(OMBHOKNNIDP.HFEHAIICHFN);
			text.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(40039), dataById.LOFOELMBDBM.EFBNCCHMFCE);
			rectTransform.gameObject.SetActive(value: true);
		}
		else
		{
			rectTransform.gameObject.SetActive(value: false);
		}
	}

	public void ENGADFKMDHK()
	{
		if (null != OAPBHHHGOAE && OAPBHHHGOAE.gameObject.activeSelf)
		{
			OAPBHHHGOAE.gameObject.SetActive(value: false);
		}
	}

	protected unsafe Transform GDEMGHFDLJF(ScrollListChild FPOBJFHKGJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE7*/;
	}

	private void JIIMFJGCIKC()
	{
		RectTransform oKECPCAHFLI = AJFFIPEEMKH.OKECPCAHFLI;
		if (GOOJKACKHMK.AMOOGBFOCCJ == null)
		{
			oKECPCAHFLI.gameObject.SetActive(value: false);
			return;
		}
		oKECPCAHFLI.gameObject.SetActive(value: true);
		AJFFIPEEMKH.MOEDAPCIJMG.text = GOOJKACKHMK.AMOOGBFOCCJ.LOFOELMBDBM.EFBNCCHMFCE;
		AJFFIPEEMKH.BBCOIGJDEBN.text = GOOJKACKHMK.AMOOGBFOCCJ.JNKJGPLPKNN.EFBNCCHMFCE;
		AJFFIPEEMKH.GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), GOOJKACKHMK.AMOOGBFOCCJ.JJDBINEHHEK);
	}

	private void FKCAIBGDLBP()
	{
		CCLIEPEBJPB.JNBDJBCHGCG(GOOJKACKHMK, AJFFIPEEMKH.FAALMOIFKAC.transform);
	}

	private void ANCLIBFHOFI()
	{
		RectTransform eMJIHJFHFKI = AJFFIPEEMKH.EMJIHJFHFKI;
		HOOKCBGHHLC hOOKCBGHHLC = null;
		List<PACDLCIAFCK> list = GOOJKACKHMK.GDKHHJGGEKA();
		bool flag = false;
		MNBCNOONEKO mNBCNOONEKO = null;
		DFCCBHAKAFM dFCCBHAKAFM = null;
		if (list.Count > 0)
		{
			PACDLCIAFCK pACDLCIAFCK = list.get_Item(0);
			if (list.Count == 1)
			{
				dFCCBHAKAFM = pACDLCIAFCK.DLBIDGIGDLJ;
			}
			mNBCNOONEKO = pACDLCIAFCK.CDLJAPOLIKM;
			hOOKCBGHHLC = pACDLCIAFCK.FBDCIPCPDJB;
			flag = dFCCBHAKAFM != null && mNBCNOONEKO != null;
		}
		if (flag)
		{
			AJFFIPEEMKH.MIIBGMNJONP.gameObject.SetActive(value: true);
			string text = GOOJKACKHMK.FECPENEPBCG();
			AJFFIPEEMKH.LEFLHILHEOH.text = text;
			AJFFIPEEMKH.NKJJAEKHBPJ.sprite = APCFNMEIDEM.FBMOGCADFJD(mNBCNOONEKO.HOLIGFLIEDK, LEMLBJJJKHP: false);
			CCLIEPEBJPB.DKGCGHDLDOM(AJFFIPEEMKH.NOHHBAEPKHK, mNBCNOONEKO, GOOJKACKHMK);
		}
		else
		{
			AJFFIPEEMKH.MIIBGMNJONP.gameObject.SetActive(value: false);
		}
		for (int i = 1; i < AJFFIPEEMKH.NAPEKAFPKIE.childCount; i++)
		{
			AJFFIPEEMKH.NAPEKAFPKIE.GetChild(i).gameObject.SetActive(value: false);
		}
		eMJIHJFHFKI.gameObject.SetActive(hOOKCBGHHLC != null);
	}

	protected void LFMAAIOMGML(GameObject DCAJJALHFBJ, DOJMNCEFIOO FHMAHPLLGCK, int IMBDBDFDNLH)
	{
		string text = "+";
		LuaBindingNew component = DCAJJALHFBJ.GetComponent<LuaBindingNew>();
		(component.JOKJKBCBJAG("mText_Name") as Text).text = FHMAHPLLGCK.JNBNDPLPCHO.EFBNCCHMFCE;
		float num = IMBDBDFDNLH;
		if (FHMAHPLLGCK.PEHPKKFOKGN == 2)
		{
			num = (float)IMBDBDFDNLH / 10f;
			num = Mathf.Floor(num * 10f + 0.5f) / 10f;
			text += $"{num}%";
		}
		else
		{
			text += $"{num}";
		}
		(component.JOKJKBCBJAG("mText_Num") as Text).text = text;
	}

	protected void JDANNMKDDME()
	{
		Transform transform = AJFFIPEEMKH.FAALMOIFKAC.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).gameObject.SetActive(value: false);
		}
	}

	internal void FAGHHFMMNLH()
	{
		AJFFIPEEMKH = new PEPEJFAMIFF(IGCMLFPNIFG, NNLAPDMAPMA);
		LPGHBBNLIFA();
	}

	private void EMMBAEOHFCG()
	{
		for (int i = 0; i < AJFFIPEEMKH.CMOKFAMFDIG.transform.childCount; i++)
		{
			AJFFIPEEMKH.CMOKFAMFDIG.transform.GetChild(i).gameObject.SetActive(value: false);
		}
		for (int j = 0; j < OMBHOKNNIDP.CMNJFIHAGBM.Count; j++)
		{
			Transform child = AJFFIPEEMKH.CMOKFAMFDIG.transform.GetChild(j);
			child.gameObject.SetActive(value: true);
			PACDLCIAFCK pACDLCIAFCK = GOOJKACKHMK.JLMDPNLJOCM(j);
			Image component = child.Find("Img_QualityColor").GetComponent<Image>();
			component.color = ((pACDLCIAFCK != null) ? HOMJKCMHFCE.BNKHNBLJLLJ((int)pACDLCIAFCK.LLHOLOLDGHL) : BJELBPNBMGF.JPDCCPKBBJJ("7A7C7F"));
			component.gameObject.SetActive(value: true);
		}
	}

	public void GCOIBHGFMOC()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AJFFIPEEMKH.MLLNNPOCEDM);
	}

	public void BODIFNDGEAL(bool NMBFAHLNFFF, bool BOADHDAAANF = false)
	{
		if (null != OAPBHHHGOAE)
		{
			OAPBHHHGOAE.gameObject.SetActive(NMBFAHLNFFF);
		}
		if (BOADHDAAANF)
		{
			AJFFIPEEMKH.MLLNNPOCEDM.SetActive(NMBFAHLNFFF);
		}
	}

	private void OOPDMIHAANC()
	{
		AJFFIPEEMKH.KNGEOLAIADA.sprite = APCFNMEIDEM.IEBFHBLONCB("Img_BreakNum" + GOOJKACKHMK.ABNCCEFKMDP + "_S");
		if (GOOJKACKHMK.ABNCCEFKMDP >= GOOJKACKHMK.IJFOLBMLCGD)
		{
			AJFFIPEEMKH.KNGEOLAIADA.color = BJELBPNBMGF.JPDCCPKBBJJ("f0af14");
		}
		else
		{
			AJFFIPEEMKH.KNGEOLAIADA.color = BJELBPNBMGF.JPDCCPKBBJJ("efefef");
		}
	}

	private void FDDEAMOODAJ()
	{
		RectTransform pNFOGFANJHP = AJFFIPEEMKH.PNFOGFANJHP;
		if (GOOJKACKHMK.NOLGKKHIFOJ.OCGNCPMIPCM == 0)
		{
			pNFOGFANJHP.gameObject.SetActive(value: false);
			return;
		}
		pNFOGFANJHP.gameObject.SetActive(value: true);
		GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(GOOJKACKHMK.NOLGKKHIFOJ.OCGNCPMIPCM);
		AJFFIPEEMKH.DAHMOOJFHIJ.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AJFFIPEEMKH.BDJJHOEHKGM.gameObject.SetActive(GOOJKACKHMK.AEHJFOBNOHA());
		AJFFIPEEMKH.CPOJOKLNOHO.gameObject.SetActive(!GOOJKACKHMK.AEHJFOBNOHA());
		AJFFIPEEMKH.GEAMLDDKMNK.text = dataById.JNKJGPLPKNN.EFBNCCHMFCE;
	}

	public void MEPGDMBOEJG(GameObject MMBDMBGACFE, GameObject KGLHMFCAPLD, Action GABHIJJKEOE = null)
	{
		ECJFFLFGFCO CS_0024_003C_003E8__locals4 = new ECJFFLFGFCO();
		CS_0024_003C_003E8__locals4.closeCallback = GABHIJJKEOE;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		if (null == KGLHMFCAPLD)
		{
			KGLHMFCAPLD = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL().MLLNNPOCEDM;
		}
		if (null == MMBDMBGACFE)
		{
			MMBDMBGACFE = OAPBHHHGOAE.gameObject;
		}
		JOHIDFBLOFH = MMBDMBGACFE;
		COKELMKPMAO = KGLHMFCAPLD;
		KIEOHEEKFOF = JOHIDFBLOFH.GGIKAPJFCNL<UIBlockHepler>();
		KIEOHEEKFOF.MGPCJJANMAI(JOHIDFBLOFH.GetComponent<RectTransform>(), COKELMKPMAO.GetComponent<RectTransform>(), () =>
		{
			CS_0024_003C_003E8__locals4.closeCallback?.Invoke();
			CS_0024_003C_003E8__locals4._003C_003E4__this.ENGADFKMDHK();
		});
		MMBDMBGACFE.SetActive(value: false);
		MMBDMBGACFE.SetActive(value: true);
	}

	protected void LPGHBBNLIFA()
	{
		if (!OAPBHHHGOAE.gameObject.activeSelf)
		{
			OAPBHHHGOAE.gameObject.SetActive(value: true);
		}
		PFLFKMFFHJP();
	}
}
