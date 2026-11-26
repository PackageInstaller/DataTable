using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI.Cell;

public class CellMapKiboDuelGroupLevel : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string ACTIVE_STAR_LIST = "active_starList";

	protected const string ACTIVE_STAR1 = "active_star1";

	protected const string ACTIVE_STAR2 = "active_star2";

	protected const string ACTIVE_STAR3 = "active_star3";

	protected const string LIST_REWARD = "list_reward";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_activeStarList;

	protected GameObjectBinderWrapBool m_activeStar1;

	protected GameObjectBinderWrapBool m_activeStar2;

	protected GameObjectBinderWrapBool m_activeStar3;

	protected LListBinderModuleWrap<CellBasicItem> m_listReward;

	private int levelId;

	private int groupId;

	private List<RewardData> rewardInfos = new List<RewardData>();

	private bool isSucc;

	private KiBoDuelStore kiboDuelStore => StoreManager.GetStore<KiBoDuelStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_activeStarList = new GameObjectBinderWrapBool("active_starList", bind);
		m_activeStar1 = new GameObjectBinderWrapBool("active_star1", bind);
		m_activeStar2 = new GameObjectBinderWrapBool("active_star2", bind);
		m_activeStar3 = new GameObjectBinderWrapBool("active_star3", bind);
		m_listReward = new LListBinderModuleWrap<CellBasicItem>("list_reward", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listReward.Dispose();
	}

	public override void Created()
	{
		m_listReward.SetOnAddAction(OnItemRewardAdd);
	}

	public void SetLevel(int levelId, int groupId)
	{
		this.levelId = levelId;
		this.groupId = groupId;
		isSucc = kiboDuelStore.GetIsSuccess(this.levelId);
		TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(this.levelId);
		string value = data.levelName.value;
		string text = data.recommendLevel.ToString();
		string value2 = value + " Lv." + text;
		m_txtName.Value = value2;
		SetStar();
		SetReward();
	}

	private void SetStar()
	{
		m_activeStarList.Value = false;
	}

	private void SetReward()
	{
		rewardInfos = DataUtil.ParseRewardConfig(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(levelId).firstLoot);
		m_listReward.Count = rewardInfos.Count;
	}

	private void OnItemRewardAdd(GameObject obj, int index, bool isAnimation, CellBasicItem cell)
	{
		RewardData rewardData = rewardInfos.get_Item(index);
		LuaTable luaTable = LuaShitManager.L_ItemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", rewardData.itemType, rewardData.itemId);
		luaTable.Get<int>("quality");
		luaTable.Get<string>("icon");
		CellBasicItemParams data = new CellBasicItemParams
		{
			itemType = rewardData.itemType,
			itemId = rewardData.itemId,
			itemNum = rewardData.itemNum,
			hasGet = isSucc
		};
		cell.SetDataContent(data, -1);
	}
}
