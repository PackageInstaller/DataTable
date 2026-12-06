using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/AdvGraphicLayerDefault")]
public class AdvGraphicLayerDefault : AdvGraphicLayer
{
	internal override AdvLayerSettingData.LayerType LayerType => SettingData.Type;

	private Camera Camera { get; set; }

	private LetterBoxCamera LetterBoxCamera { get; set; }

	private Vector2 GameScreenSize => LetterBoxCamera.CurrentSize;

	internal override void Init(AdvGraphicManager manager)
	{
		Manager = manager;
	}

	internal void Init(AdvLayerSettingData settingData)
	{
		SettingData = settingData;
		Canvas = GetComponent<Canvas>();
		Canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
		if (!string.IsNullOrEmpty(SettingData.LayerMask))
		{
			Canvas.gameObject.layer = LayerMask.NameToLayer(SettingData.LayerMask);
		}
		Canvas.sortingOrder = SettingData.Order;
		Camera = Engine.CameraManager.FindCameraByLayer(Canvas.gameObject.layer);
		if (Camera == null)
		{
			Debug.LogError("Cant find camera");
			Camera = Engine.CameraManager.FindCameraByLayer(0);
		}
		LetterBoxCamera = Camera.gameObject.GetComponent<LetterBoxCamera>();
		Canvas.worldCamera = Camera;
		Canvas.gameObject.AddComponent<GraphicRaycaster>().enabled = false;
		RootObjects = Canvas.transform;
		ResetCanvasRectTransform();
		if (Manager.DebugAutoResetCanvasPosition)
		{
			LetterBoxCamera.OnGameScreenSizeChange.AddListener((LetterBoxCamera x) =>
			{
				ResetCanvasRectTransform();
			});
		}
	}

	internal override void ResetCanvasRectTransform()
	{
		RectTransform obj = Canvas.transform as RectTransform;
		SettingData.Horizontal.GetBorderdPositionAndSize(GameScreenSize.x, out var position, out var size);
		SettingData.Vertical.GetBorderdPositionAndSize(GameScreenSize.y, out var position2, out var size2);
		obj.localPosition = new Vector3(position, position2, SettingData.Z) / Manager.PixelsToUnits;
		LHNGKALMHLN.FHOHKHLGAMM(obj, size, size2);
		obj.localScale = SettingData.Scale / Manager.PixelsToUnits;
		obj.localRotation = Quaternion.identity;
	}

	public AdvGraphicLayerDefault()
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
