using UnityEngine;

namespace GameLogic.UI;

public class SpecificScreenEffectScale : MonoBehaviour
{
	private bool _inited;

	private void OnEnable()
	{
		_inited = false;
	}

	private void LateUpdate()
	{
		if (!_inited)
		{
			_inited = true;
			if (Screen.height > 0 && Screen.width > 0)
			{
				float num = GUIRoot.BASE_PIXEL_X / GUIRoot.BASE_PIXEL_Y_MAX;
				float num2 = (float)Screen.width / (float)Screen.height;
				transform.localScale = new Vector3(num2 / num, transform.localScale.y, transform.localScale.z);
			}
		}
	}
}
