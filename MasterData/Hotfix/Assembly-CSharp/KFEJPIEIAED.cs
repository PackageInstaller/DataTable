using GF.DarKov;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

internal static class KFEJPIEIAED
{
	public static bool IGINMIAALNL(RectTransform LDOGLMFLAAN, Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		if (LDOGLMFLAAN == null || !LDOGLMFLAAN.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (RectTransformUtility.RectangleContainsScreenPoint(LDOGLMFLAAN, HOCCILHDMBC, PKONBMECNDM))
		{
			return true;
		}
		GridLayoutGroup gridLayoutGroup = ((LDOGLMFLAAN.parent != null) ? LDOGLMFLAAN.parent.GetComponent<GridLayoutGroup>() : null);
		BagVirtualSlotItem component = LDOGLMFLAAN.GetComponent<BagVirtualSlotItem>();
		if ((component == null && (gridLayoutGroup == null || (!gridLayoutGroup.isActiveAndEnabled && LDOGLMFLAAN.GetComponent<LoopGridViewItem>() == null))) || !RectTransformUtility.ScreenPointToLocalPointInRectangle(LDOGLMFLAAN, HOCCILHDMBC, PKONBMECNDM, out var localPoint))
		{
			return false;
		}
		Vector3 localScale = LDOGLMFLAAN.localScale;
		if (Mathf.Approximately(localScale.x, 0f) || Mathf.Approximately(localScale.y, 0f))
		{
			return false;
		}
		Vector2 vector = ((component != null) ? component.BDLCFMBLHMN : gridLayoutGroup.spacing);
		float num = Mathf.Max(0f, vector.x) * 0.5f / Mathf.Abs(localScale.x);
		float num2 = Mathf.Max(0f, vector.y) * 0.5f / Mathf.Abs(localScale.y);
		Rect rect = LDOGLMFLAAN.rect;
		if (localPoint.x >= rect.xMin - num && localPoint.x <= rect.xMax + num && localPoint.y >= rect.yMin - num2)
		{
			return localPoint.y <= rect.yMax + num2;
		}
		return false;
	}
}
