using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIWidgetFullScreen2 : MonoBehaviour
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
			float num2 = (float)vecInt.y / (float)vecInt.x;
			float num3 = (float)component.height / (float)component.width;
			float num4 = num2;
			if (num4 < num)
			{
				num4 = num;
			}
			if (num4 > num3)
			{
				float num5 = GUIRoot.BASE_PIXEL_X / (float)component.width;
				component.height = Mathf.CeilToInt((float)component.height * num5);
				component.width = Mathf.CeilToInt((float)component.width * num5);
			}
			else
			{
				float num6 = num4 * GUIRoot.BASE_PIXEL_X / (float)component.height;
				component.height = Mathf.CeilToInt((float)component.height * num6);
				component.width = Mathf.CeilToInt((float)component.width * num6);
			}
		}
	}
}
