using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageHomeDormitoryStyleSwitch")]
public class PageHomeDormitoryStyleSwitch : Page
{
	private CellHomeDormitoryStyleSwitch lastCell;

	private HomeDormHeroBackGroundData m_homeDormHeroBackGroundData;

	private uint m_buildGuid;

	private ulong m_heroGuid;

	private int m_heroId;

	private Action m_confirmCallback;

	private TDHomeDormScene m_tdHomeDormScene;

	private List<int> m_itemIdList = new List<int>();

	private int m_selectIndex;

	public LTableView cellHomeDormitoryStyleSwitchTableView { get; private set; }

	public TableComponent<CellHomeDormitoryStyleSwitch> cellHomeDormitoryStyleSwitchTableComponent { get; private set; }

	public LButton closeBtn { get; private set; }

	public LTextMeshProUGUI tipText { get; private set; }

	public LButton btnPrevStyle { get; private set; }

	public LButton btnNextStyle { get; private set; }

	public override void Created()
	{
		InitBind();
		InitBaseData();
		InitInteractData();
		InitEvents();
	}

	public override void OnPreOpen()
	{
		InitTipText();
		InitTableView();
	}

	public override void OnClose()
	{
		DisposeEvents();
		DisposeInteractData();
		DisposeBaseData();
		DisposeBind();
	}

	private void InitBind()
	{
		cellHomeDormitoryStyleSwitchTableView = bind.GetComponent<LTableView>("cellHomeDormitoryStyleSwitchTableView");
		LTableView lTableView = cellHomeDormitoryStyleSwitchTableView;
		lTableView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(lTableView.cellOnUseDelegate, new CellOnUseDelegate(OnAddCellHomeDormitoryStyleSwitch));
		LTableView lTableView2 = cellHomeDormitoryStyleSwitchTableView;
		lTableView2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(lTableView2.refreshCellsFinish, new RefreshCellsFinish(OnRefreshCellsFinish));
		cellHomeDormitoryStyleSwitchTableComponent = AddComponent<TableComponent<CellHomeDormitoryStyleSwitch>>();
		closeBtn = bind.GetComponent<LButton>("closeBtn");
		closeBtn.onClick.AddListener(OnClickCloseBtn);
		tipText = bind.GetComponent<LTextMeshProUGUI>("tipText");
		btnPrevStyle = bind.GetComponent<LButton>("btn_prev_style");
		btnNextStyle = bind.GetComponent<LButton>("btn_next_style");
		btnPrevStyle?.onClick.AddListener(OnClickPrevStyle);
		btnNextStyle?.onClick.AddListener(OnClickNextStyle);
	}

	private void DisposeBind()
	{
		LTableView lTableView = cellHomeDormitoryStyleSwitchTableView;
		lTableView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(lTableView.cellOnUseDelegate, new CellOnUseDelegate(OnAddCellHomeDormitoryStyleSwitch));
		LTableView lTableView2 = cellHomeDormitoryStyleSwitchTableView;
		lTableView2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(lTableView2.refreshCellsFinish, new RefreshCellsFinish(OnRefreshCellsFinish));
		cellHomeDormitoryStyleSwitchTableView = null;
		cellHomeDormitoryStyleSwitchTableComponent = null;
		closeBtn.onClick.RemoveAllListeners();
		closeBtn = null;
		tipText = null;
		btnPrevStyle?.onClick.RemoveAllListeners();
		btnNextStyle?.onClick.RemoveAllListeners();
		btnPrevStyle = null;
		btnNextStyle = null;
	}

	public void InitBaseData()
	{
		if (!(options is PageHomeDormitoryStyleSwitchUIOptions pageHomeDormitoryStyleSwitchUIOptions) || pageHomeDormitoryStyleSwitchUIOptions.heroGuid == 0 || pageHomeDormitoryStyleSwitchUIOptions.heroId <= 0)
		{
			MJLog.LogError("[家园宿舍界面] PageHomeDormitoryStyleSwitch 传入的UIOptions不对", ELogModule.Home);
			UIManager.Close(name);
			return;
		}
		m_homeDormHeroBackGroundData = StoreManager.GetStore<HomeDormStore>().homeDormHeroBackGroundData;
		m_buildGuid = pageHomeDormitoryStyleSwitchUIOptions.buildGuid;
		m_heroGuid = pageHomeDormitoryStyleSwitchUIOptions.heroGuid;
		m_heroId = pageHomeDormitoryStyleSwitchUIOptions.heroId;
		m_confirmCallback = pageHomeDormitoryStyleSwitchUIOptions.confirmCallback;
		m_tdHomeDormScene = TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetData(m_heroId);
		m_itemIdList.Clear();
		m_itemIdList.TryAdd(0);
		m_itemIdList.TryAddRange(m_tdHomeDormScene.unlockItem);
	}

	public void DisposeBaseData()
	{
		m_confirmCallback = null;
		m_itemIdList.Clear();
		m_itemIdList = null;
	}

	private void InitTipText()
	{
		tipText.text = TDWordsTable.Get("homeDorm_tipsdes");
	}

	private void InitTableView()
	{
		cellHomeDormitoryStyleSwitchTableView.totalCount = m_itemIdList.Count;
		cellHomeDormitoryStyleSwitchTableView.ReloadData();
	}

	private void OnAddCellHomeDormitoryStyleSwitch(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		cellHomeDormitoryStyleSwitchTableComponent.Spawn(go, id);
	}

	private void OnRefreshCellsFinish()
	{
		RefreshCellView();
		RefreshCellBtnCallback();
	}

	private void OnClickPrevStyle()
	{
		if (m_itemIdList != null && m_itemIdList.Count > 0 && m_selectIndex != 0 && cellHomeDormitoryStyleSwitchTableComponent.TryGetCell(m_selectIndex - 1, out var cell))
		{
			lastCell?.PerformDeselect();
			lastCell = cell;
			cell?.PerformClick();
		}
	}

	private void OnClickNextStyle()
	{
		if (m_itemIdList != null && m_itemIdList.Count > 0 && m_selectIndex < m_itemIdList.Count - 1 && cellHomeDormitoryStyleSwitchTableComponent.TryGetCell(m_selectIndex + 1, out var cell))
		{
			lastCell?.PerformDeselect();
			lastCell = cell;
			cell?.PerformClick();
		}
	}

	private void RefreshCellView()
	{
		ColorUtility.TryParseHtmlString("#515c6c", out var color);
		ColorUtility.TryParseHtmlString("#a07f3f", out var color2);
		ColorUtility.TryParseHtmlString("#96a2b7", out var color3);
		ColorUtility.TryParseHtmlString("#e3bf95", out var color4);
		ColorUtility.TryParseHtmlString("#9dabb1", out var color5);
		ColorUtility.TryParseHtmlString("#eeb47c", out var color6);
		cellHomeDormitoryStyleSwitchTableView.disableScroll = cellHomeDormitoryStyleSwitchTableComponent.Count() <= 2;
		CellHomeDormitoryStyleSwitch.RefreshViewParams refreshViewParams = default;
		for (int i = 0; i < cellHomeDormitoryStyleSwitchTableComponent.Count(); i++)
		{
			uint num = (uint)m_itemIdList.SafeGetData(i);
			refreshViewParams.isUnlock = m_homeDormHeroBackGroundData.GetIsHasSceneItem(num);
			refreshViewParams.imgPath = ((i == 0) ? m_tdHomeDormScene.icon.SafeGetData(0) : m_tdHomeDormScene.dormIcon.SafeGetData(0));
			if (!refreshViewParams.isUnlock)
			{
				refreshViewParams.imgPath = refreshViewParams.imgPath.Insert(refreshViewParams.imgPath.LastIndexOf('.'), "_Lock");
			}
			refreshViewParams.isSpecial = i != 0;
			refreshViewParams.nameTextColor = (refreshViewParams.isSpecial ? color2 : color);
			refreshViewParams.nameDecoTextColor = (refreshViewParams.isSpecial ? color4 : color3);
			refreshViewParams.nameStarColor = (refreshViewParams.isSpecial ? color6 : color5);
			refreshViewParams.frameImgPath = ((i == 0) ? "UI/Texture/HomeDormitory/StyleSwitch/tex_home_dorm_switch_frame_02.png" : "UI/Texture/HomeDormitory/StyleSwitch/tex_home_dorm_switch_frame_01.png");
			refreshViewParams.isSelect = i == m_selectIndex;
			refreshViewParams.isCurUse = num == m_homeDormHeroBackGroundData.GetHeroDormSceneItemId(m_heroGuid);
			refreshViewParams.isShowSwitchBtn = refreshViewParams.isSelect && !refreshViewParams.isCurUse && refreshViewParams.isUnlock;
			refreshViewParams.isShowJumpBtn = refreshViewParams.isSelect && !refreshViewParams.isUnlock && m_tdHomeDormScene.GetJumpIdByItemId(num) > 0;
			refreshViewParams.name = m_tdHomeDormScene.GetDormSceneNameByItemId(num);
			cellHomeDormitoryStyleSwitchTableComponent.GetCellByIndex(i).RefreshView(refreshViewParams);
		}
	}

	private void RefreshCellBtnState()
	{
		for (int i = 0; i < cellHomeDormitoryStyleSwitchTableComponent.Count(); i++)
		{
			uint num = (uint)m_itemIdList.SafeGetData(i);
			bool flag = i == m_selectIndex;
			bool flag2 = num == m_homeDormHeroBackGroundData.GetHeroDormSceneItemId(m_heroGuid);
			bool isHasSceneItem = m_homeDormHeroBackGroundData.GetIsHasSceneItem(num);
			bool isShowSwitchBtn = (flag && !flag2) & isHasSceneItem;
			cellHomeDormitoryStyleSwitchTableComponent.GetCellByIndex(i).RefreshSwitchBtn(isShowSwitchBtn);
			bool isShowJumpBtn = flag && !isHasSceneItem && m_tdHomeDormScene.GetJumpIdByItemId(num) > 0;
			cellHomeDormitoryStyleSwitchTableComponent.GetCellByIndex(i).RefreshJumpBtn(isShowJumpBtn);
		}
	}

	private void RefreshCellBtnCallback()
	{
		for (int i = 0; i < cellHomeDormitoryStyleSwitchTableComponent.Count(); i++)
		{
			int cellIndex = i;
			CellHomeDormitoryStyleSwitch cellByIndex = cellHomeDormitoryStyleSwitchTableComponent.GetCellByIndex(i);
			cellByIndex.RefreshSelectBtnCallback(() =>
			{
				OnClickCellHomeDormitoryStyleSwitchSelectBtn(cellIndex);
			});
			cellByIndex.RefreshJumpBtnCallback(() =>
			{
				OnClickCellHomeDormitoryStyleSwitchJumpBtn(cellIndex);
			});
			cellByIndex.RefreshSwitchBtnCallback(() =>
			{
				OnClickCellHomeDormitoryStyleSwitchSwitchBtn(cellIndex);
			});
		}
	}

	private void InitInteractData()
	{
		for (int i = 0; i < m_itemIdList.Count; i++)
		{
			if (m_itemIdList.get_Item(i) == m_homeDormHeroBackGroundData.GetHeroDormSceneItemId(m_heroGuid))
			{
				m_selectIndex = i;
				break;
			}
		}
	}

	private void DisposeInteractData()
	{
		m_selectIndex = -1;
	}

	private void OnClickCloseBtn()
	{
		UIManager.Close(name);
	}

	private void OnClickCellHomeDormitoryStyleSwitchSelectBtn(int cellIndex)
	{
		m_selectIndex = cellIndex;
		for (int i = 0; i < m_itemIdList.Count; i++)
		{
			cellHomeDormitoryStyleSwitchTableComponent.GetCellByIndex(i).RefreshSelect(i == m_selectIndex);
		}
		RefreshCellBtnState();
	}

	private void OnClickCellHomeDormitoryStyleSwitchJumpBtn(int cellIndex)
	{
		if (m_selectIndex != cellIndex)
		{
			MJLog.LogError("[家园宿舍] 宿舍内景切换 跳转btn cellIndex与选中不一致, cellIndex:{0}, selectIndex:{1}", cellIndex, m_selectIndex, ELogModule.Home);
			return;
		}
		uint num = (uint)m_itemIdList.SafeGetData(cellIndex);
		int jumpIdByItemId = m_tdHomeDormScene.GetJumpIdByItemId(num);
		if (jumpIdByItemId > 0)
		{
			AzurWorld.JumpMgr.JumpToCs(jumpIdByItemId);
		}
		else
		{
			MJLog.LogError("[家园宿舍] 宿舍内景切换 跳转btn 没有配置跳转id, itemId:{0}, jumpId:{1}", num, jumpIdByItemId, ELogModule.Home);
		}
	}

	private void OnClickCellHomeDormitoryStyleSwitchSwitchBtn(int cellIndex)
	{
		if (m_selectIndex != cellIndex)
		{
			MJLog.LogError("[家园宿舍] 宿舍内景切换 switchBtn cellIndex与选中不一致, cellIndex:{0}, selectIndex:{1}", cellIndex, m_selectIndex, ELogModule.Home);
			return;
		}
		uint num = (uint)m_itemIdList.get_Item(m_selectIndex);
		if (num != m_homeDormHeroBackGroundData.GetHeroDormSceneItemId(m_heroGuid) && m_homeDormHeroBackGroundData.GetIsHasSceneItem(num))
		{
			AzurWorld.HomeDormMgr.RequestChangeHeroDormScene(m_heroGuid, m_buildGuid, num, AzurWorld.HomeDormMgr.IsInDorm, m_confirmCallback);
		}
	}

	private void InitEvents()
	{
		EventAdapter<EHomeDormStoreEvent>.instance.RegisterEvent(EHomeDormStoreEvent.HomeDormHeroBackGroundChange, OnHomeDormHeroBackGroundChange);
	}

	private void DisposeEvents()
	{
		EventAdapter<EHomeDormStoreEvent>.instance.UnregisterEvent(EHomeDormStoreEvent.HomeDormHeroBackGroundChange, OnHomeDormHeroBackGroundChange);
	}

	private void OnHomeDormHeroBackGroundChange(EHomeDormStoreEvent eHomeDormStoreEvent, VarList varList)
	{
		RefreshCellView();
	}
}
