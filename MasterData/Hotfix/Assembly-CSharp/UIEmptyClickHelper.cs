using System;
using CommonFrameWork;
using UnityEngine;

public class UIEmptyClickHelper : MonoBehaviour
{
	private Action OELBEKBKHBJ;

	public RectTransform targetPanel;

	public UIEmptyClickHelper()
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

	private bool HFGMCMCODMG(Vector2 IGMLPMEPABC)
	{
		Camera cam = Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA;
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(targetPanel, IGMLPMEPABC, cam, out var localPoint))
		{
			return false;
		}
		return targetPanel.rect.Contains(localPoint);
	}

	private void Update()
	{
		if (targetPanel == null)
		{
			return;
		}
		if (Input.GetMouseButtonDown(0) && !HFGMCMCODMG(Input.mousePosition))
		{
			OELBEKBKHBJ?.Invoke();
		}
		else
		{
			if (Input.touchCount <= 0)
			{
				return;
			}
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (touch.phase == TouchPhase.Began && !HFGMCMCODMG(touch.position))
				{
					OELBEKBKHBJ?.Invoke();
					break;
				}
			}
		}
	}

	public void CLDHMDLKHHP(Action JJKNCOLEFOO)
	{
		OELBEKBKHBJ = JJKNCOLEFOO;
	}

	private void OnEnable()
	{
		if (targetPanel == null)
		{
			targetPanel = GetComponent<RectTransform>();
		}
	}
}
