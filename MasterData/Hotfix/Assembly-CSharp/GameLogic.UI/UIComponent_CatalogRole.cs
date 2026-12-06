using Framework.Helper;
using GameLogic.Data;

namespace GameLogic.UI;

public class UIComponent_CatalogRole : UIComponentBase
{
	public UI2DSprite uiSprite_portrait;

	public UILabel uiLabel_name;

	public UI2DSprite uiSprite_relation;

	public override void Reset()
	{
	}

	public void RefreshData(GameData_CatalogRoles roleData)
	{
		if (roleData != null)
		{
			uiSprite_portrait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CatalogPortrait.GetSprite(roleData.pic_cube);
			uiLabel_name.text = roleData.ch_name;
			uiSprite_relation.color = CommonColor.GetRelation(roleData.relation);
		}
	}
}
