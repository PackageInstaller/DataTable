using UnityEngine;

public class GuideUtils
{
	public static Vector2 CalculationPosition(GridVector gridVector)
	{
		Vector3 worldPoint = MapGridLayout.inst.ToWorldPos(gridVector);
		worldPoint.y++;
		Vector3 vector = RectTransformUtility.WorldToScreenPoint(UIRootCtrl.inst.defaultCamera, worldPoint);
		RectTransform component = UIRootCtrl.inst.defaultCanvas.GetComponent<RectTransform>();
		RectTransformUtility.ScreenPointToLocalPointInRectangle(component, vector, UIRootCtrl.inst.uiCamera, out var localPoint);
		return localPoint;
	}
}
