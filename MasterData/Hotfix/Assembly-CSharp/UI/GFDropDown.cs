using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI;

public class GFDropDown : Dropdown
{
	private ScrollRect BHIFKJAJKLK;

	public override void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		base.OnPointerClick(IKDKPBFGCLO);
		HOHKEHNFLML();
	}

	private void HOHKEHNFLML()
	{
		if (options != null && value >= 0 && value < options.Count)
		{
			if (BHIFKJAJKLK == null)
			{
				BHIFKJAJKLK = GetComponentInChildren<ScrollRect>();
			}
			if (!(BHIFKJAJKLK == null) && !(BHIFKJAJKLK.content == null))
			{
				float y = BHIFKJAJKLK.content.rect.size.y / (float)options.Count * (float)value;
				Vector2 anchoredPosition = BHIFKJAJKLK.content.anchoredPosition;
				anchoredPosition.y = y;
				BHIFKJAJKLK.content.anchoredPosition = anchoredPosition;
			}
		}
	}

	public override void OnSubmit(BaseEventData IKDKPBFGCLO)
	{
		base.OnSubmit(IKDKPBFGCLO);
		HOHKEHNFLML();
	}
}
