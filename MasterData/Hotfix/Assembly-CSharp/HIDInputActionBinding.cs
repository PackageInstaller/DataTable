using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class HIDInputActionBinding : FGICJGNGFLB
{
	[CompilerGenerated]
	private sealed class MMAGDNABOCM
	{
		public UIContainer uiContainer;

		public HIDInputActionBinding _003C_003E4__this;

		internal void PDBCHIGAAGO()
		{
			if (uiContainer.JMMBMPEOOIA() != null)
			{
				_003C_003E4__this.comp1GroupProxy = uiContainer.JMMBMPEOOIA().gameObject.GGIKAPJFCNL<CanvasGroupProxy>();
				CanvasGroupProxy comp1GroupProxy = _003C_003E4__this.comp1GroupProxy;
				comp1GroupProxy.OnEnableChanged = (Action<bool>)Delegate.Combine(comp1GroupProxy.OnEnableChanged, new Action<bool>(_003C_003E4__this.GFFEJMHBFEL));
				CanvasGroupProxy comp1GroupProxy2 = _003C_003E4__this.comp1GroupProxy;
				comp1GroupProxy2.OnInteractableChanged = (Action<bool>)Delegate.Combine(comp1GroupProxy2.OnInteractableChanged, new Action<bool>(_003C_003E4__this.DMIAKGFDGIH));
				if (_003C_003E4__this.DHKPGKNCILM())
				{
					_003C_003E4__this.BindVisible = _003C_003E4__this.comp1GroupProxy.gameObject.activeInHierarchy;
					_003C_003E4__this.hintContainer.AFDKCFEGPHO();
				}
			}
		}

		public MMAGDNABOCM()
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

	public MonoBehaviour uiComp;

	public int hintId;

	public NavigableGridBase grid;

	public HIDInputBindMainPage mainPage;

	public PPMBNIEFEDN backMainHint = PPMBNIEFEDN.Common_SubMain_Back;

	[SerializeField]
	private NDLPBGGFIIO.HACJFDKDGEB actionReference;

	public KOMKEFDIANP bindingAction = KOMKEFDIANP.Click;

	private KOMKEFDIANP defaultBindingAction;

	public LPNDCCNIKME ActionTrigger;

	public COJLGEKFFDO hintBindMode = COJLGEKFFDO.Direct;

	[SerializeField]
	public PPMBNIEFEDN indicator;

	[SerializeField]
	public GFPSHintContainer hintContainer;

	[SerializeReference]
	[SerializeField]
	public NPEMBIDAKGH Interaction;

	private bool mPsBindVisible = true;

	[JDIMOFDFJIA]
	public bool IsMutual;

	private bool mInUse;

	private object mBindRoot;

	private CanvasGroupProxy comp1GroupProxy;

	private object mUserData;

	private bool fromReference;

	public bool BindVisible
	{
		get
		{
			if (BindRoot is NDJHGLCBJBB)
			{
				return true;
			}
			if (!IsMutual)
			{
				return mPsBindVisible;
			}
			return true;
		}
		set
		{
			mPsBindVisible = value;
		}
	}

	public bool IsBind
	{
		get
		{
			if (!mInUse)
			{
				return false;
			}
			if (BindRoot == null)
			{
				return false;
			}
			if (BindRoot is HIDInputBindPage hIDInputBindPage)
			{
				return hIDInputBindPage.Status == MPHHOBGBBKB.Hooked;
			}
			if (BindRoot is HIDInputBindMainPage hIDInputBindMainPage)
			{
				return hIDInputBindMainPage.Status == MPHHOBGBBKB.Hooked;
			}
			if (BindRoot is NDJHGLCBJBB nDJHGLCBJBB)
			{
				return nDJHGLCBJBB.DDBHCCPPLAG;
			}
			return CEJPFMDBNMC() != null;
		}
	}

	public bool RootVisible
	{
		get
		{
			if (!mInUse)
			{
				return false;
			}
			if (BindRoot == null)
			{
				return false;
			}
			if (BindRoot is HIDInputBindPage hIDInputBindPage)
			{
				if (hIDInputBindPage.RootPage == null)
				{
					return false;
				}
				if (hIDInputBindPage.Status == MPHHOBGBBKB.Hooked)
				{
					return hIDInputBindPage.RootPage.Status == MPHHOBGBBKB.Hooked;
				}
				return false;
			}
			if (BindRoot is HIDInputBindMainPage hIDInputBindMainPage)
			{
				return hIDInputBindMainPage.Status == MPHHOBGBBKB.Hooked;
			}
			if (BindRoot is NDJHGLCBJBB nDJHGLCBJBB)
			{
				return nDJHGLCBJBB.DDBHCCPPLAG;
			}
			return true;
		}
	}

	public bool CanInvoke
	{
		get
		{
			if (!mInUse)
			{
				return false;
			}
			if (BindRoot == null)
			{
				return false;
			}
			bool flag = true;
			if (BindRoot is HIDInputBindPage hIDInputBindPage)
			{
				flag = flag && hIDInputBindPage.Status == MPHHOBGBBKB.Hooked && hIDInputBindPage.RootPage != null && hIDInputBindPage.RootPage.Status == MPHHOBGBBKB.Hooked;
			}
			if (BindRoot is NDJHGLCBJBB nDJHGLCBJBB)
			{
				flag = flag && nDJHGLCBJBB.DDBHCCPPLAG;
			}
			if (flag)
			{
				return HHOCJFLHOLM.LNCLNNFDEKI(this, null);
			}
			return false;
		}
	}

	public NDLPBGGFIIO.HACJFDKDGEB PrimaryAction => actionReference;

	public object BindRoot => mBindRoot;

	public object UserData => mUserData;

	public void GGMBBFPLMHH()
	{
		actionReference = NDLPBGGFIIO.HACJFDKDGEB.None;
		ActionTrigger = null;
		if (uiComp != null && uiComp is UIContainer uIContainer)
		{
			uIContainer.IAAPBIINIEO(null);
		}
		uiComp = null;
		mBindRoot = null;
		comp1GroupProxy = null;
		grid = null;
		hintId = 0;
		mUserData = null;
		hintContainer = null;
		Interaction = null;
		mInUse = false;
		indicator = PPMBNIEFEDN.None;
		hintBindMode = COJLGEKFFDO.Direct;
		mainPage = null;
		mPsBindVisible = true;
		IsMutual = false;
		backMainHint = PPMBNIEFEDN.Common_SubMain_Back;
	}

	public bool AFFJPPPMDLD()
	{
		return actionReference != NDLPBGGFIIO.HACJFDKDGEB.None;
	}

	private bool DHKPGKNCILM()
	{
		if (BindRoot is HIDInputBindPage { ActiveMode: CHPMMABNCFI.NavigableGrid } hIDInputBindPage)
		{
			if (hIDInputBindPage.Status == MPHHOBGBBKB.Hooked)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public void IGHPMDHJOGH()
	{
	}

	public HIDInputActionBinding(NDLPBGGFIIO.HACJFDKDGEB AEIKFPHFLIJ)
	{
		actionReference = AEIKFPHFLIJ;
	}

	private void GFFEJMHBFEL(bool DOPNDNCHIAB)
	{
		if (DHKPGKNCILM())
		{
			BindVisible = DOPNDNCHIAB;
			hintContainer?.AFDKCFEGPHO();
		}
	}

	public void DGNCKMMEILA(LPNDCCNIKME MGECHKNIMJO)
	{
		if (bindingAction != KOMKEFDIANP.Callback)
		{
			defaultBindingAction = bindingAction;
		}
		ActionTrigger = MGECHKNIMJO;
		bindingAction = KOMKEFDIANP.Callback;
	}

	public void LPGHBBNLIFA(NDLPBGGFIIO.HACJFDKDGEB AEIKFPHFLIJ, object IBMFIFFMJFP, PPMBNIEFEDN JPPAJHDGPPI = PPMBNIEFEDN.None, int IBBMDFBFKKG = 0, object LCHDHKPOFMB = null)
	{
		mInUse = true;
		actionReference = AEIKFPHFLIJ;
		mBindRoot = IBMFIFFMJFP;
		if (indicator == PPMBNIEFEDN.None)
		{
			indicator = JPPAJHDGPPI;
		}
		if (hintId == 0)
		{
			hintId = IBBMDFBFKKG;
		}
		mUserData = LCHDHKPOFMB;
		if (hintContainer == null && hintBindMode == COJLGEKFFDO.MainLabel)
		{
			if (IBMFIFFMJFP is HIDInputBindPage hIDInputBindPage)
			{
				hintContainer = hIDInputBindPage.RootPage?.LLFILOPOEAI(indicator);
			}
			else if (IBMFIFFMJFP is HIDInputBindMainPage hIDInputBindMainPage)
			{
				hintContainer = hIDInputBindMainPage.LLFILOPOEAI(indicator);
			}
		}
		if (uiComp != null)
		{
			MMAGDNABOCM CS_0024_003C_003E8__locals16 = new MMAGDNABOCM();
			CS_0024_003C_003E8__locals16._003C_003E4__this = this;
			if ((object)(CS_0024_003C_003E8__locals16.uiContainer = uiComp as UIContainer) != null)
			{
				if (CS_0024_003C_003E8__locals16.uiContainer.JMMBMPEOOIA() == null)
				{
					CS_0024_003C_003E8__locals16.uiContainer.IAAPBIINIEO(() =>
					{
						if (CS_0024_003C_003E8__locals16.uiContainer.JMMBMPEOOIA() != null)
						{
							CS_0024_003C_003E8__locals16._003C_003E4__this.comp1GroupProxy = CS_0024_003C_003E8__locals16.uiContainer.JMMBMPEOOIA().gameObject.GGIKAPJFCNL<CanvasGroupProxy>();
							CanvasGroupProxy canvasGroupProxy = CS_0024_003C_003E8__locals16._003C_003E4__this.comp1GroupProxy;
							canvasGroupProxy.OnEnableChanged = (Action<bool>)Delegate.Combine(canvasGroupProxy.OnEnableChanged, new Action<bool>(CS_0024_003C_003E8__locals16._003C_003E4__this.GFFEJMHBFEL));
							CanvasGroupProxy canvasGroupProxy2 = CS_0024_003C_003E8__locals16._003C_003E4__this.comp1GroupProxy;
							canvasGroupProxy2.OnInteractableChanged = (Action<bool>)Delegate.Combine(canvasGroupProxy2.OnInteractableChanged, new Action<bool>(CS_0024_003C_003E8__locals16._003C_003E4__this.DMIAKGFDGIH));
							if (CS_0024_003C_003E8__locals16._003C_003E4__this.DHKPGKNCILM())
							{
								CS_0024_003C_003E8__locals16._003C_003E4__this.BindVisible = CS_0024_003C_003E8__locals16._003C_003E4__this.comp1GroupProxy.gameObject.activeInHierarchy;
								CS_0024_003C_003E8__locals16._003C_003E4__this.hintContainer.AFDKCFEGPHO();
							}
						}
					});
				}
				else
				{
					comp1GroupProxy = CS_0024_003C_003E8__locals16.uiContainer.JMMBMPEOOIA().gameObject.GGIKAPJFCNL<CanvasGroupProxy>();
				}
			}
			else
			{
				comp1GroupProxy = uiComp.gameObject.GGIKAPJFCNL<CanvasGroupProxy>();
			}
		}
		if (mainPage != null)
		{
			comp1GroupProxy = mainPage.GGIKAPJFCNL<CanvasGroupProxy>();
		}
		if (grid != null)
		{
			grid.MBGCBMMOLMF(hintContainer, this);
		}
		if (hintContainer != null && comp1GroupProxy != null)
		{
			comp1GroupProxy.OnEnableChanged = GFFEJMHBFEL;
			comp1GroupProxy.OnInteractableChanged = DMIAKGFDGIH;
			if (DHKPGKNCILM())
			{
				BindVisible = comp1GroupProxy.gameObject.activeInHierarchy;
				hintContainer.AFDKCFEGPHO();
			}
		}
	}

	public void OEOKBDCJGEN(LPNDCCNIKME MGECHKNIMJO)
	{
		if (ActionTrigger == MGECHKNIMJO)
		{
			ActionTrigger = null;
		}
		if (ActionTrigger == null && defaultBindingAction != KOMKEFDIANP.Callback)
		{
			bindingAction = defaultBindingAction;
		}
	}

	public void FDFOKCPMOBK()
	{
		if (comp1GroupProxy != null && DHKPGKNCILM())
		{
			BindVisible = comp1GroupProxy.gameObject.activeInHierarchy;
			hintContainer.KMKLIDFPBDC();
		}
	}

	public MonoBehaviour CEJPFMDBNMC()
	{
		if (uiComp != null && uiComp.MMEBGEMEKAN())
		{
			return uiComp;
		}
		return null;
	}

	private MonoBehaviour DLMBKGGMEJC(MonoBehaviour COAFHLEADCK)
	{
		if (COAFHLEADCK == null)
		{
			return null;
		}
		Selectable component = COAFHLEADCK.gameObject.GetComponent<Selectable>();
		if (component != null)
		{
			return component;
		}
		UIContainer component2 = COAFHLEADCK.gameObject.GetComponent<UIContainer>();
		if (component2 != null)
		{
			return component2;
		}
		GFPSHintContainer component3 = COAFHLEADCK.gameObject.GetComponent<GFPSHintContainer>();
		if (component3 != null)
		{
			return component3;
		}
		ScrollListChild component4 = COAFHLEADCK.gameObject.GetComponent<ScrollListChild>();
		if (component4 != null)
		{
			return component4;
		}
		return null;
	}

	public bool FEDNPAPIMFJ()
	{
		return fromReference;
	}

	public NDLPBGGFIIO.HACJFDKDGEB GGPAAANHPHK()
	{
		if (Interaction != null && Interaction is CoButtonInteraction coButtonInteraction)
		{
			return coButtonInteraction.coAction;
		}
		return NDLPBGGFIIO.HACJFDKDGEB.None;
	}

	public void HAPEFBNPIIL()
	{
		fromReference = true;
	}

	public void DNPIGGOHBAF()
	{
	}

	private bool HJALFJKKMNN()
	{
		if (NDLPBGGFIIO.GOMHEDIDMLM())
		{
			if (comp1GroupProxy != null)
			{
				return comp1GroupProxy.gameObject.activeInHierarchy;
			}
			return false;
		}
		return false;
	}

	public EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		return EAHFCLCHNPL.PDGBGJBODJB.ActionBinding;
	}

	public Vector2 CJAFHBGMMLN()
	{
		if (CEJPFMDBNMC() == null)
		{
			return Vector2.zero;
		}
		if (CEJPFMDBNMC().transform is RectTransform)
		{
			return HOKJLPADDBM.NIKHJKOPHEJ.WorldToScreenPoint(CEJPFMDBNMC().transform.position);
		}
		return Camera.main.WorldToScreenPoint(CEJPFMDBNMC().transform.position);
	}

	public bool PONBPEGOAEM()
	{
		return bindingAction == KOMKEFDIANP.Click;
	}

	public void LDEPLOLALMC(NDLPBGGFIIO.HACJFDKDGEB CIMCFIMFDIM)
	{
		if (actionReference == NDLPBGGFIIO.HACJFDKDGEB.None)
		{
			actionReference = CIMCFIMFDIM;
		}
	}

	public bool HKKFPBKMNLC()
	{
		if (Interaction != null)
		{
			return Interaction is CoButtonInteraction;
		}
		return false;
	}

	private void DMIAKGFDGIH(bool JLDANEKNAAH)
	{
		if (BindRoot is HIDInputBindPage { ActiveMode: CHPMMABNCFI.NavigableGrid } hIDInputBindPage)
		{
			if (hintContainer != null && hIDInputBindPage.Status == MPHHOBGBBKB.Hooked)
			{
				hintContainer.NGADOECMJMP = JLDANEKNAAH;
			}
		}
		else
		{
			hintContainer.NGADOECMJMP = JLDANEKNAAH;
		}
	}
}
