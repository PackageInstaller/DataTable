using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UINode_abyssSettleReward : MonoBehaviour
{
	public GameObject uiObj_Self;

	public UITexture texture_icon;

	public UILabel label_name;

	public UIGrid grid_reward;

	public void RefreshData(GameData_AbyssRank abyssRankData)
	{
		RefreshSelf(isSelf: false);
		if (abyssRankData == null)
		{
			return;
		}
		GLMisc.SetUITexture(texture_icon, GLMisc.LoadUITexture(abyssRankData.Icon, "Abyss"));
		GLMisc.SetText(label_name, abyssRankData.Name);
		GLMisc.ReleaseChildItems(grid_reward.transform);
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(abyssRankData.Reward);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data != null)
			{
				GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_reward.transform).RefreshData(data, list.get_Item(i).y, () =>
				{
					CommonUI.ShowCommonItemTips(data);
				});
			}
		}
		grid_reward.Reposition();
	}

	public void RefreshSelf(bool isSelf)
	{
		GLMisc.SetActive(uiObj_Self, isSelf);
	}
}
