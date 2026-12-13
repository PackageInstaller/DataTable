using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ActiveInputField : InputField
{
	public override void OnPointerDown(PointerEventData _1)
	{
		if (!MayDrag(_1))
		{
			return;
		}
		EventSystem.current.SetSelectedGameObject(gameObject, _1);
		bool flag = isFocused;
		base.OnPointerDown(_1);
		if (TouchScreenKeyboard.isSupported)
		{
			DeactivateInputField();
			OnSelect(_1);
			return;
		}
		if (flag)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(textComponent.rectTransform, _1.position, _1.pressEventCamera, out var localPoint);
			int num = (caretPositionInternal = GetCharacterIndexFromPosition(localPoint) + m_DrawStart);
			caretSelectPositionInternal = num;
		}
		UpdateLabel();
		_1.Use();
	}

	private bool MayDrag(PointerEventData _1)
	{
		if (IsActive() && IsInteractable() && _1.button == PointerEventData.InputButton.Left)
		{
			return m_TextComponent != null;
		}
		return false;
	}
}
