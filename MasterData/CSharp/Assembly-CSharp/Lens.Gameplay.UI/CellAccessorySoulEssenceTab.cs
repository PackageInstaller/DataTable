using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellAccessorySoulEssenceTab : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string ACTIVE_LINE = "active_line";

	protected const string ACTIVE_UNEQUIP = "active_unequip";

	protected const string ON_CLICK = "on_click";

	protected const string ACTIVE_SELECT = "active_select";

	protected LImageBinderWrap<string> m_imgIcon;

	protected GameObjectBinderWrapBool m_activeLine;

	protected GameObjectBinderWrapBool m_activeUnequip;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected GameObjectBinderWrapBool m_activeSelect;

	private bool m_isSoulEssence;

	private int m_tabId;

	private int m_accessoryTabId;

	private ulong m_heroGuid;

	private Action<bool, int> m_ClickAction;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_activeLine = new GameObjectBinderWrapBool("active_line", bind);
		m_activeUnequip = new GameObjectBinderWrapBool("active_unequip", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("on_click", bind);
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
	}

	public override void Created()
	{
		m_onClick.Add = _OnClick;
	}

	public override void OnClose()
	{
		m_onClick.Remove = _OnClick;
	}

	public void SetData(bool isSoulEssence, int tabId, ulong heroGuid)
	{
		m_isSoulEssence = isSoulEssence;
		m_tabId = tabId;
		m_accessoryTabId = TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetData(tabId).value;
		m_heroGuid = heroGuid;
		_RefreshCell();
	}

	private void _RefreshCell()
	{
		TDCommonTab data = TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetData(m_tabId);
		m_imgIcon.Value = data.icon[0];
		m_activeLine.Value = m_accessoryTabId != 5;
		if (m_isSoulEssence)
		{
			m_activeUnequip.Value = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_heroGuid).soulEssenceGuid == 0;
			return;
		}
		List<int> accessoryGuidList = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_heroGuid).accessoryGuidList;
		if (m_accessoryTabId <= accessoryGuidList.Count)
		{
			m_activeUnequip.Value = accessoryGuidList.get_Item(m_accessoryTabId - 1) == 0;
		}
		else
		{
			m_activeUnequip.Value = false;
		}
	}

	public void ResigterOnBtnClicked(Action<bool, int> action)
	{
		m_ClickAction = action;
	}

	public void UnResigterOnBtnClicked()
	{
		m_ClickAction = null;
	}

	public void SetSelectedTab(bool isSoulEssence, int accessoryTabId)
	{
		m_activeSelect.Value = isSoulEssence == m_isSoulEssence && accessoryTabId == m_accessoryTabId;
	}

	private void _OnClick()
	{
		m_ClickAction?.Invoke(m_isSoulEssence, m_accessoryTabId);
	}
}
