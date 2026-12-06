using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIWidgetFullScreen : MonoBehaviour
{
	private void Awake()
	{
		UIWidget component = gameObject.GetComponent<UIWidget>();
		if (!(component != null))
		{
			return;
		}
		VecInt2 vecInt = new VecInt2(1, 1);
		vecInt.x = Mathf.RoundToInt(Screen.width);
		vecInt.y = Mathf.RoundToInt(Screen.height);
		if (vecInt.x > 0 && vecInt.y > 0 && component.height > 0 && component.width > 0)
		{
			float num = GUIRoot.BASE_PIXEL_Y / GUIRoot.BASE_PIXEL_X;
			_ = GUIRoot.BASE_PIXEL_Y_MAX / GUIRoot.BASE_PIXEL_X;
			float num2 = (float)vecInt.y / (float)vecInt.x;
			_ = (float)component.height / (float)component.width;
			if (num2 > num)
			{
				float num3 = (float)vecInt.x / GUIRoot.BASE_PIXEL_X;
				float num4 = (float)vecInt.y / num3 / GUIRoot.BASE_PIXEL_Y;
				component.height = Mathf.CeilToInt((float)component.height * num4);
				component.width = Mathf.CeilToInt((float)component.width * num4);
			}
		}
	}
}
