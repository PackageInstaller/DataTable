using System.Collections.Generic;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMainMenuLeftTopGroup : UIModule
{
	protected const string LIST_LEFT_TOP = "list_leftTop";

	protected LListBinderModuleWrap<CellMainMenuLeftTopButton> m_listLeftTop;

	private const int MaxButtonCount = 5;

	public List<PageMainMenu.ButtonItem> m_buttonItemList = new List<PageMainMenu.ButtonItem>();

	private readonly Dictionary<int, GameObject> m_buttonItemDict = new Dictionary<int, GameObject>();

	private readonly Dictionary<int, CellMainMenuLeftTopButton> m_systemId2CellDict = new Dictionary<int, CellMainMenuLeftTopButton>();

	private readonly Dictionary<int, SystemLocker> m_systemLockers = new Dictionary<int, SystemLocker>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_listLeftTop = new LListBinderModuleWrap<CellMainMenuLeftTopButton>("list_leftTop", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listLeftTop.Dispose();
	}

	public override void Created()
	{
		m_listLeftTop.SetOnAddAction(OnLeftTopCellAdd);
		m_listLeftTop.SetOnDeleteAction(OnLeftTopCellDelete);
	}

	public void BuildButtons(List<PageMainMenu.ButtonItem> buttonList)
	{
		ClearSystemLockers();
		buttonList.Sort((PageMainMenu.ButtonItem a, PageMainMenu.ButtonItem b) =>
		{
			int order = a.m_order;
			return order.CompareTo(b.m_order);
		});
		if (buttonList.Count > 5)
		{
			buttonList.RemoveRange(5, buttonList.Count - 5);
		}
		m_buttonItemList = buttonList;
		m_buttonItemDict.Clear();
		m_systemId2CellDict.Clear();
		m_listLeftTop.Count = m_buttonItemList.Count;
	}

	public GameObject GetBtnGoById(int id)
	{
		m_buttonItemDict.TryGetValue(id, out var value);
		return value;
	}

	public override void OnClose()
	{
		ClearSystemLockers();
		m_buttonItemDict.Clear();
		m_systemId2CellDict.Clear();
		base.OnClose();
	}

	private void OnLeftTopCellAdd(GameObject go, int index, bool isAnim, CellMainMenuLeftTopButton cell)
	{
		if (index >= 0 && index < m_buttonItemList.Count && cell != null)
		{
			int systemId = m_buttonItemList.get_Item(index).m_systemId;
			m_buttonItemDict.set_Item(systemId, go);
			m_systemId2CellDict.set_Item(systemId, cell);
			cell.Refresh(systemId, index == m_buttonItemList.Count - 1);
			SetupSystemLocker(systemId, go);
		}
	}

	private void OnLeftTopCellDelete(GameObject go, int index, bool isAnim, CellMainMenuLeftTopButton cell)
	{
		if (cell != null)
		{
			RemoveSystemLocker(cell.m_systemId);
			m_buttonItemDict.Remove(cell.m_systemId);
			m_systemId2CellDict.Remove(cell.m_systemId);
		}
	}

	private void SetupSystemLocker(int systemId, GameObject go)
	{
		if (systemId == 32)
		{
			go.SetActive(value: true);
			return;
		}
		SystemLocker systemLocker = AzurWorld.IntegrateMgr.SystemUnlockModule.TryGenerateLocker(systemId);
		if (systemLocker == null)
		{
			go.SetActive(value: true);
			return;
		}
		RemoveSystemLocker(systemId);
		m_systemLockers.set_Item(systemId, systemLocker);
		RefreshSystem(systemId, isUnlock: false);
		systemLocker.SetCallback(RefreshSystem, null, gameObject);
	}

	private void RefreshSystem(int systemId, bool isUnlock)
	{
		if (m_buttonItemDict.TryGetValue(systemId, out var value) && m_systemLockers.TryGetValue(systemId, out var value2) && value2 != null && !(value == null))
		{
			value2.TryShowOrHide(value.transform as RectTransform, isUnlock);
		}
	}

	private void RemoveSystemLocker(int systemId)
	{
		if (m_systemLockers.TryGetValue(systemId, out var value))
		{
			if (value != null)
			{
				AzurWorld.IntegrateMgr.SystemUnlockModule.RemoveLocker(value);
			}
			m_systemLockers.Remove(systemId);
		}
	}

	private void ClearSystemLockers()
	{
		foreach (KeyValuePair<int, SystemLocker> systemLocker in m_systemLockers)
		{
			if (systemLocker.Value != null)
			{
				AzurWorld.IntegrateMgr.SystemUnlockModule.RemoveLocker(systemLocker.Value);
			}
		}
		m_systemLockers.Clear();
	}
}
