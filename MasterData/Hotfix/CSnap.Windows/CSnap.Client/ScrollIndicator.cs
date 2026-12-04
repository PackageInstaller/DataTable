#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class ScrollIndicator : AUIItemView
{
	[Header("References")]
	public ScrollRect scrollRect;

	public GameObject bottomIndicator;

	[Header("Settings")]
	public float bottomThreshold = 0.05f;

	protected override void OnOpen()
	{
		if (scrollRect == null)
		{
			CSnapLogInstance.Error("ScrollIndicator  没有赋值 " + gameObject.name);
			return;
		}
		scrollRect.onValueChanged.AddListener(OnScrollValueChanged);
		CheckScrollState();
	}

	protected override void OnClose()
	{
		if (scrollRect != null)
		{
			scrollRect.onValueChanged.RemoveListener(OnScrollValueChanged);
		}
	}

	private void OnScrollValueChanged(Vector2 position)
	{
		CheckScrollState();
	}

	private void CheckScrollState()
	{
		if (!(scrollRect == null) && !(scrollRect.content == null))
		{
			bool flag = CanScrollVertically();
			bool flag2 = scrollRect.verticalNormalizedPosition <= bottomThreshold;
			if (bottomIndicator != null)
			{
				bottomIndicator.SetActive(flag && !flag2);
			}
		}
	}

	private bool CanScrollVertically()
	{
		if (scrollRect.content == null)
		{
			return false;
		}
		RectTransform rectTransform = scrollRect.viewport ?? ((RectTransform)scrollRect.transform);
		return scrollRect.content.rect.height > rectTransform.rect.height;
	}

	public void Refresh()
	{
		CheckScrollState();
	}
}
