using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommendTabGroup : ModuleShopSumTabGroup
{
	private TableComponent<CellShopRecommendTabGroup> m_recommendTableComponent;

	public override void Created()
	{
		base.Created();
		m_recommendTableComponent = AddComponent<TableComponent<CellShopRecommendTabGroup>>();
	}

	protected override void CheckInitdefaultSelectIndex(int shopGroupId)
	{
	}

	protected override void OnSumTabSelected(int sumTabId)
	{
		RefreshAllCellsSelectState(sumTabId);
		m_onSumTabSelected?.Invoke(sumTabId);
		StoreManager.GetStore<ShopStore>().ClearRecommendTabRedNew(sumTabId);
		if (!m_isInitSelect)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_MonthlyPass_Tab_Click");
		}
		m_isInitSelect = false;
	}

	protected override void OnAddSumTabCell(GameObject go, int index, bool isAnim)
	{
		CellShopRecommendTabGroup cellShopRecommendTabGroup = m_recommendTableComponent.Spawn(go, index);
		cellShopRecommendTabGroup.SetTabGroup(m_lTabGroup);
		if (index < m_sumTabDataList.Count)
		{
			cellShopRecommendTabGroup.InitData(m_sumTabDataList.get_Item(index));
		}
		m_lListSumTab.SetTableComponent(bAdd: true, index, cellShopRecommendTabGroup);
	}

	public override void OnClose()
	{
		if (m_lListSumTab != null)
		{
			m_lListSumTab.totalCount = 0;
		}
		m_recommendTableComponent.Clear();
		m_recommendTableComponent = null;
		base.OnClose();
	}

	protected override void CheckReddotStatus()
	{
		if (m_sumTabDataList.Count < MIN_ARROW_NUM)
		{
			m_activeReddot.Value = false;
			return;
		}
		for (int i = math.max(MIN_ARROW_NUM, GetLastVisibleTab()) - 1; i < m_sumTabDataList.Count; i++)
		{
			if (mShopStore.CheckRecommendTabRedDotNew(m_sumTabDataList.get_Item(i)))
			{
				m_activeReddot.Value = true;
				return;
			}
		}
		m_activeReddot.Value = false;
	}

	protected override void BindAllMainTabReddotForArrowReddot()
	{
		for (int i = 0; i < m_sumTabDataList.Count; i++)
		{
			int recommendId = m_sumTabDataList.get_Item(i);
			string recommendTabNewReddotKey = mShopStore.GetRecommendTabNewReddotKey(recommendId);
			AzurWorld.RedDotMgr.BindRedDotAction(recommendTabNewReddotKey, OnSumTabRedDotStatusChanged);
		}
	}

	protected override void UnBindAllMainTabReddotForArrowReddot()
	{
		for (int i = 0; i < m_sumTabDataList.Count; i++)
		{
			int recommendId = m_sumTabDataList.get_Item(i);
			string recommendTabNewReddotKey = mShopStore.GetRecommendTabNewReddotKey(recommendId);
			AzurWorld.RedDotMgr.UnBindRedDotAction(recommendTabNewReddotKey, OnSumTabRedDotStatusChanged);
		}
	}
}
