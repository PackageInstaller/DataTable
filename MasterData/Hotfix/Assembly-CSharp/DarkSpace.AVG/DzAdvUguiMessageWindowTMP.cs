using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;
using Utage;

namespace DarkSpace.AVG;

public class DzAdvUguiMessageWindowTMP : MonoBehaviour, BBFBHIADINL, IPBGPJCDMOB
{
	public enum CADAIKJDBCI
	{
		Normal,
		CG
	}

	protected enum IKCHDHPODMH
	{
		None,
		Change
	}

	public enum IBLNDDMIKIN
	{
		OnEndText
	}

	[CompilerGenerated]
	private sealed class MFNLPAJNGON
	{
		public Action callback;

		public MFNLPAJNGON()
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
	private sealed class JNODAEPDBBO
	{
		public CanvasGroup canvasGroup;

		public MFNLPAJNGON CS_0024_003C_003E8__locals1;

		internal void PBACJNFPPCL()
		{
			canvasGroup.blocksRaycasts = true;
			CS_0024_003C_003E8__locals1.callback?.Invoke();
		}

		public JNODAEPDBBO()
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

	private Animator GHPHAOMLMKI;

	[CompilerGenerated]
	private KFLHJODDAMO HHOOHHPFHIL__BackingField;

	[SerializeField]
	protected IKCHDHPODMH readColorMode;

	[SerializeField]
	protected Color readColor = new Color(0.8f, 0.8f, 0.8f);

	protected Color NBKJLOJDEAA = Color.white;

	protected Color GGMFDFEMGBK = Color.white;

	[SerializeField]
	protected GameObject nameMask;

	[SerializeField]
	protected GameObject rootChildren;

	[FormerlySerializedAs("transrateMessageWindowRoot")]
	[SerializeField]
	protected CanvasGroup translateMessageWindowRoot;

	[SerializeField]
	protected GameObject iconWaitInput;

	[SerializeField]
	protected GameObject iconBrPage;

	[SerializeField]
	protected bool isLinkPositionIconBrPage = true;

	protected GameObject OJDKEIIAENP;

	protected bool FGEKIDFIMBE;

	private UguiTextFade BFAOCPFBOGM;

	[SerializeField]
	private TextMeshProNovelText textPro;

	[SerializeField]
	private TextMeshProNovelText nameTextPro;

	[SerializeField]
	private CADAIKJDBCI showType;

	private UguiTextFadeTMP GOBMNMAAKJH;

	private bool CFAGNLFAGOE;

	protected UIFadeOutHelper HOBJIFNHPFM;

	[CompilerGenerated]
	private bool HBFAMMJBBJK__BackingField;

	public KFLHJODDAMO AFCNKFAELJK
	{
		[CompilerGenerated]
		get
		{
			return HHOOHHPFHIL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HHOOHHPFHIL__BackingField = value;
		}
	}

	public TextMeshProNovelText FLGBPINEHEA => textPro;

	public TextMeshProNovelText PINICLFFDGJ => nameTextPro;

	public UIFadeOutHelper LKJKLMMDOHH => LHNGKALMHLN.FGHENAKNPKN(this, ref HOBJIFNHPFM);

	public bool DOGHIDEMFJP
	{
		[CompilerGenerated]
		get
		{
			return HBFAMMJBBJK__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			HBFAMMJBBJK__BackingField = value;
		}
	}

	public virtual void DMAAPFIIJJJ(bool FJMLGHGOJAE)
	{
		ICGIBJMKKJL.HCACLDKOOCC($"[DzAvg]OnChangeCurrent = isCurrent{FJMLGHGOJAE}");
		DOGHIDEMFJP = FJMLGHGOJAE;
	}

	public virtual void IMCAGKLNIDO()
	{
		ICGIBJMKKJL.HCACLDKOOCC("[DzAvg]OnTapBackLog");
		CINGBNDIAGE(HMCAFCPAKNJ.AGOEHMBPEPP.Backlog);
	}

	public void FAGHHFMMNLH(JJCGKDIIFDG CJDHCHDNDEG)
	{
		ICGIBJMKKJL.HCACLDKOOCC("[DzAvg]初始化窗口");
		if ((bool)FLGBPINEHEA)
		{
			NBKJLOJDEAA = FLGBPINEHEA.Color;
		}
		if ((bool)PINICLFFDGJ)
		{
			GGMFDFEMGBK = PINICLFFDGJ.Color;
		}
		NIJCKENBIHJ();
	}

	public bool ILIPPACBEGE()
	{
		if (AFCNKFAELJK == null)
		{
			return false;
		}
		return AFCNKFAELJK.CAEHMHJDEHC.ILIAOPELLPH;
	}

	protected void HKMOMIGPOLN(GameObject HJANMMINPGN, bool JLDANEKNAAH)
	{
		if (HJANMMINPGN == null)
		{
			return;
		}
		if (!ILIPPACBEGE())
		{
			HJANMMINPGN.SetActive(value: false);
			return;
		}
		HJANMMINPGN.SetActive(!GDMGHMMCCPA() & JLDANEKNAAH);
		if (JLDANEKNAAH && isLinkPositionIconBrPage)
		{
			HJANMMINPGN.transform.localPosition = FLGBPINEHEA.CurrentEndPosition;
		}
	}

	public void JMKFLBPPBNB(IBNILFHKEHK CMGLDOCGDEA, float FBCEBIKDDKE = 0f)
	{
		if ((bool)FLGBPINEHEA)
		{
			CADAIKJDBCI cADAIKJDBCI = showType;
			if (cADAIKJDBCI != CADAIKJDBCI.Normal && cADAIKJDBCI == CADAIKJDBCI.CG)
			{
				if ((bool)GameRoot.Instance)
				{
					if (string.IsNullOrEmpty(CMGLDOCGDEA.IDBHMFEEAAF))
					{
						FLGBPINEHEA.SetDelayText(CMGLDOCGDEA.ODABMLGKIBL.DPNNMBAJPLN, FBCEBIKDDKE);
					}
					else
					{
						DMKMMCGGAKC languageType = GameRoot.Instance.LanguageType;
						_ = 1;
						FLGBPINEHEA.SetDelayText(CMGLDOCGDEA.ODABMLGKIBL.DPNNMBAJPLN, FBCEBIKDDKE);
					}
				}
			}
			else
			{
				FLGBPINEHEA.SetDelayText(CMGLDOCGDEA.ODABMLGKIBL.DPNNMBAJPLN, FBCEBIKDDKE);
			}
		}
		if ((bool)PINICLFFDGJ)
		{
			PINICLFFDGJ.SetDelayText((CMGLDOCGDEA.IDBHMFEEAAF == "###") ? "" : CMGLDOCGDEA.IDBHMFEEAAF, FBCEBIKDDKE);
		}
		if ((bool)nameMask)
		{
			nameMask.SetActive(CMGLDOCGDEA.IDBHMFEEAAF == "###");
		}
		IKCHDHPODMH iKCHDHPODMH = readColorMode;
		if (iKCHDHPODMH != IKCHDHPODMH.None && iKCHDHPODMH == IKCHDHPODMH.Change)
		{
			if ((bool)FLGBPINEHEA)
			{
				FLGBPINEHEA.Color = PPKOGADEKIJ();
			}
			if ((bool)PINICLFFDGJ)
			{
				PINICLFFDGJ.Color = PPKOGADEKIJ();
			}
		}
		FOLJHCFIPAA();
	}

	protected void OFDHBJLHMGL(FLKEOMPOMCN LHKIBIICEFP)
	{
		ICGIBJMKKJL.HCACLDKOOCC("[DzAvg]SkipFade");
		if (!FLGBPINEHEA)
		{
			return;
		}
		if (GOBMNMAAKJH == null)
		{
			GOBMNMAAKJH = FLGBPINEHEA.gameObject.GetComponent<UguiTextFadeTMP>();
		}
		if (GOBMNMAAKJH != null && LHKIBIICEFP.ILEMEAMLAIK())
		{
			FLGBPINEHEA.ClearDelay();
			FLGBPINEHEA.ForceUpdate();
			if ((bool)PINICLFFDGJ)
			{
				PINICLFFDGJ.ClearDelay();
				PINICLFFDGJ.ForceUpdate();
			}
			GOBMNMAAKJH.HBBBCLOIDPP();
		}
	}

	public Color PPKOGADEKIJ()
	{
		ICGIBJMKKJL.HCACLDKOOCC("[DzAvg]GetReadColor");
		if (AFCNKFAELJK == null)
		{
			return Color.clear;
		}
		if (!AFCNKFAELJK.HFHHKHIGFJG.LHEMLGHEDHP())
		{
			return NBKJLOJDEAA;
		}
		return readColor;
	}

	public bool GDMGHMMCCPA()
	{
		ICGIBJMKKJL.HCACLDKOOCC("[DzAvg]IsAutoPage");
		if (AFCNKFAELJK == null)
		{
			return false;
		}
		return AFCNKFAELJK.AKFBPHIKGDJ.LOBBBCCNBKF;
	}

	protected virtual void Awake()
	{
		if (!rootChildren.activeSelf)
		{
			rootChildren.SetActive(value: true);
			rootChildren.SetActive(value: false);
		}
		if (gameObject.name.Equals(JJCGKDIIFDG.DLMLDAHBJIP))
		{
			OJDKEIIAENP = rootChildren.transform.Find("GrpBottom").gameObject;
		}
	}

	public virtual void HMBFGKANKEO()
	{
		ICGIBJMKKJL.HCACLDKOOCC("[DzAvg] OnTapAllSkip");
		CINGBNDIAGE(HMCAFCPAKNJ.AGOEHMBPEPP.AllSkip);
	}

	public bool PKBGCIMONOK(string EFAOABPGIJN, out int CCFNJIAIHMB, out string LPLOGECPCKA)
	{
		ICGIBJMKKJL.HCACLDKOOCC("[DzAvg]TryCheckCaracterCount");
		if (FLGBPINEHEA == null)
		{
			LPLOGECPCKA = "TextMeshPro has not been added.";
			CCFNJIAIHMB = 0;
			return true;
		}
		return FLGBPINEHEA.TryCheckCaracterCount(EFAOABPGIJN, out CCFNJIAIHMB, out LPLOGECPCKA);
	}

	public void MODICEEOPPK(IBLNDDMIKIN PAPJDGEPNMB, global::LCLLGHKCLLJ<FLKEOMPOMCN> LBMGENDDBAI)
	{
		if (AFCNKFAELJK != null && PAPJDGEPNMB == IBLNDDMIKIN.OnEndText)
		{
			AFCNKFAELJK.HFHHKHIGFJG.BFDAJLJGNHP.MODICEEOPPK(LBMGENDDBAI);
		}
	}

	public void HKEOCDDGJAL(string EFAOABPGIJN)
	{
		ICGIBJMKKJL.HCACLDKOOCC("[DzAvg]EndCheckCaracterCount");
		if (!(FLGBPINEHEA == null))
		{
			FLGBPINEHEA.TextMeshPro.text = EFAOABPGIJN;
		}
	}

	public void BKLNOBHICGJ(IBLNDDMIKIN PAPJDGEPNMB, global::LCLLGHKCLLJ<FLKEOMPOMCN> LBMGENDDBAI)
	{
		if (AFCNKFAELJK != null && PAPJDGEPNMB == IBLNDDMIKIN.OnEndText)
		{
			AFCNKFAELJK.HFHHKHIGFJG.BFDAJLJGNHP.BKLNOBHICGJ(LBMGENDDBAI);
		}
	}

	public void BABMPDNKPJF(bool JLDANEKNAAH)
	{
		if (CFAGNLFAGOE != JLDANEKNAAH)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[DzAvg]OnChangeActive isActive = {JLDANEKNAAH} name = {gameObject.name}{JJCGKDIIFDG.DLMLDAHBJIP}");
		}
		gameObject.SetActive(JLDANEKNAAH);
		if (!JLDANEKNAAH)
		{
			NIJCKENBIHJ();
		}
		else
		{
			rootChildren.SetActive(value: true);
			OJDKEIIAENP?.SetActive(value: true);
			BKLNOBHICGJ(IBLNDDMIKIN.OnEndText, OFDHBJLHMGL);
		}
		if (FLGBPINEHEA != null && FLGBPINEHEA.gameObject.activeInHierarchy)
		{
			FLGBPINEHEA.SetText("");
			FLGBPINEHEA.ForceUpdate(ignoreActiveState: true);
		}
		if (PINICLFFDGJ != null && PINICLFFDGJ.gameObject.activeInHierarchy)
		{
			PINICLFFDGJ.SetText("");
			PINICLFFDGJ.ForceUpdate(ignoreActiveState: true);
		}
		CFAGNLFAGOE = JLDANEKNAAH;
	}

	protected virtual void LateUpdate()
	{
		if (FOKHBNKKCNE() == HMCAFCPAKNJ.AGOEHMBPEPP.Default)
		{
			rootChildren.SetActive(ILIPPACBEGE());
			if (gameObject.name.Contains(JJCGKDIIFDG.DLMLDAHBJIP))
			{
				if (!FGEKIDFIMBE && ILIPPACBEGE())
				{
					rootChildren.GetComponent<CanvasGroup>().alpha = 0f;
					BOMPOBOAJCD();
				}
				OJDKEIIAENP.SetActive(DOGHIDEMFJP && ILIPPACBEGE());
			}
		}
		FGEKIDFIMBE = ILIPPACBEGE();
		BCEKAAGLJID();
	}

	protected void BCEKAAGLJID()
	{
		_ = DOGHIDEMFJP;
	}

	public HMCAFCPAKNJ.AGOEHMBPEPP FOKHBNKKCNE()
	{
		if (AFCNKFAELJK == null)
		{
			return HMCAFCPAKNJ.AGOEHMBPEPP.Default;
		}
		return AFCNKFAELJK.CAEHMHJDEHC.OFCHBADIANN;
	}

	public void EKELMLFAEFL()
	{
		ICGIBJMKKJL.HCACLDKOOCC("[DzAvg]Resume");
		if (GOBMNMAAKJH != null)
		{
			GOBMNMAAKJH.FANBMNGPLKC = false;
		}
	}

	protected void OnEnable()
	{
		BKLNOBHICGJ(IBLNDDMIKIN.OnEndText, OFDHBJLHMGL);
	}

	public void FANBMNGPLKC()
	{
		ICGIBJMKKJL.HCACLDKOOCC("[DzAvg]OnReset");
		if (GOBMNMAAKJH != null)
		{
			GOBMNMAAKJH.FANBMNGPLKC = true;
		}
	}

	protected virtual void FOLJHCFIPAA()
	{
		if (iconWaitInput == null)
		{
			HKMOMIGPOLN(iconBrPage, JLDANEKNAAH: true);
			return;
		}
		HKMOMIGPOLN(iconWaitInput, JLDANEKNAAH: false);
		HKMOMIGPOLN(iconBrPage, JLDANEKNAAH: false);
	}

	public void CINGBNDIAGE(HMCAFCPAKNJ.AGOEHMBPEPP PKLHLHFFCLD)
	{
		if (AFCNKFAELJK != null)
		{
			AFCNKFAELJK.CAEHMHJDEHC.OFCHBADIANN = PKLHLHFFCLD;
		}
	}

	[CompilerGenerated]
	private void MFPDFOGJMOM()
	{
		rootChildren.SetActive(value: false);
	}

	[SpecialName]
	private GameObject KHMBAOFGLFH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	GameObject IPBGPJCDMOB.get_gameObject()
	{
		//ILSpy generated this explicit interface implementation from .override directive in KHMBAOFGLFH
		return this.KHMBAOFGLFH();
	}

	public void BOMPOBOAJCD()
	{
		if (!(null == GHPHAOMLMKI))
		{
			GHPHAOMLMKI.SetBool("Auto", value: true);
		}
	}

	[SpecialName]
	private GameObject PDINMCIIJML()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	GameObject BBFBHIADINL.get_gameObject()
	{
		//ILSpy generated this explicit interface implementation from .override directive in PDINMCIIJML
		return this.PDINMCIIJML();
	}

	public string LEAIJPJIBDF()
	{
		ICGIBJMKKJL.HCACLDKOOCC("[DzAvg]StartCheckCaracterCount");
		if (FLGBPINEHEA == null)
		{
			return "";
		}
		return FLGBPINEHEA.TextMeshPro.text;
	}

	public virtual void CPDOOBBJMNJ()
	{
		ICGIBJMKKJL.HCACLDKOOCC("[DzAvg]OnTapCloseWindow");
		CINGBNDIAGE(HMCAFCPAKNJ.AGOEHMBPEPP.HideMessageWindow);
	}

	public void EPAEMFLAKDN()
	{
		ICGIBJMKKJL.HCACLDKOOCC("[DzAvg]OnReset");
		NIJCKENBIHJ();
	}

	public virtual void JFDGPGHLCKL(Action JJKNCOLEFOO)
	{
		MFNLPAJNGON mFNLPAJNGON = new MFNLPAJNGON();
		mFNLPAJNGON.callback = JJKNCOLEFOO;
		ICGIBJMKKJL.HCACLDKOOCC("[DzAvg]FadeOut");
		if (LKJKLMMDOHH.gameObject.activeInHierarchy)
		{
			JNODAEPDBBO CS_0024_003C_003E8__locals6 = new JNODAEPDBBO();
			CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1 = mFNLPAJNGON;
			CS_0024_003C_003E8__locals6.canvasGroup = LKJKLMMDOHH.gameObject.GetComponent<CanvasGroup>();
			if ((bool)CS_0024_003C_003E8__locals6.canvasGroup)
			{
				CS_0024_003C_003E8__locals6.canvasGroup.blocksRaycasts = false;
			}
			LKJKLMMDOHH.NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
			{
				CS_0024_003C_003E8__locals6.canvasGroup.blocksRaycasts = true;
				CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1.callback?.Invoke();
			});
		}
		else
		{
			mFNLPAJNGON.callback?.Invoke();
		}
	}

	protected void NIJCKENBIHJ()
	{
		if ((bool)FLGBPINEHEA)
		{
			FLGBPINEHEA.Clear();
		}
		if ((bool)PINICLFFDGJ)
		{
			PINICLFFDGJ.Clear();
		}
		if ((bool)iconWaitInput)
		{
			iconWaitInput.SetActive(value: false);
		}
		if ((bool)iconBrPage)
		{
			iconBrPage.SetActive(value: false);
		}
		if (!gameObject.name.Equals(JJCGKDIIFDG.DLMLDAHBJIP) && rootChildren != null && rootChildren.activeInHierarchy)
		{
			rootChildren.GetComponent<UIFadeOutHelper>().NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
			{
				rootChildren.SetActive(value: false);
			});
		}
		OJDKEIIAENP?.SetActive(value: false);
		FGEKIDFIMBE = false;
		MODICEEOPPK(IBLNDDMIKIN.OnEndText, OFDHBJLHMGL);
	}
}
