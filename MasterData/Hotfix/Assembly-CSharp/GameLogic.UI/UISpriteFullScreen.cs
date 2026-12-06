using Framework.Helper;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UISpriteFullScreen : MonoBehaviour
{
	public bool StretchX = true;

	public bool StretchY = true;

	public bool KeepRatio;

	public Vector4 Padding = Vector4.zero;

	private void Awake()
	{
		if (!MonoSingleton<UIMgr>.Valid())
		{
			return;
		}
		UI2DSprite component = gameObject.GetComponent<UI2DSprite>();
		if (!(component != null))
		{
			return;
		}
		VecInt2 screenSize = MonoSingleton<UIMgr>.Get().GetScreenSize();
		if (KeepRatio && screenSize.x > 0 && screenSize.x > 0 && component.height > 0 && component.width > 0)
		{
			if (component.width * screenSize.y / screenSize.x > component.height)
			{
				screenSize.x = screenSize.y * component.width / component.height;
			}
			else
			{
				screenSize.y = screenSize.x * component.height / component.width;
			}
		}
		int num = -(int)(Padding.x + Padding.z);
		int num2 = -(int)(Padding.y + Padding.w);
		if (StretchX)
		{
			component.width = screenSize.x + num;
		}
		if (StretchY)
		{
			component.height = screenSize.y + num2;
		}
		Vector3 localPosition = transform.localPosition;
		if (StretchX)
		{
			localPosition.x += (Padding.x - Padding.z) * 0.5f;
		}
		if (StretchY)
		{
			localPosition.y += (Padding.w - Padding.y) * 0.5f;
		}
		transform.localPosition = localPosition;
	}
}
