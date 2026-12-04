using CSnap.Client;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Hyperlink : UIComponentBase, IPointerClickHandler, IEventSystemHandler
{
	public TextMeshProUGUI text;

	public override void OnOpen()
	{
		if (TryGetComponent<UITextMeshPro>(out var component))
		{
			text = component;
			component.raycastTarget = true;
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		int num = TMP_TextUtilities.FindIntersectingLink(text, Input.mousePosition, eventData.pressEventCamera);
		if (num > -1)
		{
			TMP_LinkInfo tMP_LinkInfo = text.textInfo.linkInfo[num];
			RectTransformUtility.ScreenPointToLocalPointInRectangle(text.rectTransform, eventData.position, eventData.pressEventCamera, out var _);
			Application.OpenURL(tMP_LinkInfo.GetLinkID());
		}
	}
}
