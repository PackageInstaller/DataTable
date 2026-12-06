using System.Collections.Generic;
using UnityEngine;

public class CameraTempleteData
{
	public int id;

	public string Name = string.Empty;

	public float startRate = 0.5f;

	public float minHeight = 10f;

	public float maxHeight = 17f;

	public float minRotate = 55f;

	public float maxRotate = 55f;

	public float minFov = 22f;

	public float maxFov = 22f;

	public bool canDrag = true;

	public int xBoundary = 5;

	public int yBoundary = 2;

	public float minHeightInLookDown = 10f;

	public float maxHeightInLookDown = 20f;

	public AnimationCurve curveHeight = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public AnimationCurve curveRotate = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public AnimationCurve curveFov = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public object Serialize()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("id", (object)id);
		dictionary.set_Item("name", (object)Name);
		dictionary.set_Item("startRate", (object)startRate);
		dictionary.set_Item("minHeight", (object)minHeight);
		dictionary.set_Item("maxHeight", (object)maxHeight);
		dictionary.set_Item("minRotate", (object)minRotate);
		dictionary.set_Item("maxRotate", (object)maxRotate);
		dictionary.set_Item("minFov", (object)minFov);
		dictionary.set_Item("maxFov", (object)maxFov);
		dictionary.set_Item("canDrag", (object)((!canDrag) ? "0" : "1"));
		dictionary.set_Item("xBoundary", (object)xBoundary);
		dictionary.set_Item("yBoundary", (object)yBoundary);
		dictionary.set_Item("minHeightInLookDown", (object)minHeightInLookDown);
		dictionary.set_Item("maxHeightInLookDown", (object)maxHeightInLookDown);
		dictionary.set_Item("curveHeight", (object)WMUtils.CurveToString(curveHeight));
		dictionary.set_Item("curveRotate", (object)WMUtils.CurveToString(curveRotate));
		dictionary.set_Item("curveFov", (object)WMUtils.CurveToString(curveFov));
		return dictionary;
	}

	public void DeSerialize(object dicObj)
	{
		Dictionary<string, object> dictionary = dicObj as Dictionary<string, object>;
		id = int.Parse(dictionary.get_Item("id").ToString());
		Name = dictionary.get_Item("name").ToString();
		startRate = float.Parse(dictionary.get_Item("startRate").ToString());
		minHeight = float.Parse(dictionary.get_Item("minHeight").ToString());
		maxHeight = float.Parse(dictionary.get_Item("maxHeight").ToString());
		minRotate = float.Parse(dictionary.get_Item("minRotate").ToString());
		maxRotate = float.Parse(dictionary.get_Item("maxRotate").ToString());
		minFov = float.Parse(dictionary.get_Item("minFov").ToString());
		maxFov = float.Parse(dictionary.get_Item("maxFov").ToString());
		canDrag = dictionary.get_Item("canDrag").ToString() == "1";
		xBoundary = int.Parse(dictionary.get_Item("xBoundary").ToString());
		yBoundary = int.Parse(dictionary.get_Item("yBoundary").ToString());
		minHeightInLookDown = float.Parse(dictionary.get_Item("minHeightInLookDown").ToString());
		maxHeightInLookDown = float.Parse(dictionary.get_Item("maxHeightInLookDown").ToString());
		curveHeight = WMUtils.StringToCurve(dictionary.get_Item("curveHeight").ToString());
		curveRotate = WMUtils.StringToCurve(dictionary.get_Item("curveRotate").ToString());
		curveFov = WMUtils.StringToCurve(dictionary.get_Item("curveFov").ToString());
	}
}
