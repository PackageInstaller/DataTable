using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Common;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleGameEvent_LinkVehicle : ModuleGameEvent_Base
{
	protected const string TXT_LEVEL = "txt_level";

	protected const string REWARD_LIST = "reward_list";

	protected const string ON_CLICK_HELP = "onClick_help";

	protected const string SCROLL_TO = "scroll_to";

	protected const string MODULE_COMMON_LEFT_TIME = "module_commonLeftTime";

	protected const string TXT_TIME = "txt_time";

	protected const string TXT_DESC6 = "txt_desc6";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected LGridViewBinderModuleWrap<CellLinkVehicleRewardItem> m_rewardList;

	protected LButtonBinderWrap<UnityAction> m_onClickHelp;

	protected LGridViewBinderWrapInt m_scrollTo;

	protected UIBindingBinderWrap<ModuleCommonLeftTime> m_moduleCommonLeftTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc6;

	protected const string VIEWPORT = "Viewport";

	protected const string CELL_LOCK_CONDITION = "cellLockCondition";

	protected const string GRID_LOCK_CONDITION = "grid_lockCondition";

	protected const string GRID_VIEW_REWARD_LIST = "gridView_rewardList";

	protected const string CLIP_RECT = "clipRect";

	protected RectTransform m_viewport;

	protected RectTransform m_cellLockCondition;

	protected RectTransform m_gridLockCondition;

	protected LGridView m_gridViewRewardList;

	protected RectTransform m_clipRect;

	private const string MOVE_TO_TAG = "linkVehicleMoveto";

	private int m_actId;

	private bool m_inited;

	private TDGameEvents m_eventCfg;

	private GameEventData m_gameEventData;

	private TableComponent<CellLinkVehicleRewardItem> m_cellRewardItems;

	private List<GameEventRewardState> m_rewardStateList;

	private List<uint> m_canRewardList = new List<uint>();

	private uint[] m_canRewardArray;

	private int m_progressCellIndex = -1;

	private Vector2 m_clipRectOriginSize;

	private Vector2 m_clipRectOriginPos;

	private bool m_clipRectCached;

	private float m_appliedClipOver;

	private static readonly Vector3[] s_clipCorners = new Vector3[4];

	public override void BindComponent()
	{
		base.BindComponent();
		m_viewport = bind.GetComponent<RectTransform>("Viewport");
		m_cellLockCondition = bind.GetComponent<RectTransform>("cellLockCondition");
		m_gridLockCondition = bind.GetComponent<RectTransform>("grid_lockCondition");
		m_gridViewRewardList = bind.GetComponent<LGridView>("gridView_rewardList");
		m_clipRect = bind.GetComponent<RectTransform>("clipRect");
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_rewardList = new LGridViewBinderModuleWrap<CellLinkVehicleRewardItem>("reward_list", bind, this);
		m_onClickHelp = new LButtonBinderWrap<UnityAction>("onClick_help", bind);
		m_scrollTo = new LGridViewBinderWrapInt("scroll_to", bind);
		m_moduleCommonLeftTime = new UIBindingBinderWrap<ModuleCommonLeftTime>("module_commonLeftTime", bind, this);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_txtDesc6 = new LTextMeshProUGUIBinderWrap<string>("txt_desc6", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rewardList.Dispose();
		m_moduleCommonLeftTime.Dispose();
	}

	public override void Created()
	{
		base.Created();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegistEvent();
	}

	public override void OnClose()
	{
		m_inited = false;
		UnregistEvent();
		RestoreClipRect();
		base.OnClose();
	}

	private void RegistEvent()
	{
		m_onClickHelp.Add = OnClickHelp;
		m_cellRewardItems = AddComponent<TableComponent<CellLinkVehicleRewardItem>>();
		LGridView gridViewRewardList = m_gridViewRewardList;
		gridViewRewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridViewRewardList.cellOnUseDelegate, new CellOnUseDelegate(OnRewardListAdd));
		m_gridViewRewardList.onValueChanged.AddListener(OnRewardListScrolled);
	}

	private void UnregistEvent()
	{
		m_onClickHelp.Remove = OnClickHelp;
		LGridView gridViewRewardList = m_gridViewRewardList;
		gridViewRewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(gridViewRewardList.cellOnUseDelegate, new CellOnUseDelegate(OnRewardListAdd));
		m_gridViewRewardList.onValueChanged.RemoveListener(OnRewardListScrolled);
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		m_actId = actId;
		m_scrollTo.Value = 1;
		m_eventCfg = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		m_gameEventData = StoreManager.GetStore<GameEventStore>().GetHistoryGameEventData(m_actId);
		if (m_gameEventData == null)
		{
			return;
		}
		if (m_eventCfg.endShowType == 2)
		{
			m_txtTime.Value = TDWordsTable.Get("Modules_moduleActivityRewardsGuide_1004");
		}
		else
		{
			AzurWorld.CommonTimeManager.TryGetEndTime(m_eventCfg.timelimit, out var endTime);
			m_moduleCommonLeftTime.Value.SetLeftTime(endTime);
		}
		m_txtDesc6.Value = m_eventCfg.desc.value;
		m_canRewardList.Clear();
		m_rewardStateList = m_gameEventData.GetAllRewardStates();
		for (int i = 0; i < m_rewardStateList.Count; i++)
		{
			if (m_rewardStateList.get_Item(i).reward_state == ActivityRewardState.ArsFinish)
			{
				m_canRewardList.Add((uint)m_rewardStateList.get_Item(i).reward_id);
			}
		}
		m_canRewardArray = m_canRewardList.ToArray();
		m_progressCellIndex = GetProgressCellIndex();
		if (m_inited)
		{
			RefreshRewardList();
		}
		else
		{
			InitRewardList();
		}
		if (!isRefresh)
		{
			MoveToIndex();
		}
		if (m_rewardStateList.Count > 0)
		{
			m_txtLevel.Value = m_rewardStateList.get_Item(m_rewardStateList.Count - 1).reward_val.ToString();
		}
		m_inited = true;
	}

	private void MoveToIndex()
	{
		int firstFinishOrProcessIndex = m_gameEventData.GetFirstFinishOrProcessIndex();
		int inputIndex = ((firstFinishOrProcessIndex >= 1) ? (firstFinishOrProcessIndex - 1) : 0);
		if (m_inited)
		{
			m_gridViewRewardList.FocusItemIndex(inputIndex, force: true);
			return;
		}
		NewOrResetTimer("linkVehicleMoveto", (float _) =>
		{
			if (bShow)
			{
				m_gridViewRewardList.FocusItemIndex(inputIndex, force: true);
			}
		}, 0.2f);
	}

	private void InitRewardList()
	{
		ResetContentSpacing();
		m_gridViewRewardList.totalCount = m_rewardStateList.Count;
		m_gridViewRewardList.ReloadData();
	}

	private void RefreshRewardList()
	{
		m_gridViewRewardList.RefreshCells();
	}

	private void ResetContentSpacing()
	{
		m_gridViewRewardList.gridGridSpacing = Vector2.zero;
		if (!(m_gridViewRewardList.content == null))
		{
			GridLayoutGroup component = m_gridViewRewardList.content.GetComponent<GridLayoutGroup>();
			if (component != null)
			{
				component.spacing = Vector2.zero;
			}
			RectMask2D rectMask2D = m_gridViewRewardList.viewport?.GetComponent<RectMask2D>();
			if (rectMask2D != null)
			{
				rectMask2D.softness = new Vector2Int(50, 0);
			}
		}
	}

	private int GetProgressCellIndex()
	{
		if (m_rewardStateList == null || m_rewardStateList.Count == 0)
		{
			return -1;
		}
		for (int i = 0; i < m_rewardStateList.Count; i++)
		{
			if (m_rewardStateList.get_Item(i).reward_state == ActivityRewardState.ArsNone)
			{
				return i;
			}
		}
		return -1;
	}

	private void OnRewardListAdd(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellLinkVehicleRewardItem cellLinkVehicleRewardItem = m_cellRewardItems.Spawn(cell.gameObject, id);
		int? preRewardId = null;
		int num = id - 1;
		if (num >= 0)
		{
			preRewardId = m_rewardStateList.get_Item(num).reward_id;
		}
		cellLinkVehicleRewardItem.SetData(m_rewardStateList.get_Item(id), preRewardId, OnClickReward, id, id == m_rewardStateList.Count - 1, m_clipRect, id == m_progressCellIndex);
	}

	private void OnRewardListScrolled(Vector2 position)
	{
		UpdateClipRectOverscroll();
	}

	private void UpdateClipRectOverscroll()
	{
		if (m_clipRect == null)
		{
			return;
		}
		RectTransform viewport = m_gridViewRewardList.viewport;
		RectTransform content = m_gridViewRewardList.content;
		if (viewport == null || content == null)
		{
			return;
		}
		if (!m_clipRectCached)
		{
			m_clipRectOriginSize = m_clipRect.sizeDelta;
			m_clipRectOriginPos = m_clipRect.anchoredPosition;
			m_clipRectCached = true;
		}
		GetWorldRangeX(viewport, out var minX, out var maxX);
		GetWorldRangeX(content, out var minX2, out var maxX2);
		if (minX2 >= minX && maxX2 <= maxX)
		{
			if (!(Mathf.Abs(0f - m_appliedClipOver) < 0.1f))
			{
				ShrinkClipRect(0f);
			}
			return;
		}
		float num = maxX - maxX2;
		float num2 = minX2 - minX;
		float num3;
		if (num > 0f)
		{
			num3 = num;
		}
		else
		{
			num3 = ((num2 > 0f) ? (0f - num2) : 0f);
		}
		float num4 = m_clipRect.lossyScale.x;
		if (num4 <= 0f)
		{
			num4 = 1f;
		}
		float num5 = num3 / num4;
		if (!(Mathf.Abs(num5 - m_appliedClipOver) < 0.1f))
		{
			ShrinkClipRect(num5);
		}
	}

	private void ShrinkClipRect(float overLocal)
	{
		Vector2 clipRectOriginSize = m_clipRectOriginSize;
		Vector2 clipRectOriginPos = m_clipRectOriginPos;
		Vector2 pivot = m_clipRect.pivot;
		if (overLocal > 0f)
		{
			clipRectOriginSize.x -= overLocal;
			clipRectOriginPos.x -= overLocal * pivot.x;
		}
		else if (overLocal < 0f)
		{
			clipRectOriginSize.x += overLocal;
			clipRectOriginPos.x -= overLocal * (1f - pivot.x);
		}
		m_clipRect.sizeDelta = clipRectOriginSize;
		m_clipRect.anchoredPosition = clipRectOriginPos;
		m_appliedClipOver = overLocal;
		foreach (CellLinkVehicleRewardItem cellRewardItem in m_cellRewardItems)
		{
			cellRewardItem.SetupCurveClipMaterial();
		}
	}

	private void RestoreClipRect()
	{
		if (m_clipRect != null && m_clipRectCached)
		{
			m_clipRect.sizeDelta = m_clipRectOriginSize;
			m_clipRect.anchoredPosition = m_clipRectOriginPos;
		}
		m_clipRectCached = false;
		m_appliedClipOver = 0f;
	}

	private static void GetWorldRangeX(RectTransform rt, out float minX, out float maxX)
	{
		rt.GetWorldCorners(s_clipCorners);
		minX = float.MaxValue;
		maxX = float.MinValue;
		for (int i = 0; i < s_clipCorners.Length; i++)
		{
			if (s_clipCorners[i].x < minX)
			{
				minX = s_clipCorners[i].x;
			}
			if (s_clipCorners[i].x > maxX)
			{
				maxX = s_clipCorners[i].x;
			}
		}
	}

	private void OnClickHelp()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("groupId", m_eventCfg.help);
		UIManager.Open("PageCommonIntroductionNew", luaOptions);
	}

	private void OnClickReward(int rewardGroupId)
	{
		StoreManager.GetStore<GameEventStore>().ActivityRewardGet(m_canRewardArray, (uint)rewardGroupId, (bool succ) =>
		{
			if (bShow)
			{
				RefreshRewardList();
			}
		});
	}
}
