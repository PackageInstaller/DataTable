using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI.Module;

public class ModuleMapAbbysInfo : ModuleMapInfoBase
{
	protected const string TEXT_DES = "text_des";

	protected const string LIST_BUFF_INFO = "list_buffInfo";

	protected const string LIST_NEWS_INFO = "list_newsInfo";

	private const string TOP = "top";

	private const string BOTTOM = "bottom";

	protected LTextMeshProUGUIBinderWrap<string> m_textDes;

	protected LListBinderModuleWrap<CellMapAbbysBuffInfo> m_listBuffInfo;

	protected LListBinderModuleWrap<CellMapAbbysNewsInfo> m_listNewsInfo;

	private UIBindingBinderWrap<CellMapCommonFrameTop> m_top;

	private UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	protected const string RECT_BUFFINFO_LIST = "rect_buffinfoList";

	protected const string RECT_NEWST_INFO_LIST = "rect_newstInfoList";

	protected const string RECT_BG = "rect_bg";

	protected RectTransform m_rectBuffinfoList;

	protected RectTransform m_rectNewstInfoList;

	protected RectTransform m_rectBg;

	private AbbysStore m_abbysStore;

	private TDAbbysTime m_tdAbbysTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectBuffinfoList = bind.GetComponent<RectTransform>("rect_buffinfoList");
		m_rectNewstInfoList = bind.GetComponent<RectTransform>("rect_newstInfoList");
		m_rectBg = bind.GetComponent<RectTransform>("rect_bg");
		m_textDes = new LTextMeshProUGUIBinderWrap<string>("text_des", bind);
		m_listBuffInfo = new LListBinderModuleWrap<CellMapAbbysBuffInfo>("list_buffInfo", bind, this);
		m_listNewsInfo = new LListBinderModuleWrap<CellMapAbbysNewsInfo>("list_newsInfo", bind, this);
		m_top = new UIBindingBinderWrap<CellMapCommonFrameTop>("top", bind, this);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listBuffInfo.Dispose();
		m_listNewsInfo.Dispose();
		m_top.Dispose();
		m_bottom.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_listBuffInfo.SetOnAddAction(OnAddBuffItem);
		m_listNewsInfo.SetOnAddAction(OnAddNewsItem);
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
	}

	private void RegisterEvents()
	{
		AzurWorld.abbysManager.RegisterEvent(EAbbysEvents.RotationUpdate, OnRotationUpdate);
		AzurWorld.MapMgr.RegisterEvent(EMapEvent.refreshNodeTrace, OnTraceInfoChanged);
	}

	private void UnRegisterEvents()
	{
		AzurWorld.abbysManager.UnregisterEvent(EAbbysEvents.RotationUpdate, OnRotationUpdate);
		AzurWorld.MapMgr.UnregisterEvent(EMapEvent.refreshNodeTrace, OnTraceInfoChanged);
	}

	public override void InitModule()
	{
		RefreshButtonState();
		m_tdAbbysTime = m_abbysStore.GetRotateModeTimeCfg();
		m_top.Value.SetData(new MapCommonFrameTopData
		{
			IconPath = (Node.iconPath ?? string.Empty),
			Name = (Node.name ?? string.Empty),
			Site = (Node.mapAreaName ?? string.Empty)
		});
		m_textDes.Value = Node.desc;
		OpenAbbysMapInfo();
	}

	private void OnRotationUpdate(EAbbysEvents id, VarList args)
	{
		InitModule();
	}

	private void OpenAbbysMapInfo()
	{
		bool flag = m_abbysStore.CheckRotationModeIsOpen();
		m_listBuffInfo.Count = (flag ? 1 : 0);
		m_listNewsInfo.Count = ((!flag) ? 1 : Enum.GetValues(typeof(MapAbbysNewsTitleEnum)).Length);
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectNewstInfoList);
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectBuffinfoList);
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectBg);
	}

	private void OnAddNewsItem(GameObject obj, int index, bool isAnimation, CellMapAbbysNewsInfo cell)
	{
		if (!(obj != null) || index < 0)
		{
			return;
		}
		if (!m_abbysStore.CheckRotationModeIsOpen())
		{
			AbyssModeType abyssEntranceProgressMode = m_abbysStore.GetAbyssEntranceProgressMode(preferRotationMode: false);
			OnRefreshAbbysNewsCell(MapAbbysNewsTitleEnum.LevelProgress, TDWordsTable.GetData("ui_abyss_rotation_progress").words.value, m_abbysStore.GetAbyssModeProgressText(abyssEntranceProgressMode), cell);
			return;
		}
		switch ((MapAbbysNewsTitleEnum)index)
		{
		case MapAbbysNewsTitleEnum.LevelProgress:
			OnRefreshAbbysNewsCell((MapAbbysNewsTitleEnum)index, TDWordsTable.GetData("ui_abyss_rotation_progress").words.value, TDWordsTable.Get("ui_abyss_map_entryfloor", m_abbysStore.AbbysLevelData.rotationModeBaseData.cur_level), cell);
			break;
		case MapAbbysNewsTitleEnum.RewardStarNum:
			OnRefreshAbbysNewsCell((MapAbbysNewsTitleEnum)index, TDWordsTable.GetData("ui_abyss_rotation_reward").words.value, StringTool.Format("{0}/<color=#8E836F>{1}</color>", m_abbysStore.AbbysLevelData.rotationModeBaseData.total_star, TDAbbysRewardTable.GetMaxStarByGroupID(m_tdAbbysTime.reward).num), cell);
			break;
		case MapAbbysNewsTitleEnum.TimeRemaining:
			OnRefreshAbbysNewsCell((MapAbbysNewsTitleEnum)index, TDWordsTable.GetData("ui_abyss_rotation_remaining_time").words.value, m_abbysStore.GetRotateModeTimeStr(isLimit: false), cell);
			break;
		default:
			MJLog.LogError("深渊地图信息 缺少title，需注册MapAbbysNewsTitleEnum");
			break;
		}
	}

	private void OnRefreshAbbysNewsCell(MapAbbysNewsTitleEnum type, string title, string content, CellMapAbbysNewsInfo cell)
	{
		cell.RefreshNews(type, title, content);
	}

	public void OnAddBuffItem(GameObject obj, int index, bool isAnimation, CellMapAbbysBuffInfo cell)
	{
		if (obj != null && index >= 0 && m_abbysStore.CheckRotationModeIsOpen() && !(m_tdAbbysTime == null) && m_tdAbbysTime.id != 0)
		{
			TDAbbysBuff data = TDBaseTable<TDAbbysBuffTable, TDAbbysBuff, int>.GetData(m_tdAbbysTime.buff);
			cell.RefreshBuff(index == 0, data, data.simpleDesc2.value, AbyssModeType.AbyssModeRotation);
		}
	}

	private void OnClickTrace()
	{
		NodeTargetInfo curNodeTargetTracing = StoreManager.GetStore<MapStore>().GetCurNodeTargetTracing();
		if (curNodeTargetTracing == null)
		{
			pageBigMap?.ExecuteNodeFunction();
		}
		else if (curNodeTargetTracing.nodeType == Node.type && curNodeTargetTracing.id == Node.id)
		{
			StoreManager.GetStore<MapStore>().DisposeNodeTarget();
		}
		else
		{
			pageBigMap?.ExecuteNodeFunction();
		}
	}

	public void OnTraceInfoChanged(EMapEvent e, VarList v)
	{
		RefreshButtonState();
	}

	private void RefreshButtonState()
	{
		m_bottom.Value.SetData(new MapCommonFrameBottomData
		{
			Layout = MapCommonFrameBottomLayout.Single,
			PrimaryText = TDWordsTable.GetValue("ui_moduleMapDungeonInfo_02"),
			SecondaryText = string.Empty,
			OnClickPrimary = OnClickTrace,
			OnClickSecondary = null
		});
	}

	public override void OnClose()
	{
		base.OnClose();
		UnRegisterEvents();
	}
}
