using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;

namespace GameLogic.UI;

public class UIComponent_CharacterCard : UIComponentBase
{
	public UITexture texture_bg;

	public UILabel label_name;

	public UILabel label_subName;

	public UILabel lable_trait;

	public UI2DSprite sprite_trait;

	public UI2DSprite sprite_element;

	private Action _click;

	public override void Reset()
	{
		_click = null;
	}

	public override void DoClick()
	{
		base.DoClick();
		_click?.Invoke();
	}

	public void RefreshData(int characterId, Action action = null)
	{
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(characterId);
		if (data != null)
		{
			GLMisc.SetTexture_CharacterCard(texture_bg, data.icon);
			GLMisc.SetText(label_name, data.name);
			GLMisc.SetText(label_subName, data.nameSub);
			GLMisc.SetText(lable_trait, GLMisc.GetCareerName(data.attackType));
			GLMisc.SetUI2DSprite_Trait(sprite_trait, data.attackType);
			GLMisc.SetUI2DSprite_Element(sprite_element, data.element_type);
		}
	}
}
