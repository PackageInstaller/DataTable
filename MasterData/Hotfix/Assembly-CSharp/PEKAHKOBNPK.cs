using UnityEngine;
using UnityEngine.UI;

internal sealed class PEKAHKOBNPK
{
	private readonly RectTransform GKALHOKINIG;

	private readonly RectTransform IJJLHLBHBCD;

	private readonly RectTransform FCCAIMEGIKH;

	private readonly Camera EACOILHKGIO;

	private readonly Vector2 OIDFPFJLJOD;

	private readonly Vector2 BIFIGLAIBIG;

	private readonly Vector2 FOEBHBOIICE;

	private readonly Vector2 OCABNEHMGKM;

	private readonly Vector3 ANHPOKGCAOI;

	private readonly Quaternion IBMIHIDMIMH;

	private readonly Vector3 PHKKOOHLKMI;

	private readonly Vector3[] FCALHPLEJPK = new Vector3[4];

	public Vector2 EEPHENCNJJH
	{
		get
		{
			if (!(GKALHOKINIG != null))
			{
				return Vector2.zero;
			}
			return RectTransformUtility.WorldToScreenPoint(EACOILHKGIO, GKALHOKINIG.position);
		}
	}

	public bool JMPLOKLEKDA(Vector2 HOCCILHDMBC)
	{
		if (GKALHOKINIG == null || FCCAIMEGIKH == null || Screen.width <= 0 || Screen.height <= 0)
		{
			return false;
		}
		Rect rect = BDHBDNAJODE(FCCAIMEGIKH);
		Rect safeArea = Screen.safeArea;
		float num = Mathf.Max(rect.xMin, safeArea.xMin, (float)Screen.width * 0.5f);
		float num2 = Mathf.Min(rect.xMax, safeArea.xMax, Screen.width);
		float num3 = Mathf.Max(rect.yMin, safeArea.yMin, 0f);
		float num4 = Mathf.Min(rect.yMax, safeArea.yMax, Screen.height);
		Rect rect2 = BDHBDNAJODE(GKALHOKINIG);
		Vector2 vector = EEPHENCNJJH;
		Vector2 vector2 = rect2.min - vector;
		Vector2 vector3 = rect2.max - vector;
		float num5 = num - vector2.x;
		float num6 = num2 - vector3.x;
		float num7 = num3 - vector2.y;
		float num8 = num4 - vector3.y;
		if (num5 > num6 || num7 > num8)
		{
			return false;
		}
		Vector2 vector4 = new Vector2(Mathf.Clamp(HOCCILHDMBC.x, num5, num6), Mathf.Clamp(HOCCILHDMBC.y, num7, num8));
		Vector2 vector5 = RectTransformUtility.WorldToScreenPoint(EACOILHKGIO, IJJLHLBHBCD.position);
		Vector2 screenPoint = vector4 - (vector - vector5);
		if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(FCCAIMEGIKH, screenPoint, EACOILHKGIO, out var worldPoint))
		{
			return false;
		}
		Vector3 localPosition = IJJLHLBHBCD.localPosition;
		Vector3 localPosition2 = FCCAIMEGIKH.InverseTransformPoint(worldPoint);
		localPosition2.z = localPosition.z;
		IJJLHLBHBCD.localPosition = localPosition2;
		return true;
	}

	internal static RectTransform DADNGOEAIIJ(GFButton IGFOELMFLOP)
	{
		Transform transform = IGFOELMFLOP.transform;
		while (transform != null)
		{
			UIContainer component = transform.GetComponent<UIContainer>();
			RectTransform rectTransform = transform as RectTransform;
			if (rectTransform != null && component != null && component.JMMBMPEOOIA() == IGFOELMFLOP)
			{
				return rectTransform;
			}
			transform = transform.parent;
		}
		return IGFOELMFLOP.transform as RectTransform;
	}

	private Rect BDHBDNAJODE(RectTransform IEELGIJIDAL)
	{
		IEELGIJIDAL.GetWorldCorners(FCALHPLEJPK);
		Vector2 lhs2;
		Vector2 lhs = (lhs2 = RectTransformUtility.WorldToScreenPoint(EACOILHKGIO, FCALHPLEJPK[0]));
		for (int i = 1; i < FCALHPLEJPK.Length; i++)
		{
			Vector2 rhs = RectTransformUtility.WorldToScreenPoint(EACOILHKGIO, FCALHPLEJPK[i]);
			lhs2 = Vector2.Min(lhs2, rhs);
			lhs = Vector2.Max(lhs, rhs);
		}
		return Rect.MinMaxRect(lhs2.x, lhs2.y, lhs.x, lhs.y);
	}

	public PEKAHKOBNPK(GFButton IGFOELMFLOP)
	{
		GKALHOKINIG = ((IGFOELMFLOP != null) ? (IGFOELMFLOP.transform as RectTransform) : null);
		if (!(GKALHOKINIG == null))
		{
			IJJLHLBHBCD = DADNGOEAIIJ(IGFOELMFLOP);
			FCCAIMEGIKH = IJJLHLBHBCD.parent as RectTransform;
			Canvas componentInParent = GKALHOKINIG.GetComponentInParent<Canvas>();
			EACOILHKGIO = ((componentInParent != null && componentInParent.renderMode != RenderMode.ScreenSpaceOverlay) ? componentInParent.worldCamera : null);
			OIDFPFJLJOD = IJJLHLBHBCD.anchorMin;
			BIFIGLAIBIG = IJJLHLBHBCD.anchorMax;
			FOEBHBOIICE = IJJLHLBHBCD.pivot;
			OCABNEHMGKM = IJJLHLBHBCD.sizeDelta;
			ANHPOKGCAOI = IJJLHLBHBCD.anchoredPosition3D;
			IBMIHIDMIMH = IJJLHLBHBCD.localRotation;
			PHKKOOHLKMI = IJJLHLBHBCD.localScale;
		}
	}

	public void OPDOCILJJFB()
	{
		if (!(IJJLHLBHBCD == null))
		{
			IJJLHLBHBCD.anchorMin = OIDFPFJLJOD;
			IJJLHLBHBCD.anchorMax = BIFIGLAIBIG;
			IJJLHLBHBCD.pivot = FOEBHBOIICE;
			IJJLHLBHBCD.sizeDelta = OCABNEHMGKM;
			IJJLHLBHBCD.localRotation = IBMIHIDMIMH;
			IJJLHLBHBCD.localScale = PHKKOOHLKMI;
			IJJLHLBHBCD.anchoredPosition3D = ANHPOKGCAOI;
		}
	}
}
