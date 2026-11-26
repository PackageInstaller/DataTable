using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using TMPro;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class CellSlotWeaponSkin : CellSlot
{
	private List<CellItemInfo> m_itemList;

	public TMP_InputField searchField;

	protected override void OnEnable()
	{
		base.OnEnable();
		m_itemList = new List<CellItemInfo>();
		slotSelectList.totalCount = m_itemList.Count;
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddWeaponSkinItem));
		slotSelectList.ReloadData(isReload: true);
		searchField.onValueChanged.AddListener(OnChange);
	}

	private void OnChange(string arg0)
	{
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		m_itemList = battleTeam.GetWeaponSkinList(arg0);
		slotSelectList.totalCount = m_itemList.Count;
		slotSelectList.ReloadData(isReload: true);
	}

	protected override void OnClickDown()
	{
		base.OnClickDown();
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		m_itemList = battleTeam.GetWeaponSkinList(searchField.text);
		slotSelectList.totalCount = m_itemList.Count;
		slotSelectList.ReloadData(isReload: true);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddWeaponSkinItem));
		slotSelectList.totalCount = 0;
		slotSelectList.ReloadData(isReload: true);
		searchField.onValueChanged.RemoveAllListeners();
	}

	protected override void OnSetData()
	{
		base.OnSetData();
		SelectTextDisplay();
	}

	protected override void OnItemClickCallBack(int id)
	{
		base.OnItemClickCallBack(id);
		BattleSimulatorManager.instance.battleTeam.SetWeaponSkinId(m_slotData.slotIndex, id);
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
		int num = ((overrideId >= 0) ? overrideId : (heroSimulateDataByConfigId?.weaponSkinId ?? 0));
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

	private void OnAddWeaponSkinItem(GameObject arg1, int arg2, bool arg3)
	{
		CellWeaponSkinItem componentInChildren = arg1.GetComponentInChildren<CellWeaponSkinItem>();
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
