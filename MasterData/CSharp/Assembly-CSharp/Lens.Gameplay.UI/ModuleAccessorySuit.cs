using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleAccessorySuit : UIModule
{
	private const string TXT_SUIT_NAME = "txt_suitName";

	private const string LIST_SUIT_DESC = "list_suitDesc";

	private LTextMeshProUGUIBinderWrap<string> m_txtSuitName;

	private LListBinderModuleWrap<CellAccessorySuit> m_listSuitDesc;

	private readonly List<(string desc, float alpha, bool active)> m_suitDescRows = new List<(string, float, bool)>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtSuitName = new LTextMeshProUGUIBinderWrap<string>("txt_suitName", bind);
		m_listSuitDesc = new LListBinderModuleWrap<CellAccessorySuit>("list_suitDesc", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listSuitDesc.Dispose();
	}

	public override void Created()
	{
		m_listSuitDesc.SetOnAddAction(OnSuitDescCellAdd);
	}

	public override void OnClose()
	{
		m_listSuitDesc.SetOnAddAction(null);
		base.OnClose();
	}

	public void InitModule(int itemType, int itemId, int guid, ulong heroGuid = 0uL)
	{
		int setId = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(itemId).setId;
		if (setId <= 0)
		{
			m_txtSuitName.Value = TDWordsTable.GetValue("ui_moduleAccessorySuit");
			m_suitDescRows.Clear();
			m_listSuitDesc.Count = 0;
			return;
		}
		AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(guid);
		AccessoryManager.SuitDescData suitDescWithActiveState = AzurWorld.AccessoryMgr.getSuitDescWithActiveState(setId, heroGuid);
		m_txtSuitName.Value = suitDescWithActiveState.name ?? string.Empty;
		m_suitDescRows.Clear();
		if (suitDescWithActiveState.suit != null)
		{
			for (int i = 0; i < suitDescWithActiveState.suit.Count; i++)
			{
				AccessoryManager.SuitSkillDesc suitSkillDesc = suitDescWithActiveState.suit.get_Item(i);
				m_suitDescRows.Add((suitSkillDesc.desc, 1f, suitSkillDesc.active && accessory.wearHero == heroGuid));
			}
		}
		m_listSuitDesc.Count = m_suitDescRows.Count;
	}

	private void OnSuitDescCellAdd(GameObject go, int index, bool isAnim, CellAccessorySuit cell)
	{
		if (cell != null && index >= 0 && index < m_suitDescRows.Count)
		{
			(string, float, bool) tuple = m_suitDescRows.get_Item(index);
			cell.Refresh(tuple.Item1, tuple.Item2, tuple.Item3);
		}
	}
}
