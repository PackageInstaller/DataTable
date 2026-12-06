using UnityEngine;
using UnityEngine.UI;

public class FollowWithScroll : MonoBehaviour
{
	public ScrollRect scrollRect;

	public RectTransform panel;

	private float AIJFCOCOIDE;

	private bool GPOBFODNMMO;

	private RectTransform AJCPPGBMDJO;

	private float IMLHIIEJIML;

	private Vector2 CPHFLLGBONM;

	private float JBMLGDMNKAH;

	private Vector2 HAGCBPBCANE;

	public FollowWithScroll()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void Start()
	{
		if (scrollRect == null)
		{
			Debug.LogError("未指定ScrollRect");
			return;
		}
		AJCPPGBMDJO = transform as RectTransform;
		AJCPPGBMDJO.anchorMax = new Vector2(0.5f, 1f);
		AJCPPGBMDJO.anchorMin = new Vector2(0.5f, 0f);
		AJCPPGBMDJO.pivot = new Vector2(0.5f, 0.5f);
		GPOBFODNMMO = scrollRect.horizontal;
		if (GPOBFODNMMO)
		{
			IMLHIIEJIML = Mathf.Abs(panel.rect.size.x - AJCPPGBMDJO.sizeDelta.x);
		}
		else
		{
			IMLHIIEJIML = Mathf.Abs(panel.rect.size.y - AJCPPGBMDJO.sizeDelta.y);
		}
		AJCPPGBMDJO.anchoredPosition = new Vector2(IMLHIIEJIML / 2f, AJCPPGBMDJO.anchoredPosition.y);
		HAGCBPBCANE = AJCPPGBMDJO.anchoredPosition;
		CPHFLLGBONM = HAGCBPBCANE;
	}

	public void FADKNEGGNHE()
	{
		if (scrollRect == null)
		{
			return;
		}
		float num = (GPOBFODNMMO ? scrollRect.horizontalNormalizedPosition : scrollRect.verticalNormalizedPosition);
		if (num == JBMLGDMNKAH || num - 1f > 0.1f || num - 0f < 0.1f)
		{
			return;
		}
		float num2 = (GPOBFODNMMO ? AJCPPGBMDJO.anchoredPosition.x : AJCPPGBMDJO.anchoredPosition.y);
		if (Mathf.Abs(num2) >= Mathf.Abs(IMLHIIEJIML))
		{
			if (GPOBFODNMMO)
			{
				CPHFLLGBONM.x = ((num2 > 0f) ? (IMLHIIEJIML / 2f) : (0f - IMLHIIEJIML / 2f));
			}
			else
			{
				CPHFLLGBONM.y = ((num2 > 0f) ? (IMLHIIEJIML / 2f) : (0f - IMLHIIEJIML / 2f));
			}
		}
		else if (GPOBFODNMMO)
		{
			CPHFLLGBONM.x = HAGCBPBCANE.x - IMLHIIEJIML * scrollRect.horizontalNormalizedPosition;
			JBMLGDMNKAH = scrollRect.horizontalNormalizedPosition;
		}
		else
		{
			CPHFLLGBONM.y = HAGCBPBCANE.y - IMLHIIEJIML * scrollRect.verticalNormalizedPosition;
			JBMLGDMNKAH = scrollRect.verticalNormalizedPosition;
		}
		AJCPPGBMDJO.anchoredPosition = CPHFLLGBONM;
	}

	private void Update()
	{
		FADKNEGGNHE();
	}
}
