using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageManyKiboAppear")]
public class PageManyKiboAppear : Page
{
	protected const string GRID_VIEW = "gridView";

	protected const string MODULE_ITEM_INFO = "moduleItemInfo";

	protected const string CLOSE_BUTTON = "closeButton";

	protected const string TAB_LIST = "tabList";

	protected const string EMPTY = "empty";

	protected const string LIST_ROOT = "listRoot";

	protected LGridViewBinderModuleWrap<CellManyKibo> m_gridView;

	protected UIBindingBinderWrap<ModuleManyKiboAppearInfo> m_moduleItemInfo;

	protected LButtonBinderWrap<UnityAction> m_closeButton;

	protected LListBinderModuleWrap<CellManyKiboMapTab> m_tabList;

	protected GameObjectBinderWrapBool m_empty;

	protected GameObjectBinderWrapBool m_listRoot;

	private const string SFX_PAGE_OPEN = "Play_SFX_System_UI_General_Parchment_Open_L2";

	private const string SFX_PAGE_CLOSE = "Play_SFX_System_UI_General_Parchment_Close_L2";

	private const float CellAppearDelay = 0.1f;

	private readonly List<ManyKiboAppearItemData> m_itemList = new List<ManyKiboAppearItemData>();

	private readonly List<ManyKiboMapTabData> m_mapTabList = new List<ManyKiboMapTabData>();

	private ManyKiboAppearItemData m_selectData;

	private ManyKiboAppearItemData m_pendingUseData;

	private int m_selectSceneId;

	private bool m_waitInitialCellAppear;

	private bool m_playCellAppearOnTabSwitch;

	private int m_tabCellAnimTimerId = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_gridView = new LGridViewBinderModuleWrap<CellManyKibo>("gridView", bind, this);
		m_moduleItemInfo = new UIBindingBinderWrap<ModuleManyKiboAppearInfo>("moduleItemInfo", bind, this);
		m_closeButton = new LButtonBinderWrap<UnityAction>("closeButton", bind);
		m_tabList = new LListBinderModuleWrap<CellManyKiboMapTab>("tabList", bind, this);
		m_empty = new GameObjectBinderWrapBool("empty", bind);
		m_listRoot = new GameObjectBinderWrapBool("listRoot", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_gridView.Dispose();
		m_moduleItemInfo.Dispose();
		m_tabList.Dispose();
	}

	public override void Created()
	{
		m_gridView.SetOnAddAction(OnCellAdd);
		m_tabList.SetOnAddAction(OnMapTabAdd);
		m_closeButton.Add = OnClickClose;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_waitInitialCellAppear = true;
		InitMapTabList();
		RefreshTabList();
		RefreshItemList();
		SelectDefaultItem();
		RefreshModuleInfo();
		GameAudioManager.PlaySound("Play_SFX_System_UI_General_Parchment_Open_L2");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L1, OnL1Key);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_R1, OnR1Key);
		EventAdapter<ECommonNetEvent>.instance.Listen(ECommonNetEvent.sendErrCodeV2, OnSendErrCodeV2);
		TimerMgr.instance.Once((float _) =>
		{
			m_waitInitialCellAppear = false;
		}, 0.15f);
	}

	public override void OnClose()
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_General_Parchment_Close_L2");
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L1, OnL1Key);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_R1, OnR1Key);
		EventAdapter<ECommonNetEvent>.instance.Cancel(ECommonNetEvent.sendErrCodeV2, OnSendErrCodeV2);
		m_pendingUseData = null;
		ClearTabCellAnimTimer();
		foreach (CellManyKibo item in m_gridView.ModuleTable)
		{
			item.ClearAppearTimer();
		}
		base.OnClose();
	}

	private void InitMapTabList()
	{
		m_mapTabList.Clear();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, TDArea> item in TDBaseTable<TDAreaTable, TDArea, int>.GetInstance())
		{
			TDArea value = item.Value;
			if (value.rowOffset != 0 && value.kiboArea == 1 && !hashSet.Contains(value.sceneId) && IsAreaUnlocked(value))
			{
				hashSet.Add(value.sceneId);
				m_mapTabList.Add(new ManyKiboMapTabData
				{
					sceneId = value.sceneId,
					sceneName = value.areaName.value,
					sortId = value.sortID,
					tagIcon = value.manyKiboTag[0],
					nameOutline = value.manyKiboNameOutLine
				});
			}
		}
		m_mapTabList.Sort((ManyKiboMapTabData left, ManyKiboMapTabData right) => left.sortId.CompareTo(right.sortId));
		m_mapTabList.Reverse();
		m_selectSceneId = GetDefaultSelectSceneId();
	}

	private int GetDefaultSelectSceneId()
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		for (int i = 0; i < m_mapTabList.Count; i++)
		{
			if (m_mapTabList.get_Item(i).sceneId == curWorldId)
			{
				return curWorldId;
			}
		}
		if (m_mapTabList.Count <= 0)
		{
			return 0;
		}
		return m_mapTabList.get_Item(0).sceneId;
	}

	private static bool IsAreaUnlocked(TDArea area)
	{
		if (!string.IsNullOrEmpty(area.unlockCondition))
		{
			return WorldAdapter.CheckConditionIsComplete(area.unlockCondition, isGroup: true);
		}
		return true;
	}

	private void RefreshTabList()
	{
		m_tabList.Count = m_mapTabList.Count;
		RefreshTabSelectState();
	}

	private void RefreshItemList()
	{
		m_itemList.Clear();
		int selectSceneId = m_selectSceneId;
		TDArea areaTableBySceneId = TDAreaTable.GetAreaTableBySceneId(selectSceneId);
		string cellBg = areaTableBySceneId.manyKiboCellBg[0];
		string infoBg = areaTableBySceneId.manyKiboInfoBg[0];
		foreach (KeyValuePair<int, TDKiboAreaRule> item in TDBaseTable<TDKiboAreaRuleTable, TDKiboAreaRule, int>.GetInstance())
		{
			TDKiboAreaRule value = item.Value;
			if (value.rowOffset == 0 || value.duration <= 0)
			{
				continue;
			}
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(value.itemId);
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(value.itemId, showErrorTips: false);
			if (itemNumByItemId > 0 && data.rowOffset != 0 && data.useFunction != null && data.useFunction.Count != 0 && data.useFunction.get_Item(0) == selectSceneId)
			{
				TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(value.mainKiboId, showErrorTips: false);
				if (data2.rowOffset != 0)
				{
					m_itemList.Add(new ManyKiboAppearItemData
					{
						rule = value,
						item = data,
						pet = data2,
						itemNum = itemNumByItemId,
						cellBg = cellBg,
						infoBg = infoBg
					});
				}
			}
		}
		m_gridView.Count = m_itemList.Count;
		RefreshEmptyState();
	}

	private void RefreshEmptyState()
	{
		bool flag = m_itemList.Count > 0;
		m_empty.Value = !flag;
		m_listRoot.Value = flag;
	}

	private void SelectDefaultItem()
	{
		m_selectData = ((m_itemList.Count > 0) ? m_itemList.get_Item(0) : null);
		RefreshListSelectState();
	}

	private void OnMapTabAdd(GameObject go, int index, bool isNew, CellManyKiboMapTab cell)
	{
		if (index >= 0 && index < m_mapTabList.Count)
		{
			ManyKiboMapTabData manyKiboMapTabData = m_mapTabList.get_Item(index);
			cell.SetData(manyKiboMapTabData, OnSelectMapTab);
			cell.SetSelect(manyKiboMapTabData.sceneId == m_selectSceneId);
		}
	}

	private void OnSelectMapTab(ManyKiboMapTabData data)
	{
		if (data != null && data.sceneId != m_selectSceneId)
		{
			m_selectSceneId = data.sceneId;
			RefreshTabSelectState();
			m_playCellAppearOnTabSwitch = true;
			ClearTabCellAnimTimer();
			RefreshItemList();
			SelectDefaultItem();
			RefreshModuleInfo();
			PlayTabSwitchAnim();
			m_tabCellAnimTimerId = TimerMgr.instance.Once((float _) =>
			{
				m_tabCellAnimTimerId = -1;
				m_playCellAppearOnTabSwitch = false;
			}, 0.15f);
		}
	}

	private void RefreshTabSelectState()
	{
		foreach (CellManyKiboMapTab item in m_tabList.ModuleTable)
		{
			ManyKiboMapTabData data = item.GetData();
			item.SetSelect(data != null && data.sceneId == m_selectSceneId);
		}
	}

	private void OnCellAdd(GameObject go, int index, bool isNew, CellManyKibo cell)
	{
		if (index >= 0 && index < m_itemList.Count)
		{
			ManyKiboAppearItemData manyKiboAppearItemData = m_itemList.get_Item(index);
			cell.SetData(manyKiboAppearItemData, OnSelectItem);
			cell.SetSelect(manyKiboAppearItemData == m_selectData);
			if (m_waitInitialCellAppear)
			{
				cell.ScheduleAppearIn(0.1f);
			}
			else if (m_playCellAppearOnTabSwitch)
			{
				cell.PlayButtonInAnim();
			}
		}
	}

	private void OnSelectItem(ManyKiboAppearItemData data)
	{
		if (data != m_selectData)
		{
			m_selectData = data;
			RefreshListSelectState();
			RefreshModuleInfo();
			m_moduleItemInfo.Value.PlayChangeAnim();
		}
	}

	private void RefreshListSelectState()
	{
		foreach (CellManyKibo item in m_gridView.ModuleTable)
		{
			item.SetSelect(item.GetData() == m_selectData);
		}
	}

	private void RefreshModuleInfo()
	{
		m_moduleItemInfo.Value.SetData(m_selectData, OnClickUse);
	}

	private void OnClickUse(ManyKiboAppearItemData data)
	{
		if (data != null)
		{
			m_pendingUseData = data;
			AzurWorld.KiboAreaManager.ReqMassKiboUseItem(data.rule.itemId, null);
		}
	}

	private void OnSendErrCodeV2(ECommonNetEvent eventId, VarList args)
	{
		int num = args.GetInt(0);
		switch (num)
		{
		case 30305:
		case 30310:
			m_pendingUseData = null;
			ShowManyKiboUseFailTips();
			return;
		case 30301:
		case 30302:
		case 30303:
		case 30304:
		case 30306:
		case 30307:
		case 30308:
		case 30309:
			m_pendingUseData = null;
			MJLog.LogError("[KiboArea][UseItem] 大量奇波使用道具失败，errorCode:{0}", num, ELogModule.World);
			return;
		}
		if (num == 0 && m_pendingUseData != null)
		{
			ManyKiboAppearItemData pendingUseData = m_pendingUseData;
			m_pendingUseData = null;
			OnUseItemSuccess(pendingUseData);
		}
	}

	private void OnUseItemSuccess(ManyKiboAppearItemData data)
	{
		ShowManyKiboUseTips(data);
		TDArea areaTableBySceneId = TDAreaTable.GetAreaTableBySceneId(m_selectSceneId);
		UIManager.GetPage<PageBigMap>("pageBigMap")?.SwitchToManyKiboAppearScene(areaTableBySceneId.worldAreaId, m_selectSceneId);
		ClosePage();
	}

	private void ShowManyKiboUseTips(ManyKiboAppearItemData data)
	{
		AzurWorld.FlymsgManager.Enqueue("manyKiboUseTips", TDWordsTable.Get("Map_manyKiboUseTips_1001"));
	}

	private void ShowManyKiboUseFailTips()
	{
		AzurWorld.FlymsgManager.ShowNormalMsgByKey("ui_kibo_area_tips_08");
	}

	private void OnClickClose()
	{
		ClosePage();
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	private void PlayTabSwitchAnim()
	{
		m_moduleItemInfo.Value.PlayInAnim();
	}

	private void ClearTabCellAnimTimer()
	{
		if (m_tabCellAnimTimerId != -1)
		{
			TimerMgr.instance.Stop(m_tabCellAnimTimerId);
			m_tabCellAnimTimerId = -1;
		}
	}

	private void OnL1Key(bool isPress)
	{
		if (isShowed && InputManager.IsEnableGamePad && m_mapTabList.Count >= 2)
		{
			OnSelectMapTab(m_mapTabList.get_Item(1));
		}
	}

	private void OnR1Key(bool isPress)
	{
		if (isShowed && InputManager.IsEnableGamePad && m_mapTabList.Count >= 1)
		{
			OnSelectMapTab(m_mapTabList.get_Item(0));
		}
	}
}
