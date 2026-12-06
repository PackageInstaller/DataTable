using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class HIDDebugGamepadMouse : MonoBehaviour
{
	private Canvas ABDMLPHPMIP;

	private Image IFIDGECAMFF;

	public HIDDebugGamepadMouse()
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

	public void DJBAFBFAGNB()
	{
		IFIDGECAMFF = Singleton<JIHMNDGPNMF>.Instance.GFALCPLCNLP(ABDMLPHPMIP.transform).GetComponentInChildren<Image>();
		IFIDGECAMFF.gameObject.layer = LayerMask.NameToLayer("UI");
		IFIDGECAMFF.sprite = null;
		IFIDGECAMFF.material = null;
		IFIDGECAMFF.rectTransform.anchoredPosition = Vector2.zero;
		IFIDGECAMFF.rectTransform.localScale = Vector3.one;
		IFIDGECAMFF.rectTransform.localRotation = Quaternion.identity;
	}

	private void Awake()
	{
		GameObject gameObject = new GameObject("GamepadVirtualCursorCanvas");
		gameObject.layer = LayerMask.NameToLayer("UI");
		gameObject.transform.parent = transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		ABDMLPHPMIP = gameObject.AddComponent<Canvas>();
		gameObject.AddComponent<GraphicRaycaster>();
		gameObject.AddComponent<CanvasScaler>();
		ABDMLPHPMIP.renderMode = RenderMode.ScreenSpaceOverlay;
		ABDMLPHPMIP.sortingOrder = 3000;
	}
}
