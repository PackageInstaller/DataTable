using Azur.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public class PlayablePopupTextUIOptions : UIModuleOptions
{
	public bool visible;

	public bool hasTextData;

	public Vector3 screenPos;

	public Vector2 uiOffset;

	public string text;

	public bool isLangStr;

	public float duration;

	public EPlayablePopupTextType popupTextType;

	public override void OnReset()
	{
		base.OnReset();
		visible = true;
		hasTextData = false;
		screenPos = Vector3.zero;
		uiOffset = Vector2.zero;
		text = null;
		isLangStr = false;
		duration = 1f;
		popupTextType = EPlayablePopupTextType.None;
	}
}
