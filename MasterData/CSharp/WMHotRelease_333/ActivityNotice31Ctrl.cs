using UnityEngine;
using UnityEngine.UI;

public class ActivityNotice31Ctrl : ActivityNoticeItemCtrl
{
	public Text ActivityNameText;

	public override void Show(int activityId)
	{
		_activityId = activityId;
		ActivityNameText.text = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("activity_name");
		WMResourcesHelper.LoadTextureToRawImage(Img, "Textures/MainScene/ui-activity-" + _activityId + ".png", (Texture tex) =>
		{
			Img.SetNativeSize();
		});
		WMClientLanguage.SetLanguageTexture(Name, "Textures/MainScene/ui-activity-name-" + _activityId + ".png", (Texture tex) =>
		{
			Name.SetNativeSize();
		});
		transform.localPosition = new Vector2(0f, 16f);
	}
}
