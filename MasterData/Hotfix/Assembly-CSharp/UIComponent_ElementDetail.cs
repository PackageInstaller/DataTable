using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_ElementDetail : MonoBehaviour
{
	public UI2DSprite sprite_select;

	public UI2DSprite sprite_element;

	public UILabel label_name;

	public UILabel label_desc;

	public UI2DSprite sprite_bg1;

	public UI2DSprite sprite_bg2;

	public void InitData(GameData_AttributeDetails data, Buddy buddy)
	{
		if (data != null)
		{
			GLMisc.SetText(label_name, data.Name);
			GLMisc.SetText(label_desc, GLMisc.ReplaceSpace(data.Desc));
			GLMisc.SetUI2DSprite(sprite_element, MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + data.Type));
			Color elementColor = CommonColor.GetElementColor(data.Type);
			GLMisc.SetColor(sprite_element, elementColor);
			if (buddy != null && buddy.ElementType.ToInt() == data.Type && buddy.Avatar != null && buddy.Avatar.Data != null)
			{
				GLMisc.SetActive(sprite_select, in_enable: true);
				GLMisc.SetUI2DSprite(sprite_select, MonoSingleton<UIAtlasMgr>.Get().Wear.GetSprite(buddy.Avatar.Data.icon));
				sprite_bg1.alpha = 61f / 255f;
				sprite_bg2.alpha = 61f / 255f;
			}
			else
			{
				GLMisc.SetActive(sprite_select, in_enable: false);
				sprite_bg1.alpha = 26f / 255f;
				sprite_bg2.alpha = 26f / 255f;
			}
		}
	}
}
