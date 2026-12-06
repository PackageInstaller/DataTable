using Framework.Helper;
using InControl;
using UnityEngine;

namespace GameLogic.UI;

public class VrTouchManager : TouchManager
{
	public UIPanel uiPanel_control;

	public GameObject[] arrObj_effect;

	public void ShowUI(bool enabled)
	{
		if (!(uiPanel_control == null))
		{
			uiPanel_control.alpha = (enabled ? 1 : 0);
			int layer = (enabled ? 8 : 31);
			for (int i = 0; i < arrObj_effect.Length; i++)
			{
				Misc.SetLayer(arrObj_effect[i], layer);
			}
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (MonoSingleton<GUIRoot>.Valid())
		{
			touchCamera = MonoSingleton<GUIRoot>.Get().UICamera;
		}
	}

	protected override void UpdateScreenSize(Vector2 currentScreenSize)
	{
		if (!(touchCamera == null))
		{
			base.UpdateScreenSize(currentScreenSize);
		}
	}

	protected override Vector3 ConvertScreenToWorldPoint(Vector2 point)
	{
		if (touchCamera == null)
		{
			return Vector3.zero;
		}
		return base.ConvertScreenToWorldPoint(point);
	}

	protected override Vector3 ConvertViewToWorldPoint(Vector2 point)
	{
		if (touchCamera == null)
		{
			return Vector3.zero;
		}
		Vector2 currentScreenSize = base.GetCurrentScreenSize();
		if (currentScreenSize.y == 0f)
		{
			return Vector3.zero;
		}
		Vector2 vector = base.ConvertViewToWorldPoint(point);
		float num = GUIRoot.BASE_PIXEL_X / GUIRoot.BASE_PIXEL_Y;
		float num2 = currentScreenSize.x / currentScreenSize.y;
		if (num2 > num)
		{
			vector.x = vector.x / num2 * num;
		}
		return vector;
	}

	protected override Vector3 ConvertScreenToViewPoint(Vector2 point)
	{
		if (touchCamera == null)
		{
			return Vector3.zero;
		}
		return base.ConvertScreenToViewPoint(point);
	}

	protected override Vector2 GetCurrentScreenSize()
	{
		if (touchCamera == null)
		{
			return Vector2.zero;
		}
		Vector2 currentScreenSize = base.GetCurrentScreenSize();
		if (currentScreenSize.y == 0f)
		{
			return Vector2.zero;
		}
		float num = GUIRoot.BASE_PIXEL_X / GUIRoot.BASE_PIXEL_Y;
		if (Mathf.Abs(currentScreenSize.x / currentScreenSize.y) > num)
		{
			currentScreenSize.x = currentScreenSize.y * num;
		}
		return currentScreenSize;
	}
}
