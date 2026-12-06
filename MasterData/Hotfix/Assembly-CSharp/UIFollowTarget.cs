using UnityEngine;

public class UIFollowTarget : MonoBehaviour
{
	public Transform target;

	public Camera worldCamera;

	private RectTransform FGIMJDNHOCC;

	private RectTransform AJCPPGBMDJO;

	private void LateUpdate()
	{
		if (target == null)
		{
			gameObject.SetActive(value: false);
			return;
		}
		Vector3 vector = worldCamera.WorldToScreenPoint(target.position);
		if (vector.z < 0f)
		{
			gameObject.SetActive(value: false);
			return;
		}
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(FGIMJDNHOCC, vector, worldCamera, out var localPoint);
		AJCPPGBMDJO.anchoredPosition = localPoint;
	}

	private void Awake()
	{
		AJCPPGBMDJO = GetComponent<RectTransform>();
		FGIMJDNHOCC = GetComponentInParent<Canvas>().GetComponent<RectTransform>();
	}

	public void MLCBIPNBJLE(Transform EBNDHEBDIBK)
	{
		target = EBNDHEBDIBK;
	}

	public UIFollowTarget()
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
