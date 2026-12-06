using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GFPSHighlight : Selectable
{
	public IHEGLFCKHKN gamepadSelection = IHEGLFCKHKN.Highlighted;

	public RectTransform otherHighlightTrans;

	public RectTransform GamepadForeground;

	private Action FJHGEGFHKDG;

	private Action NNGHAKFJLEI;

	protected void NCKIFHEMDHG(SelectionState DCNCKLOKFJM, bool GHOJGGIOPBM)
	{
		if (gameObject.activeInHierarchy)
		{
			string pEABOCBIEPH = DCNCKLOKFJM switch
			{
				SelectionState.Normal => animationTriggers.normalTrigger, 
				SelectionState.Highlighted => animationTriggers.highlightedTrigger, 
				SelectionState.Pressed => animationTriggers.pressedTrigger, 
				SelectionState.Selected => animationTriggers.selectedTrigger, 
				SelectionState.Disabled => animationTriggers.disabledTrigger, 
				_ => string.Empty, 
			};
			switch (transition)
			{
			case Transition.Animation:
				NJKOAFMKJDJ(pEABOCBIEPH);
				break;
			case Transition.ColorTint:
			case Transition.SpriteSwap:
				break;
			}
		}
	}

	public override void OnPointerEnter(PointerEventData IKDKPBFGCLO)
	{
		base.OnPointerEnter(IKDKPBFGCLO);
		FJHGEGFHKDG?.Invoke();
	}

	private void NJKOAFMKJDJ(string PEABOCBIEPH)
	{
	}

	protected override void DoStateTransition(SelectionState DCNCKLOKFJM, bool GHOJGGIOPBM)
	{
		if (HOKJLPADDBM.FBOEBPJGJEM)
		{
			CHMIBHKLGIM(DCNCKLOKFJM, GHOJGGIOPBM);
		}
	}

	protected override void OnEnable()
	{
		navigation = new Navigation
		{
			mode = Navigation.Mode.None
		};
		base.OnEnable();
	}

	public void OBDCMCFKGJD(Action EKKHGACDHMG)
	{
		FJHGEGFHKDG = EKKHGACDHMG;
	}

	public override void OnPointerExit(PointerEventData IKDKPBFGCLO)
	{
		base.OnPointerExit(IKDKPBFGCLO);
		NNGHAKFJLEI?.Invoke();
	}

	protected void CHMIBHKLGIM(SelectionState DCNCKLOKFJM, bool GHOJGGIOPBM)
	{
		if (DCNCKLOKFJM == SelectionState.Highlighted || DCNCKLOKFJM == SelectionState.Selected)
		{
			if (gamepadSelection == IHEGLFCKHKN.Disabled)
			{
				NCKIFHEMDHG(SelectionState.Disabled, GHOJGGIOPBM);
			}
			else if (gamepadSelection == IHEGLFCKHKN.Other)
			{
				NCKIFHEMDHG(SelectionState.Normal, GHOJGGIOPBM);
				otherHighlightTrans.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				NCKIFHEMDHG(DCNCKLOKFJM, GHOJGGIOPBM);
			}
		}
		else
		{
			if (otherHighlightTrans != null && otherHighlightTrans.gameObject.activeInHierarchy)
			{
				otherHighlightTrans.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			NCKIFHEMDHG(DCNCKLOKFJM, GHOJGGIOPBM);
		}
	}

	public void AIHKOCFPDLE(Action EKKHGACDHMG)
	{
		NNGHAKFJLEI = EKKHGACDHMG;
	}
}
