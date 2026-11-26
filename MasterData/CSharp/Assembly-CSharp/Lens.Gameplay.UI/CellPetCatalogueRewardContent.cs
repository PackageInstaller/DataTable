using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellPetCatalogueRewardContent : UIModule
{
	private const string LIST_REWARD = "listReward";

	private LListBinderModuleWrap<CellIconBag> m_listIconBag;

	private const int COL_COUNT = 9;

	private readonly List<RewardData> m_rewardDataList = new List<RewardData>();

	private bool m_rewardListLoadCompleteHooked;

	private LList RewardList => m_listIconBag.bindData.obj as LList;

	public event Action OnRewardListLoadComplete;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listIconBag = new LListBinderModuleWrap<CellIconBag>("listReward", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		if (m_rewardListLoadCompleteHooked && RewardList != null)
		{
			LList rewardList = RewardList;
			rewardList.onLoadCompleteHandler = (Action)Delegate.Remove(rewardList.onLoadCompleteHandler, new Action(HandleRewardListLoadComplete));
			m_rewardListLoadCompleteHooked = false;
		}
		m_listIconBag.Dispose();
	}

	public override void Created()
	{
		m_listIconBag.SetOnAddAction(OnListIconBagItemAdd);
		HookRewardListLoadComplete();
	}

	private void HookRewardListLoadComplete()
	{
		if (!m_rewardListLoadCompleteHooked)
		{
			LList rewardList = RewardList;
			if (!(rewardList == null))
			{
				rewardList.onLoadCompleteHandler = (Action)Delegate.Combine(rewardList.onLoadCompleteHandler, new Action(HandleRewardListLoadComplete));
				m_rewardListLoadCompleteHooked = true;
			}
		}
	}

	private void HandleRewardListLoadComplete()
	{
		OnRewardListLoadComplete?.Invoke();
	}

	public void SetData(List<RewardData> dataList, int beginIndex)
	{
		m_rewardDataList.Clear();
		if (dataList != null)
		{
			int num = Mathf.Min(beginIndex + 9, dataList.Count);
			for (int i = beginIndex; i < num; i++)
			{
				m_rewardDataList.Add(dataList.get_Item(i));
			}
		}
		HookRewardListLoadComplete();
		m_listIconBag.Count = m_rewardDataList.Count;
	}

	private void OnListIconBagItemAdd(GameObject go, int index, bool isNew, CellIconBag cell)
	{
		if (cell != null && index >= 0 && index < m_rewardDataList.Count)
		{
			RewardData rewardData = m_rewardDataList.get_Item(index);
			int itemId = rewardData.itemId;
			CellIconBag.CellIconBagParams cellIconBagParams = new CellIconBag.CellIconBagParams
			{
				itemId = itemId,
				itemType = rewardData.itemType,
				itemNum = rewardData.itemNum
			};
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemNum", cellIconBagParams.itemNum);
			cell.scriptObject.DoAction("setDataContent", cellIconBagParams.itemType, 0, cellIconBagParams.itemId, luaTable);
			if (index >= m_rewardDataList.Count - 1)
			{
				RewardList.FirstFrameLoader.enabled = false;
			}
		}
	}
}
