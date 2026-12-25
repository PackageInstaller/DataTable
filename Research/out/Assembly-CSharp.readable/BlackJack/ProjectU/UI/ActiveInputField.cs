using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ActiveInputField : InputField
{
	public override void OnPointerDown(PointerEventData p1)
	{
		if (!MayDrag(p1))
		{
			return;
		}
		EventSystem.current.SetSelectedGameObject(gameObject, p1);
		bool flag = isFocused;
		base.OnPointerDown(p1);
		if (TouchScreenKeyboard.isSupported)
		{
			DeactivateInputField();
			OnSelect(p1);
			return;
		}
		if (flag)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(textComponent.rectTransform, p1.position, p1.pressEventCamera, out var localPoint);
			int num = (caretPositionInternal = GetCharacterIndexFromPosition(localPoint) + m_DrawStart);
			caretSelectPositionInternal = num;
		}
		UpdateLabel();
		p1.Use();
	}

	private bool MayDrag(PointerEventData p1)
	{
		if (IsActive() && IsInteractable() && p1.button == PointerEventData.InputButton.Left)
		{
			return m_TextComponent != null;
		}
		return false;
	}
}
