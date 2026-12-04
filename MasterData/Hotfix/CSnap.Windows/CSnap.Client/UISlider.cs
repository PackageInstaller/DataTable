using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CSnap.Client;

[AddComponentMenu("UI/UISlider", 54)]
[ExecuteInEditMode]
public class UISlider : Slider
{
	private UIDoTween m_uiDoTween;

	public bool multiTouch;

	private int? currentTouchId;

	public UIDoTween UIDoTween
	{
		get
		{
			if (m_uiDoTween == null)
			{
				m_uiDoTween = GetComponent<UIDoTween>();
			}
			return m_uiDoTween;
		}
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		if (!multiTouch)
		{
			if (currentTouchId.HasValue)
			{
				return;
			}
			currentTouchId = eventData.pointerId;
		}
		base.OnPointerDown(eventData);
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		if (multiTouch || !currentTouchId.HasValue || eventData.pointerId == currentTouchId)
		{
			base.OnPointerUp(eventData);
			base.OnPointerExit(eventData);
		}
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		if (multiTouch || !currentTouchId.HasValue || eventData.pointerId == -1 || !currentTouchId.HasValue || eventData.pointerId == currentTouchId)
		{
			base.OnPointerEnter(eventData);
		}
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		if (multiTouch || !currentTouchId.HasValue || eventData.pointerId == -1 || !currentTouchId.HasValue || eventData.pointerId == currentTouchId)
		{
			base.OnPointerExit(eventData);
			currentTouchId = null;
		}
	}

	protected override void InstantClearState()
	{
		base.InstantClearState();
		if (transition == Transition.Animation)
		{
			TriggerAnimation(animationTriggers.normalTrigger);
		}
	}

	protected override void DoStateTransition(SelectionState state, bool instant)
	{
		base.DoStateTransition(state, instant);
		TriggerAnimation(state switch
		{
			SelectionState.Normal => animationTriggers.normalTrigger, 
			SelectionState.Highlighted => animationTriggers.highlightedTrigger, 
			SelectionState.Pressed => animationTriggers.pressedTrigger, 
			SelectionState.Selected => animationTriggers.selectedTrigger, 
			SelectionState.Disabled => animationTriggers.disabledTrigger, 
			_ => string.Empty, 
		});
	}

	private void TriggerAnimation(string triggername)
	{
		if (transition == Transition.Animation && !string.IsNullOrEmpty(triggername) && (!(animator != null) || !animator.isActiveAndEnabled) && UIDoTween != null && UIDoTween.enabled)
		{
			UIDoTween.PlayAnimation(triggername);
		}
	}
}
