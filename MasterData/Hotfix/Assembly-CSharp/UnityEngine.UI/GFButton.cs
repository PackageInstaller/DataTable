using System;
using System.Runtime.CompilerServices;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace UnityEngine.UI;

public class GFButton : Button
{
	[Serializable]
	public class ButtonHighlightedEvent : UnityEvent
	{
	}

	[Serializable]
	public class ButtonDeHighlightedEvent : UnityEvent
	{
	}

	[CompilerGenerated]
	private ButtonHighlightedEvent AEBJDFJNFOL__BackingField = new ButtonHighlightedEvent();

	[CompilerGenerated]
	private ButtonDeHighlightedEvent KBACIMIMKGJ__BackingField = new ButtonDeHighlightedEvent();

	[CompilerGenerated]
	private UnityEvent CNPPKHCHMLJ__BackingField = new UnityEvent();

	[CompilerGenerated]
	private UnityEvent AMHMGIFBJLL__BackingField = new UnityEvent();

	[CompilerGenerated]
	private UnityEvent JJELBOHEDMO__BackingField = new UnityEvent();

	[CompilerGenerated]
	private UnityEvent NLOKDECAMKA__BackingField = new UnityEvent();

	public IHEGLFCKHKN gamepadSelection = IHEGLFCKHKN.Highlighted;

	public RectTransform otherHighlightTrans;

	public RectTransform GamepadForeground;

	public bool enableCloseSelect;

	public ButtonHighlightedEvent MEJCKLNFGFB
	{
		[CompilerGenerated]
		get
		{
			return AEBJDFJNFOL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AEBJDFJNFOL__BackingField = value;
		}
	}

	public ButtonDeHighlightedEvent DFIEDCAALBN
	{
		[CompilerGenerated]
		get
		{
			return KBACIMIMKGJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KBACIMIMKGJ__BackingField = value;
		}
	}

	public UnityEvent KNAIEHMMJBM
	{
		[CompilerGenerated]
		get
		{
			return CNPPKHCHMLJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CNPPKHCHMLJ__BackingField = value;
		}
	}

	public UnityEvent FEKHJKFFPAE
	{
		[CompilerGenerated]
		get
		{
			return AMHMGIFBJLL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AMHMGIFBJLL__BackingField = value;
		}
	}

	public UnityEvent JMEGNLBOCJG
	{
		[CompilerGenerated]
		get
		{
			return JJELBOHEDMO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JJELBOHEDMO__BackingField = value;
		}
	}

	public UnityEvent HGLPLLCIFCM
	{
		[CompilerGenerated]
		get
		{
			return NLOKDECAMKA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NLOKDECAMKA__BackingField = value;
		}
	}

	protected void GIEODCPDLHP(string PEABOCBIEPH)
	{
		if (transition == Transition.Animation && !(animator == null) && animator.isActiveAndEnabled && animator.hasBoundPlayables && !string.IsNullOrEmpty(PEABOCBIEPH))
		{
			animator.ResetTrigger(animationTriggers.normalTrigger);
			animator.ResetTrigger(animationTriggers.highlightedTrigger);
			animator.ResetTrigger(animationTriggers.pressedTrigger);
			animator.ResetTrigger(animationTriggers.selectedTrigger);
			animator.ResetTrigger(animationTriggers.disabledTrigger);
			animator.SetTrigger(PEABOCBIEPH);
		}
	}

	protected override void DoStateTransition(SelectionState DCNCKLOKFJM, bool GHOJGGIOPBM)
	{
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile && DCNCKLOKFJM == SelectionState.Highlighted)
		{
			base.DoStateTransition(SelectionState.Normal, GHOJGGIOPBM);
			return;
		}
		if (GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.Mobile && HOKJLPADDBM.FBOEBPJGJEM)
		{
			CHMIBHKLGIM(DCNCKLOKFJM, GHOJGGIOPBM);
		}
		base.DoStateTransition(DCNCKLOKFJM, GHOJGGIOPBM);
	}

	public void LIBEDOBEFKF()
	{
		onClick.RemoveAllListeners();
		MHCKECCEIAH.DCCGIKDBLPO(this).MODICEEOPPK();
		ButtonSoundController[] components = gameObject.GetComponents<ButtonSoundController>();
		if (components == null || components.Length == 0)
		{
			return;
		}
		ButtonSoundController[] array = components;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].IsGFButton)
			{
				KNAIEHMMJBM.RemoveAllListeners();
				FEKHJKFFPAE.RemoveAllListeners();
				JMEGNLBOCJG.RemoveAllListeners();
				HGLPLLCIFCM.RemoveAllListeners();
				break;
			}
		}
		array = components;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Start();
		}
	}

	public override void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		base.OnPointerUp(IKDKPBFGCLO);
		HGLPLLCIFCM?.Invoke();
	}

	protected void JFFGKJNMMPO(SelectionState DCNCKLOKFJM, bool GHOJGGIOPBM)
	{
		Color color;
		Sprite hGLCFDFNGPA;
		string pEABOCBIEPH;
		switch (DCNCKLOKFJM)
		{
		case SelectionState.Normal:
			color = colors.normalColor;
			hGLCFDFNGPA = null;
			pEABOCBIEPH = animationTriggers.normalTrigger;
			break;
		case SelectionState.Highlighted:
			color = colors.highlightedColor;
			hGLCFDFNGPA = spriteState.highlightedSprite;
			pEABOCBIEPH = animationTriggers.highlightedTrigger;
			break;
		case SelectionState.Pressed:
			color = colors.pressedColor;
			hGLCFDFNGPA = spriteState.pressedSprite;
			pEABOCBIEPH = animationTriggers.pressedTrigger;
			break;
		case SelectionState.Selected:
			color = colors.selectedColor;
			hGLCFDFNGPA = spriteState.selectedSprite;
			pEABOCBIEPH = animationTriggers.selectedTrigger;
			break;
		case SelectionState.Disabled:
			color = colors.disabledColor;
			hGLCFDFNGPA = spriteState.disabledSprite;
			pEABOCBIEPH = animationTriggers.disabledTrigger;
			break;
		default:
			color = Color.black;
			hGLCFDFNGPA = null;
			pEABOCBIEPH = string.Empty;
			break;
		}
		switch (transition)
		{
		case Transition.ColorTint:
			FFPKJHIMEDJ(color * colors.colorMultiplier, GHOJGGIOPBM);
			break;
		case Transition.SpriteSwap:
			AJPCPICFJAK(hGLCFDFNGPA);
			break;
		case Transition.Animation:
			GIEODCPDLHP(pEABOCBIEPH);
			break;
		}
	}

	public override void OnSelect(BaseEventData IKDKPBFGCLO)
	{
		Transform[] componentsInChildren = base.transform.GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.name == "Cast")
			{
				transform.localScale = new Vector3(1.05f, 1.05f, 1.05f);
				break;
			}
		}
	}

	public override void OnSubmit(BaseEventData IKDKPBFGCLO)
	{
	}

	public override void OnPointerEnter(PointerEventData IKDKPBFGCLO)
	{
		bool flag = currentSelectionState == SelectionState.Highlighted;
		base.OnPointerEnter(IKDKPBFGCLO);
		if (flag && currentSelectionState != SelectionState.Highlighted)
		{
			DFIEDCAALBN.Invoke();
		}
		else if (!flag && currentSelectionState == SelectionState.Highlighted)
		{
			MEJCKLNFGFB.Invoke();
		}
		KNAIEHMMJBM.Invoke();
	}

	protected void AJPCPICFJAK(Sprite HGLCFDFNGPA)
	{
		if (!(image == null))
		{
			image.overrideSprite = HGLCFDFNGPA;
		}
	}

	protected void FFPKJHIMEDJ(Color CEICNFEMBLF, bool GHOJGGIOPBM)
	{
		if (!(targetGraphic == null))
		{
			targetGraphic.CrossFadeColor(CEICNFEMBLF, GHOJGGIOPBM ? 0f : colors.fadeDuration, ignoreTimeScale: true, useAlpha: true);
		}
	}

	public void MADLFDAGOMO(BaseEventData IKDKPBFGCLO)
	{
		base.OnSubmit(IKDKPBFGCLO);
	}

	protected void CHMIBHKLGIM(SelectionState DCNCKLOKFJM, bool GHOJGGIOPBM)
	{
		if (DCNCKLOKFJM == SelectionState.Highlighted || DCNCKLOKFJM == SelectionState.Selected)
		{
			if (gamepadSelection == IHEGLFCKHKN.Disabled)
			{
				base.DoStateTransition(SelectionState.Disabled, GHOJGGIOPBM);
			}
			else if (gamepadSelection == IHEGLFCKHKN.Other)
			{
				base.DoStateTransition(SelectionState.Normal, GHOJGGIOPBM);
				otherHighlightTrans.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				base.DoStateTransition(DCNCKLOKFJM, GHOJGGIOPBM);
			}
		}
		else
		{
			if (otherHighlightTrans != null && otherHighlightTrans.gameObject.activeInHierarchy)
			{
				otherHighlightTrans.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			base.DoStateTransition(DCNCKLOKFJM, GHOJGGIOPBM);
		}
	}

	public override void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		base.OnPointerDown(IKDKPBFGCLO);
		FEKHJKFFPAE.Invoke();
	}

	public void MKMPBNJLFBB(bool BBIDFCCAKMM)
	{
		if (!enableCloseSelect || !NCLIFGJMABN.HMPIAHGAOHN())
		{
			return;
		}
		if (BBIDFCCAKMM)
		{
			if (gamepadSelection == IHEGLFCKHKN.Disabled)
			{
				JFFGKJNMMPO(SelectionState.Disabled, GHOJGGIOPBM: true);
			}
			else if (gamepadSelection == IHEGLFCKHKN.Other)
			{
				JFFGKJNMMPO(SelectionState.Normal, GHOJGGIOPBM: true);
				otherHighlightTrans.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				JFFGKJNMMPO(SelectionState.Highlighted, GHOJGGIOPBM: true);
			}
		}
		else
		{
			if (otherHighlightTrans != null && otherHighlightTrans.gameObject.activeInHierarchy)
			{
				otherHighlightTrans.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			JFFGKJNMMPO(SelectionState.Normal, GHOJGGIOPBM: true);
		}
	}

	public override void OnPointerExit(PointerEventData IKDKPBFGCLO)
	{
		base.OnPointerExit(IKDKPBFGCLO);
		JMEGNLBOCJG.Invoke();
	}

	public override void OnDeselect(BaseEventData IKDKPBFGCLO)
	{
		Transform[] componentsInChildren = base.transform.GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.name == "Cast")
			{
				transform.localScale = Vector3.one;
				break;
			}
		}
	}
}
