using UnityEngine;

namespace GameLogic.UI;

public class NaniScreenEffectScale : MonoBehaviour
{
	private bool _inited;

	private void LateUpdate()
	{
		if (!_inited)
		{
			_inited = true;
			if (Screen.height > 0 && Screen.width > 0)
			{
				float num = GUIRoot.BASE_PIXEL_Y_MAX / (float)Screen.height;
				num = num * (float)Screen.width / GUIRoot.BASE_PIXEL_X;
				transform.localScale = new Vector3(num * transform.localScale.x, transform.localScale.y, transform.localScale.z);
			}
		}
	}
}
