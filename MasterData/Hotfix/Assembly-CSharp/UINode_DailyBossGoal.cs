using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UINode_DailyBossGoal : MonoBehaviour
{
	public GameObject arrObj_reach;

	public GameObject arrObj_unreach;

	public UILabel arrLabel_goalContent;

	public UI2DSprite sprite_icon;

	public UILabel label_count;

	private GameData_Item gameData_Item;

	public void RefreshData(int id)
	{
		GameData_DungeonStar data = Singleton<DataHub>.Get().GetData<GameData_DungeonStar>(id);
		if (data != null)
		{
			GLMisc.SetText(arrLabel_goalContent, GLMisc.GetLevelStarDesc(data));
			VecInt2 vecInt = GLMisc.ParseVec2FromStr_noCache(data.rewardItem);
			gameData_Item = Singleton<DataHub>.Get().GetData<GameData_Item>(vecInt.x);
			if (gameData_Item != null)
			{
				GLMisc.SetUI2DSprite_Item(sprite_icon, gameData_Item.icon);
				GLMisc.SetText(label_count, "x" + vecInt.y);
			}
		}
	}

	public void RefreshState(bool isReach)
	{
		GLMisc.SetActive(arrObj_reach, isReach);
		GLMisc.SetActive(arrObj_unreach, !isReach);
	}

	public void CB_ClickItem()
	{
		if (gameData_Item != null)
		{
			CommonUI.ShowCommonItemTips(gameData_Item);
		}
	}
}
