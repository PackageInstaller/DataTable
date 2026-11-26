using Lens.Framework.UI;
using UnityEngine;

[BinderParams(typeof(RectTransform))]
public enum RectTransformBinderWrapAttributeType
{
	anchorMin = 10000,
	anchorMax = 20000,
	anchoredPosition = 30000,
	sizeDelta = 40000,
	pivot = 50000,
	anchoredPosition3D = 60001,
	offsetMin = 70000,
	offsetMax = 80000,
	position = 90001,
	localPosition = 100001,
	eulerAngles = 110001,
	localEulerAngles = 120001,
	right = 130001,
	up = 140001,
	forward = 150001,
	rotation = 160002,
	localRotation = 170002,
	localScale = 180001,
	hasChanged = 190003,
	hierarchyCapacity = 200004,
	rectTransform = 210012
}
