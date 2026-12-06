using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/AdvGraphicLayerInScene")]
public class AdvGraphicLayerInScene : AdvGraphicLayer
{
	[SerializeField]
	private AdvLayerSettingData.LayerType layerType;

	[SerializeField]
	private Alignment alignment;

	[SerializeField]
	private bool flipX;

	[SerializeField]
	private bool flipY;

	[SerializeField]
	private Transform rootObjects;

	private Vector3 defaultPosition;

	private Vector2 defaultSize;

	private Vector3 defaultScale;

	private Quaternion defaultRotation;

	internal override AdvLayerSettingData.LayerType LayerType => layerType;

	internal override void Init(AdvGraphicManager manager)
	{
		Manager = manager;
		Canvas = GetComponent<Canvas>();
		RootObjects = ((rootObjects == null) ? transform : rootObjects);
		SettingData = new AdvLayerSettingData();
		SettingData.InitFromCanvas(Canvas, layerType, alignment, flipX, flipY);
		RectTransform rectTransform = transform as RectTransform;
		defaultPosition = rectTransform.localPosition;
		defaultSize = LHNGKALMHLN.PGCMAAPABCK(rectTransform);
		defaultScale = rectTransform.localScale;
		defaultRotation = rectTransform.rotation;
	}

	internal override void ResetCanvasRectTransform()
	{
		RectTransform obj = transform as RectTransform;
		obj.localPosition = defaultPosition;
		LHNGKALMHLN.FHOHKHLGAMM(obj, defaultSize);
		obj.localScale = defaultScale;
		obj.rotation = defaultRotation;
	}

	public AdvGraphicLayerInScene()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
