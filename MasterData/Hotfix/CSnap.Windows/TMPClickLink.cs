using CSnap.Client;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class TMPClickLink : UIComponentBase, IPointerClickHandler, IEventSystemHandler
{
	public TextMeshProUGUI text;

	public override void OnOpen()
	{
		if (TryGetComponent<UITextMeshPro>(out var component))
		{
			text = component;
			component.raycastTarget = true;
		}
		Signals.Get<OpenURLInGame>().AddListener(OpenUrlInGame);
	}

	public override void OnClose()
	{
		base.OnClose();
		Signals.Get<OpenURLInGame>().RemoveListener(OpenUrlInGame);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		int num = TMP_TextUtilities.FindIntersectingLink(text, Input.mousePosition, eventData.pressEventCamera);
		if (num > -1)
		{
			TMP_LinkInfo tMP_LinkInfo = text.textInfo.linkInfo[num];
			RectTransformUtility.ScreenPointToLocalPointInRectangle(text.rectTransform, eventData.position, eventData.pressEventCamera, out var _);
			Signals.Get<UI_TMPLink_Clicked>().Dispatch(tMP_LinkInfo.GetLinkID());
		}
	}

	private void OpenUrlInGame(string url)
	{
		if (!string.IsNullOrEmpty(url))
		{
			PlatformAPI.OpenWeb(url);
		}
	}
}
