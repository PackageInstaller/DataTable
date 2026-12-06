using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

namespace AVG3DSystem;

public class AVG3DUguiMessageWindow : MonoBehaviour
{
	protected enum JIBFIJMGOII
	{
		None,
		Change
	}

	[CompilerGenerated]
	private sealed class PCMOOINAOBH
	{
		public AVG3DUguiMessageWindow _003C_003E4__this;

		public Action onFinished;

		internal void MKJLIKGJNGI()
		{
			_003C_003E4__this.NCBMFHNDPMM = onFinished;
			if (_003C_003E4__this.NCBMFHNDPMM != null)
			{
				_003C_003E4__this.NCBMFHNDPMM();
			}
			_003C_003E4__this.NCBMFHNDPMM = null;
			if (_003C_003E4__this.BPNLDMMPINJ != null)
			{
				_003C_003E4__this.BPNLDMMPINJ.OFCHJEBIIKP();
			}
			_003C_003E4__this.BPNLDMMPINJ = null;
		}

		public PCMOOINAOBH()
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
	private sealed class MNKONGDCKAK
	{
		public AVG3DUguiMessageWindow _003C_003E4__this;

		public Action callback;

		internal void NGLLKGNHNPL()
		{
			if (_003C_003E4__this.LKJKLMMDOHH != null && _003C_003E4__this.LKJKLMMDOHH.gameObject != null)
			{
				CanvasGroup component = _003C_003E4__this.LKJKLMMDOHH.gameObject.GetComponent<CanvasGroup>();
				if (component != null)
				{
					component.blocksRaycasts = true;
				}
			}
			callback?.Invoke();
		}

		public MNKONGDCKAK()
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

		internal void PBACJNFPPCL()
		{
			callback?.Invoke();
		}
	}

	[SerializeField]
	protected AVG3DEngine engine;

	[SerializeField]
	protected JIBFIJMGOII readColorMode;

	[SerializeField]
	protected Color readColor = new Color(0.8f, 0.8f, 0.8f);

	protected Color NBKJLOJDEAA = Color.white;

	protected Color GGMFDFEMGBK = Color.white;

	[SerializeField]
	protected GameObject rootChildren;

	protected Animator CPDJGDLPEBI;

	private Action NCBMFHNDPMM;

	[SerializeField]
	protected GameObject defaultTopRootChildren;

	[SerializeField]
	protected GameObject iconBrPage;

	public GFButton autoButton;

	private Animator AIBLJCNPJAO;

	private Image GMKJIDKDHJL;

	[SerializeField]
	protected bool isLinkPositionIconBrPage = true;

	protected bool FGEKIDFIMBE;

	protected UIFadeOutHelper HOBJIFNHPFM;

	protected AniTime BBKMEIBDLIF;

	[CompilerGenerated]
	private bool HBFAMMJBBJK__BackingField;

	private bool PACHGIFOBMC;

	private AJKNCHEJGEA BPNLDMMPINJ;

	protected Action IGGOPKPLDMH;

	private bool AKNIHFCNMPK;

	private bool DBDOFGPLMEK;

	protected UIKeyboardEventMono FINKHLOPAKI;

	public AVG3DEngine AFCNKFAELJK => JGEJNDODHIP.ENMIJANAJOB(this, ref engine);

	public UIFadeOutHelper LKJKLMMDOHH => JGEJNDODHIP.FGHENAKNPKN(this, ref HOBJIFNHPFM);

	public AniTime OLFADBKGCJH => JGEJNDODHIP.FGHENAKNPKN(this, ref BBKMEIBDLIF);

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

	public bool IFNBGAFKOOO
	{
		get
		{
			if (engine.MGBOHCMHCOJ.IPBIAMDJGJB == IIHAPHKNLBJ.ASMR || engine.MGBOHCMHCOJ.IPBIAMDJGJB == IIHAPHKNLBJ.TwoPeopleInteraction || engine.MGBOHCMHCOJ.IPBIAMDJGJB == IIHAPHKNLBJ.BlackScreenProgress)
			{
				return true;
			}
			return false;
		}
	}

	protected virtual void BCEKAAGLJID()
	{
	}

	public virtual void DMAAPFIIJJJ(bool FJMLGHGOJAE)
	{
		DOGHIDEMFJP = FJMLGHGOJAE;
	}

	public void GMMEOOPKAOG(bool LHAKAMMMCHM)
	{
		if (engine.AKFBPHIKGDJ.LMAKKJFFLEA && !(autoButton == null))
		{
			autoButton.interactable = LHAKAMMMCHM;
		}
	}

	private void DKCDDIDOAHN()
	{
		if (!TryGetComponent<UIKeyboardEventMono>(out FINKHLOPAKI))
		{
			FINKHLOPAKI = gameObject.AddComponent<UIKeyboardEventMono>();
		}
		FINKHLOPAKI.enabled = true;
	}

	[CompilerGenerated]
	private void HHBAOBCPPJL(object KMENPCEPMPP)
	{
		AFCNKFAELJK.MLJFNPFHCPC(AVG3DEngine.HHLNPOJHFGN.DefaultUI);
	}

	public void FLNCHNHOKFO(KeyCode CLPIBAHMDDP, Button ILBHDFODPJI)
	{
		if (FINKHLOPAKI == null)
		{
			FINKHLOPAKI = gameObject.GetComponent<UIKeyboardEventMono>();
		}
		FINKHLOPAKI.FIEKLPCOAKP(CLPIBAHMDDP, ILBHDFODPJI);
	}

	[CompilerGenerated]
	private void HDIIMIFIHHB()
	{
		rootChildren.SetActive(PACHGIFOBMC);
		if (IGGOPKPLDMH != null)
		{
			IGGOPKPLDMH();
		}
	}

	[CompilerGenerated]
	private void BENDJFCGIHA(object BPHHALPPCME)
	{
		KCHPEBIEDBN();
	}

	protected virtual void HKMOMIGPOLN(GameObject HJANMMINPGN, bool JLDANEKNAAH)
	{
	}

	protected void OnEnable()
	{
		AFCNKFAELJK.HFHHKHIGFJG.BFDAJLJGNHP.AddListener(OFDHBJLHMGL);
	}

	public virtual void BABMPDNKPJF(bool JLDANEKNAAH)
	{
		PACHGIFOBMC = JLDANEKNAAH;
		if (BPNLDMMPINJ != null)
		{
			NCBMFHNDPMM = null;
			BPNLDMMPINJ.OFCHJEBIIKP();
		}
		if (AVG3DMessageWindowManager.OpenDefaultWindowName)
		{
			KCHPEBIEDBN();
			return;
		}
		BPNLDMMPINJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
		{
			KCHPEBIEDBN();
		});
	}

	public void BJEJFHPLBJF(KeyCode CLPIBAHMDDP)
	{
		if (FINKHLOPAKI == null)
		{
			FINKHLOPAKI = gameObject.GetComponent<UIKeyboardEventMono>();
		}
		if (CLPIBAHMDDP != KeyCode.None)
		{
			FINKHLOPAKI.HBOFFMCBFLO(CLPIBAHMDDP);
		}
		else
		{
			FINKHLOPAKI = null;
		}
	}

	private void FEILKOKFCBN()
	{
		CanvasGroup component = GetComponent<CanvasGroup>();
		if ((bool)component)
		{
			component.blocksRaycasts = true;
		}
		rootChildren.SetActive(PACHGIFOBMC);
		if (IGGOPKPLDMH != null)
		{
			IGGOPKPLDMH();
		}
		if (BPNLDMMPINJ != null)
		{
			BPNLDMMPINJ.OFCHJEBIIKP();
		}
		BPNLDMMPINJ = null;
	}

	public virtual void EPAEMFLAKDN()
	{
	}

	protected virtual void LateUpdate()
	{
		if (AFCNKFAELJK.CAEHMHJDEHC.OFCHBADIANN == AVG3DUguiManager.OFJFAOGFNBD.Default)
		{
			if (gameObject.name.Equals(AVG3DMessageWindowManager.defaultWindowName) && !FGEKIDFIMBE && AFCNKFAELJK.CAEHMHJDEHC.ILIAOPELLPH)
			{
				engine.BOMPOBOAJCD();
				engine.AKCBLNDDJFG();
			}
			FINKHLOPAKI.IBHPHNEKABB();
		}
		FGEKIDFIMBE = AFCNKFAELJK.CAEHMHJDEHC.ILIAOPELLPH;
		BCEKAAGLJID();
	}

	public virtual void CPDOOBBJMNJ()
	{
		LoggerHelper.Info("AVG3D AVG3DUguiMessageWindow OnTapCloseWindow");
		AFCNKFAELJK.CAEHMHJDEHC.OFCHBADIANN = AVG3DUguiManager.OFJFAOGFNBD.HideMessageWindow;
	}

	public virtual void JFDGPGHLCKL(Action JJKNCOLEFOO)
	{
		MNKONGDCKAK CS_0024_003C_003E8__locals8 = new MNKONGDCKAK();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
		if (LKJKLMMDOHH != null && LKJKLMMDOHH.gameObject != null && LKJKLMMDOHH.gameObject.activeInHierarchy)
		{
			CanvasGroup component = LKJKLMMDOHH.gameObject.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.blocksRaycasts = false;
			}
			LKJKLMMDOHH.NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
			{
				if (CS_0024_003C_003E8__locals8._003C_003E4__this.LKJKLMMDOHH != null && CS_0024_003C_003E8__locals8._003C_003E4__this.LKJKLMMDOHH.gameObject != null)
				{
					CanvasGroup component2 = CS_0024_003C_003E8__locals8._003C_003E4__this.LKJKLMMDOHH.gameObject.GetComponent<CanvasGroup>();
					if (component2 != null)
					{
						component2.blocksRaycasts = true;
					}
				}
				CS_0024_003C_003E8__locals8.callback?.Invoke();
			});
		}
		else if (OLFADBKGCJH != null && OLFADBKGCJH.HOBEMOAPPDO != null)
		{
			OLFADBKGCJH.NLDOADIGHNG("FadeOut", () =>
			{
				CS_0024_003C_003E8__locals8.callback?.Invoke();
			});
		}
		else
		{
			CS_0024_003C_003E8__locals8.callback?.Invoke();
		}
	}

	public void OILOEJIGEJF()
	{
		FINKHLOPAKI.enabled = false;
	}

	public void AKJCBIGAPDJ(bool PFGMEKLGMNF)
	{
		if (!engine.AKFBPHIKGDJ.LMAKKJFFLEA || autoButton == null)
		{
			return;
		}
		if (AIBLJCNPJAO == null)
		{
			AIBLJCNPJAO = autoButton.transform.GetComponent<Animator>();
		}
		if (GMKJIDKDHJL == null)
		{
			GMKJIDKDHJL = autoButton.transform.Find("ImgIcon").GetComponent<Image>();
		}
		if (!(AIBLJCNPJAO == null) && !(GMKJIDKDHJL == null))
		{
			if (PFGMEKLGMNF)
			{
				AIBLJCNPJAO.SetBool("Auto", value: true);
				return;
			}
			AIBLJCNPJAO.SetBool("Auto", value: false);
			GMKJIDKDHJL.transform.localRotation = Quaternion.identity;
		}
	}

	private void KCHPEBIEDBN()
	{
		if (PACHGIFOBMC)
		{
			if (AVG3DMessageWindowManager.OpenDefaultWindowName)
			{
				FEILKOKFCBN();
				if (AVG3DMessageWindowManager.defaultWindowName == "LobbyLoadingSPanel")
				{
					Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(AVG3DMessageWindowManager.ChangeDefaultWindowSec, (object KMENPCEPMPP) =>
					{
						AFCNKFAELJK.MLJFNPFHCPC(AVG3DEngine.HHLNPOJHFGN.DefaultUI);
					});
				}
				else
				{
					AFCNKFAELJK.MLJFNPFHCPC(AVG3DEngine.HHLNPOJHFGN.DefaultUI);
				}
			}
			else
			{
				BPNLDMMPINJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(AVG3DMessageWindowManager.ChangeWindowSec, (object BPHHALPPCME) =>
				{
					FEILKOKFCBN();
				});
			}
		}
		else
		{
			if (!rootChildren.activeSelf)
			{
				return;
			}
			if (AVG3DMessageWindowManager.OpenDefaultWindowName)
			{
				rootChildren.SetActive(PACHGIFOBMC);
				if (IGGOPKPLDMH != null)
				{
					IGGOPKPLDMH();
				}
				if (BPNLDMMPINJ != null)
				{
					BPNLDMMPINJ.OFCHJEBIIKP();
				}
				BPNLDMMPINJ = null;
				return;
			}
			NLDOADIGHNG("FadeOut", () =>
			{
				rootChildren.SetActive(PACHGIFOBMC);
				if (IGGOPKPLDMH != null)
				{
					IGGOPKPLDMH();
				}
			});
		}
	}

	protected virtual void OFDHBJLHMGL(AVG3DPage LHKIBIICEFP)
	{
	}

	[CompilerGenerated]
	private void ANKNOBNCLAF(object BPHHALPPCME)
	{
		FEILKOKFCBN();
	}

	public void NLDOADIGHNG(string ADFAFGDMBLM, Action FDMJBOPBBKA)
	{
		PCMOOINAOBH CS_0024_003C_003E8__locals10 = new PCMOOINAOBH();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.onFinished = FDMJBOPBBKA;
		JFDGPGHLCKL(() =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.NCBMFHNDPMM = CS_0024_003C_003E8__locals10.onFinished;
			if (CS_0024_003C_003E8__locals10._003C_003E4__this.NCBMFHNDPMM != null)
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.NCBMFHNDPMM();
			}
			CS_0024_003C_003E8__locals10._003C_003E4__this.NCBMFHNDPMM = null;
			if (CS_0024_003C_003E8__locals10._003C_003E4__this.BPNLDMMPINJ != null)
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.BPNLDMMPINJ.OFCHJEBIIKP();
			}
			CS_0024_003C_003E8__locals10._003C_003E4__this.BPNLDMMPINJ = null;
		});
	}

	public virtual void IMCAGKLNIDO()
	{
		LoggerHelper.Info("AVG3D AVG3DUguiMessageWindow OnTapCloseWindow");
		AFCNKFAELJK.HJKBGIBHMPG();
		AFCNKFAELJK.CAEHMHJDEHC.OFCHBADIANN = AVG3DUguiManager.OFJFAOGFNBD.Backlog;
	}

	private bool DPLHANJFICF()
	{
		return gameObject.name.Equals(AVG3DMessageWindowManager.defaultWindowName);
	}

	public virtual void EKELMLFAEFL()
	{
		if (DOGHIDEMFJP)
		{
			rootChildren.SetActive(DOGHIDEMFJP);
		}
	}

	protected virtual void FOLJHCFIPAA()
	{
	}

	public virtual void FANBMNGPLKC()
	{
	}

	protected virtual void Awake()
	{
		if (!rootChildren.activeSelf)
		{
			rootChildren.SetActive(value: true);
			rootChildren.SetActive(value: false);
		}
		if (autoButton != null)
		{
			autoButton.interactable = true;
		}
		DKCDDIDOAHN();
	}

	public virtual void NIJCKENBIHJ()
	{
		if ((bool)iconBrPage)
		{
			iconBrPage.SetActive(value: false);
		}
		if (BPNLDMMPINJ != null)
		{
			NCBMFHNDPMM = null;
			BPNLDMMPINJ.OFCHJEBIIKP();
		}
		BPNLDMMPINJ = null;
	}

	public virtual void EDFDMEOJLAM(bool LHAKAMMMCHM)
	{
	}

	public virtual void JMKFLBPPBNB(PJKAAPKBLLK CMGLDOCGDEA, float FBCEBIKDDKE = 0f)
	{
	}

	public virtual void FAGHHFMMNLH(AVG3DMessageWindowManager CJDHCHDNDEG)
	{
	}
}
