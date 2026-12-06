using UnityEngine;

namespace Utage;

public class AdvCGWindowLayout : AdvUguiWindowLayout
{
	public RectTransform blackBorder;

	public RectTransform contentRoot;

	public override void ChangeStyle(int style)
	{
		blackBorder.gameObject.SetActive(style == 1);
		int num = ((style == 1) ? 74 : 44);
		contentRoot.sizeDelta = new Vector2(contentRoot.sizeDelta.x, -num);
		contentRoot.anchoredPosition = new Vector2(contentRoot.anchoredPosition.x, num);
	}
}
