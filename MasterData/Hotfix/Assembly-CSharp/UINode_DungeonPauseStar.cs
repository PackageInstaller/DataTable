using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UINode_DungeonPauseStar : MonoBehaviour
{
	public GameObject arrObj_reach;

	public GameObject arrObj_unreach;

	public UILabel arrLabel_goalContent;

	public Transform trans_reward;

	public void RefreshGoal(GameData_DungeonStar starData)
	{
		if (starData == null)
		{
			return;
		}
		GLMisc.SetText(arrLabel_goalContent, GLMisc.GetLevelStarDesc(starData));
		VecInt2 vecInt = GLMisc.ParseVec2FromStr_noCache(starData.rewardItem);
		GameData_Item itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(vecInt.x);
		if (itemData != null)
		{
			UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, trans_reward);
			uIComponent.RefreshData(itemData, vecInt.y, () =>
			{
				CommonUI.ShowCommonItemTips(itemData);
			});
			uIComponent.ResetTransfrom();
		}
	}

	public void RefreshWantedGoal(int index, int count)
	{
		GLMisc.SetText(arrLabel_goalContent, GLMisc.StringText("UI_BountyEventText6_" + index, count.ToString()));
		GLMisc.SetActive(trans_reward, in_enable: false);
	}

	public void RefreshState(bool isReach)
	{
		GLMisc.SetActive(arrObj_reach, isReach);
		GLMisc.SetActive(arrObj_unreach, !isReach);
	}
}
