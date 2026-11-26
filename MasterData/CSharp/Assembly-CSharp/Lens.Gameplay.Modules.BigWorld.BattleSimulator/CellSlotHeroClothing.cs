using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class CellSlotHeroClothing : CellSlot
{
	private List<CellItemInfo> m_itemList;

	protected override void OnEnable()
	{
		base.OnEnable();
		m_itemList = new List<CellItemInfo>();
		slotSelectList.totalCount = m_itemList.Count;
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddClothingItem));
		slotSelectList.ReloadData(isReload: true);
	}

	protected override void OnClickDown()
	{
		base.OnClickDown();
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		int heroIdByTeamIndex = battleTeam.GetHeroIdByTeamIndex(m_slotData.slotIndex);
		m_itemList = battleTeam.GetHeroClothingList(heroIdByTeamIndex);
		slotSelectList.totalCount = m_itemList.Count;
		slotSelectList.ReloadData(isReload: true);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddClothingItem));
		slotSelectList.totalCount = 0;
		slotSelectList.ReloadData(isReload: true);
	}

	protected override void OnSetData()
	{
		base.OnSetData();
		SelectTextDisplay();
	}

	protected override void OnItemClickCallBack(int id)
	{
		base.OnItemClickCallBack(id);
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		int heroIdByTeamIndex = battleTeam.GetHeroIdByTeamIndex(m_slotData.slotIndex);
		int clothingId = ((id != heroIdByTeamIndex) ? id : 0);
		battleTeam.SetClothingId(m_slotData.slotIndex, clothingId);
		SelectTextDisplay(id);
		OnClickDown();
	}

	private void SelectTextDisplay(int overrideId = -1)
	{
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		int heroIdByTeamIndex = battleTeam.GetHeroIdByTeamIndex(m_slotData.slotIndex);
		if (heroIdByTeamIndex == 0)
		{
			txtSelect.text = "无";
			return;
		}
		TeamHeroData heroSimulateDataByConfigId = battleTeam.GetHeroSimulateDataByConfigId(heroIdByTeamIndex);
		int num = ((overrideId >= 0) ? overrideId : (heroSimulateDataByConfigId?.clothingId ?? 0));
		if (num == 0)
		{
			num = heroIdByTeamIndex;
		}
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(num);
		if (data.clothingid != 0)
		{
			bool flag = num == heroIdByTeamIndex;
			txtSelect.text = (flag ? $"{data.clothingid}-{data.name.value}(默认)" : $"{data.clothingid}-{data.name.value}");
		}
		else
		{
			txtSelect.text = "默认皮肤";
		}
	}

	private void OnAddClothingItem(GameObject arg1, int arg2, bool arg3)
	{
		CellHeroClothingItem componentInChildren = arg1.GetComponentInChildren<CellHeroClothingItem>();
		if (!(componentInChildren == null))
		{
			componentInChildren.SetId(m_itemList.get_Item(arg2).id, m_itemCallClickBack, NameAction);
		}
		static string NameAction(int id)
		{
			if (id != 0)
			{
				TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(id);
				if (data.clothingid != 0)
				{
					return $"{data.clothingid}-{data.name.value}";
				}
			}
			return "默认皮肤";
		}
	}

	public void ValidateClothingData()
	{
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		int heroIdByTeamIndex = battleTeam.GetHeroIdByTeamIndex(m_slotData.slotIndex);
		if (heroIdByTeamIndex == 0)
		{
			return;
		}
		TeamHeroData heroSimulateDataByConfigId = battleTeam.GetHeroSimulateDataByConfigId(heroIdByTeamIndex);
		if (heroSimulateDataByConfigId != null && heroSimulateDataByConfigId.clothingId != 0)
		{
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(heroSimulateDataByConfigId.clothingId);
			if (data.clothingid == 0 || data.hero != heroIdByTeamIndex)
			{
				battleTeam.SetClothingId(m_slotData.slotIndex, 0);
			}
		}
	}
}
