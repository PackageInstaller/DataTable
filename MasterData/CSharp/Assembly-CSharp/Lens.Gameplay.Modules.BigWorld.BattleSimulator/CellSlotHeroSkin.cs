using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class CellSlotHeroSkin : CellSlot
{
	private List<CellItemInfo> m_itemList;

	protected override void OnEnable()
	{
		base.OnEnable();
		m_itemList = new List<CellItemInfo>();
		slotSelectList.totalCount = m_itemList.Count;
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddHeroSkinItem));
		slotSelectList.ReloadData(isReload: true);
	}

	private void OnChange(string arg0)
	{
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		m_itemList = battleTeam.GetHeroSkinList(arg0);
		slotSelectList.totalCount = m_itemList.Count;
		slotSelectList.ReloadData(isReload: true);
	}

	protected override void OnClickDown()
	{
		base.OnClickDown();
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		m_itemList = battleTeam.GetHeroSkinList(null);
		slotSelectList.totalCount = m_itemList.Count;
		slotSelectList.ReloadData(isReload: true);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddHeroSkinItem));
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
		BattleSimulatorManager.instance.battleTeam.SetHeroSkinId(m_slotData.slotIndex, id);
		SelectTextDisplay(id);
		OnClickDown();
	}

	private void SelectTextDisplay(int overrideId = -1)
	{
		int heroIdByTeamIndex = BattleSimulatorManager.instance.battleTeam.GetHeroIdByTeamIndex(m_slotData.slotIndex);
		if (heroIdByTeamIndex == 0)
		{
			txtSelect.text = "无";
			return;
		}
		TeamHeroData heroSimulateDataByConfigId = BattleSimulatorManager.instance.battleTeam.GetHeroSimulateDataByConfigId(heroIdByTeamIndex);
		int num = ((overrideId >= 0) ? overrideId : (heroSimulateDataByConfigId?.heroSkinId ?? 0));
		if (num > 0)
		{
			TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(num);
			txtSelect.text = ((data.id != 0) ? $"{data.id}-{data.nameM.value}" : "无");
		}
		else
		{
			txtSelect.text = "无";
		}
	}

	private void OnAddHeroSkinItem(GameObject arg1, int arg2, bool arg3)
	{
		CellHeroSkinItem componentInChildren = arg1.GetComponentInChildren<CellHeroSkinItem>();
		if (!(componentInChildren == null))
		{
			componentInChildren.SetId(m_itemList.get_Item(arg2).id, m_itemCallClickBack, NameAction);
		}
		static string NameAction(int id)
		{
			if (id != 0)
			{
				TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(id);
				if (data.id != 0)
				{
					return $"{data.id}-{data.nameM.value}";
				}
			}
			return "无";
		}
	}
}
