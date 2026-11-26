using System;
using System.Collections.Generic;
using Azur.Gameplay.Modules;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class CellRewardGroupInfo : UIModule
{
	protected const string DESC = "desc";

	protected const string REWARD_SIZE = "rewardSize";

	protected const string REWARD_LIST = "rewardList";

	protected LTextMeshProUGUIBinderWrap<string> m_desc;

	protected RectTransformBinderWrapVector2 m_rewardSize;

	protected LListBinderModuleWrap<CellBasicItem> m_rewardList;

	protected const string CELL_REWARD_TRANS = "cellRewardTrans";

	protected RectTransform m_cellRewardTrans;

	private readonly List<CellRewardGroupItemData> m_rewards = new List<CellRewardGroupItemData>();

	private TableComponent<CellBasicItem> m_rewardTable;

	private CellRewardGroupInfoData m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellRewardTrans = bind.GetComponent<RectTransform>("cellRewardTrans");
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_rewardSize = new RectTransformBinderWrapVector2("rewardSize", bind);
		m_rewardList = new LListBinderModuleWrap<CellBasicItem>("rewardList", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rewardList.Dispose();
	}

	public override void Created()
	{
		m_rewardTable = AddComponent<TableComponent<CellBasicItem>>();
		LList lList = bind.Get<LList>("rewardList");
		if (lList != null)
		{
			lList.onAddHandler = OnAddRewardCell;
		}
	}

	public override void OnClose()
	{
		m_rewards.Clear();
		base.OnClose();
	}

	public void SetDataContent(CellRewardGroupInfoData data, int index)
	{
		m_data = data;
		m_desc.Value = data.desc ?? string.Empty;
		m_rewards.Clear();
		if (data.rewards != null)
		{
			m_rewards.AddRange(data.rewards);
		}
		LList lList = bind.Get<LList>("rewardList");
		if (lList != null)
		{
			lList.totalCount = m_rewards.Count;
			lList.ReloadData();
		}
		RefreshRewardSize();
	}

	public void SetLevel(int levelId, int groupId)
	{
		TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(levelId);
		List<RewardData> list = DataUtil.ParseRewardConfig(data.firstLoot);
		bool isSuccess = StoreManager.GetStore<KiBoDuelStore>().GetIsSuccess(levelId);
		SetDataContent(new CellRewardGroupInfoData
		{
			desc = $"{data.levelName.value} LV.{data.recommendLevel}",
			rewards = list?.ConvertAll((RewardData reward) => new CellRewardGroupItemData
			{
				itemType = reward.itemType,
				itemId = reward.itemId,
				itemNum = reward.itemNum,
				hasGet = isSuccess
			})
		}, 0);
	}

	private void OnAddRewardCell(GameObject go, int index, bool isAnim)
	{
		if (go == null || index < 0 || index >= m_rewards.Count)
		{
			return;
		}
		CellBasicItem cellBasicItem = m_rewardTable.Spawn(go, index);
		if (cellBasicItem != null)
		{
			CellRewardGroupItemData cellRewardGroupItemData = m_rewards.get_Item(index);
			CellBasicItemParams data = new CellBasicItemParams
			{
				itemType = cellRewardGroupItemData.itemType,
				itemId = cellRewardGroupItemData.itemId,
				itemNum = cellRewardGroupItemData.itemNum,
				noReddot = true,
				qualityLineActive = true,
				hasGet = cellRewardGroupItemData.hasGet
			};
			cellBasicItem.SetDataContent(data, index);
			if (!string.IsNullOrEmpty(cellRewardGroupItemData.itemNumTxt))
			{
				cellBasicItem.SetNumInfo(cellRewardGroupItemData.itemNumTxt);
			}
		}
	}

	private void RefreshRewardSize()
	{
		int count = m_rewards.Count;
		int num = count / 4;
		int num2 = count % 4;
		if (num < 1)
		{
			num = 1;
		}
		if (num >= 1 && num2 > 0 && count > 4)
		{
			num++;
		}
		m_rewardSize.Value = new Vector2(490f, 26f + (float)num * 140f);
		if (m_cellRewardTrans != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_cellRewardTrans);
		}
	}

	private void SortRewards()
	{
		m_rewards.Sort((CellRewardGroupItemData a, CellRewardGroupItemData b) =>
		{
			int rewardQuality = GetRewardQuality(a);
			int rewardQuality2 = GetRewardQuality(b);
			if (rewardQuality != rewardQuality2)
			{
				return rewardQuality2.CompareTo(rewardQuality);
			}
			return (a.itemType != b.itemType) ? b.itemType.CompareTo(a.itemType) : b.itemId.CompareTo(a.itemId);
		});
	}

	private int GetRewardQuality(CellRewardGroupItemData reward)
	{
		if (!Enum.IsDefined(typeof(EItemType), reward.itemType))
		{
			return 0;
		}
		return ItemHelper.GetItemConfig((EItemType)reward.itemType, reward.itemId).quality;
	}
}
