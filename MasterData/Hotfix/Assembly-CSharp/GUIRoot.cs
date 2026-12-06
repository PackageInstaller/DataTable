using Framework.Helper;
using GameLogic.Helper;
using UnityEngine;

public class GUIRoot : MonoBehaviour
{
	public static readonly float BASE_PIXEL_X = 1080f;

	public static readonly float BASE_PIXEL_Y = 1920f;

	public static readonly float BASE_PIXEL_Y_MAX = 2340f;

	private UIRoot _root;

	public Camera UICamera;

	public GameObject uiObj_mask;

	private static readonly string IOS = "iPhone";

	public UIRoot Root => _root;

	public Rect GetPixelRect(UIWidget widget)
	{
		Camera uICamera = UICamera;
		Bounds bounds = NGUIMath.CalculateAbsoluteWidgetBounds(widget.transform);
		Vector3 vector = uICamera.WorldToScreenPoint(bounds.min);
		Vector3 vector2 = uICamera.WorldToScreenPoint(bounds.max);
		return new Rect(vector.x, (float)Screen.height - vector2.y, vector2.x - vector.x, vector2.y - vector.y);
	}

	public (int, int) GetPixelDimension(int width, int height)
	{
		float pixelSizeAdjustment = _root.pixelSizeAdjustment;
		return ((int)((float)width / pixelSizeAdjustment), (int)((float)height / pixelSizeAdjustment));
	}

	private void Awake()
	{
		_root = GetComponent<UIRoot>();
		CheckBangs();
		Singleton<OverlayCameraManager>.Get().SwitchCamera(CameraMode.Common);
		if (MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().BootMode == VGMain.Mode.Notice_Setting)
		{
			GLMisc.SetActive(uiObj_mask, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_mask, in_enable: true);
		}
	}

	private void CheckBangs()
	{
		if (MonoSingleton<VGMain>.Valid())
		{
			MonoSingleton<VGMain>.Get().HasBangs = false;
			if (SystemInfo.deviceModel.StartsWith(IOS) && Screen.safeArea.y > 0f)
			{
				MonoSingleton<VGMain>.Get().HasBangs = true;
			}
		}
	}
}
