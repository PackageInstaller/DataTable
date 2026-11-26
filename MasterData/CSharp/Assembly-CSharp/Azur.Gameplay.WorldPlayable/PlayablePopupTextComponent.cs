using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public class PlayablePopupTextComponent : PlayableUnitUIComponent
{
	protected override EPlayableUIModule UIModule => EPlayableUIModule.PopupText;

	public override bool removeWhenPlayableNodeDispose => true;

	public void SetVisible(bool visible)
	{
		PlayablePopupTextUIOptions playablePopupTextUIOptions = ClassManager.Get<PlayablePopupTextUIOptions>();
		playablePopupTextUIOptions.visible = visible;
		UpdateModuleData(playablePopupTextUIOptions);
	}

	public void ShowPopupText(Vector3 screenPos, Vector2 uiOffset, string text, bool isLangStr, float duration, EPlayablePopupTextType popupTextType)
	{
		PlayablePopupTextUIOptions playablePopupTextUIOptions = ClassManager.Get<PlayablePopupTextUIOptions>();
		playablePopupTextUIOptions.hasTextData = true;
		playablePopupTextUIOptions.screenPos = screenPos;
		playablePopupTextUIOptions.uiOffset = uiOffset;
		playablePopupTextUIOptions.text = text;
		playablePopupTextUIOptions.isLangStr = isLangStr;
		playablePopupTextUIOptions.duration = duration;
		playablePopupTextUIOptions.popupTextType = popupTextType;
		UpdateModuleData(playablePopupTextUIOptions);
	}
}
