using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(RectTransform))]
public class RectTransformBinder : BinderBase
{
	public enum AttributeType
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

	public override void SetVector2(Object mono, int linkerType, Vector2 value)
	{
		base.SetVector2(mono, linkerType, value);
		if (!(mono == null))
		{
			RectTransform rectTransform = mono as RectTransform;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.anchorMin:
				rectTransform.anchorMin = value;
				break;
			case AttributeType.anchorMax:
				rectTransform.anchorMax = value;
				break;
			case AttributeType.anchoredPosition:
				rectTransform.anchoredPosition = value;
				break;
			case AttributeType.sizeDelta:
				rectTransform.sizeDelta = value;
				break;
			case AttributeType.pivot:
				rectTransform.pivot = value;
				break;
			case AttributeType.offsetMin:
				rectTransform.offsetMin = value;
				break;
			case AttributeType.offsetMax:
				rectTransform.offsetMax = value;
				break;
			}
		}
	}

	public override void SetVector3(Object mono, int linkerType, Vector3 value)
	{
		base.SetVector3(mono, linkerType, value);
		if (!(mono == null))
		{
			RectTransform rectTransform = mono as RectTransform;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.anchoredPosition3D:
				rectTransform.anchoredPosition3D = value;
				break;
			case AttributeType.position:
				rectTransform.position = value;
				break;
			case AttributeType.localPosition:
				rectTransform.localPosition = value;
				break;
			case AttributeType.eulerAngles:
				rectTransform.eulerAngles = value;
				break;
			case AttributeType.localEulerAngles:
				rectTransform.localEulerAngles = value;
				break;
			case AttributeType.right:
				rectTransform.right = value;
				break;
			case AttributeType.up:
				rectTransform.up = value;
				break;
			case AttributeType.forward:
				rectTransform.forward = value;
				break;
			case AttributeType.localScale:
				rectTransform.localScale = value;
				break;
			}
		}
	}

	public override void SetQuaternion(Object mono, int linkerType, Quaternion value)
	{
		base.SetQuaternion(mono, linkerType, value);
		if (!(mono == null))
		{
			RectTransform rectTransform = mono as RectTransform;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.rotation:
				rectTransform.rotation = value;
				break;
			case AttributeType.localRotation:
				rectTransform.localRotation = value;
				break;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			RectTransform rectTransform = mono as RectTransform;
			if (linkerType == 190003)
			{
				rectTransform.hasChanged = value;
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			RectTransform rectTransform = mono as RectTransform;
			if (linkerType == 200004)
			{
				rectTransform.hierarchyCapacity = value;
			}
		}
	}
}
