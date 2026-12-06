using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UINode_DungeonResultStar : MonoBehaviour
{
	public GameObject arrObj_active;

	public GameObject arrObj_inactive;

	public UILabel arrLabel_detail;

	public UI2DSprite sprite_item;

	public GameObject arrObj_items;

	public UILabel arrLabel_count;

	public void RefreshStar(GameData_DungeonStar stars)
	{
		GLMisc.SetActive(arrObj_items, in_enable: true);
		arrLabel_detail.text = GLMisc.GetLevelStarDesc(stars);
		CommonReward commonReward = new CommonReward(stars.rewardItem);
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(commonReward.itemId);
		if (data != null)
		{
			GLMisc.SetUI2DSprite_Item(sprite_item, data.icon);
		}
		GLMisc.SetText(arrLabel_count, "x" + commonReward.count);
	}

	public void RefreshStar(VecInt2 wantedDifficultyReward, int index)
	{
		arrLabel_detail.text = GLMisc.StringText("UI_BountyEventText6_" + index, wantedDifficultyReward.x.ToString());
		GLMisc.SetActive(arrObj_inactive, in_enable: false);
		GLMisc.SetActive(arrObj_items, in_enable: false);
	}

	public void RefreshStarState(int star)
	{
		GLMisc.SetActive(arrObj_active, star > 0);
		GLMisc.SetActive(arrObj_inactive, star <= 0);
	}
}
