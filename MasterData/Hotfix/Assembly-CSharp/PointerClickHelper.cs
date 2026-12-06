using System;
using CommonFrameWork;
using UnityEngine;

public class PointerClickHelper : MonoBehaviour
{
	public bool isInSelf;

	private Action OBCBPFPFOEO;

	private GameObject IPPINOBEGBE;

	private Camera CHDILGJOOFN;

	public static PointerClickHelper GMBACJEEACH(GameObject PJIBLJBPEAO, Action JJKNCOLEFOO = null, GameObject IPPINOBEGBE = null)
	{
		if (PJIBLJBPEAO != null)
		{
			PointerClickHelper component = null;
			if (!PJIBLJBPEAO.TryGetComponent<PointerClickHelper>(out component))
			{
				component = PJIBLJBPEAO.gameObject.AddComponent<PointerClickHelper>();
			}
			component.OBCBPFPFOEO = JJKNCOLEFOO;
			component.IPPINOBEGBE = IPPINOBEGBE;
			Canvas rootCanvas = PJIBLJBPEAO.GetComponentInParent<Canvas>().rootCanvas;
			if (rootCanvas != null)
			{
				component.CHDILGJOOFN = rootCanvas.worldCamera;
			}
			return component;
		}
		return null;
	}

	private void Update()
	{
		if (!Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD)
		{
			if (GFInput.GetMouseButtonDown(0))
			{
				JCFOHGPFPIK();
			}
			if (GFInput.GetMouseButtonUp(0) && !isInSelf && OBCBPFPFOEO != null)
			{
				OBCBPFPFOEO();
			}
		}
	}

	public void JCFOHGPFPIK()
	{
		if (IPPINOBEGBE != null && IPPINOBEGBE.activeSelf)
		{
			RectTransform rectTransform = IPPINOBEGBE.transform as RectTransform;
			Vector2 localPoint = Vector2.zero;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, GFInput.mousePosition, CHDILGJOOFN, out localPoint))
			{
				isInSelf = rectTransform.rect.Contains(localPoint);
			}
		}
	}

	private void OnDestroy()
	{
		OBCBPFPFOEO = null;
	}

	public PointerClickHelper()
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
}
