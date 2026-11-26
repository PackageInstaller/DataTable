using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMultiTeamHubNestCoop : UIModule, IUpdateSystem
{
	private const string ON_CLICK_FILTER = "ON_CLICK_FILTER";

	private const string ON_CLICK_REFRESH = "ON_CLICK_REFRESH";

	private const string ON_CLICK_SWITCH = "ON_CLICK_SWITCH";

	private const string TXT_SWITCH_TO_ONLY_ABLE_TO_JOIN = "TXT_SWITCH_TO_ONLY_ABLE_TO_JOIN";

	private const string ACTIVE_EMPTY = "ACTIVE_EMPTY";

	private const string ACTIVE_SWITCH_IS_ON = "ACTIVE_SWITCH_IS_ON";

	private const string ACTIVE_SWITCH_IS_OFF = "ACTIVE_SWITCH_IS_OFF";

	private const string TXT_EMPTY = "TXT_EMPTY";

	private const string TXT_REFRESH_COUNTDOWN = "TXT_REFRESH_COUNTDOWN";

	private const string ALPHA_REFRESH = "ALPHA_REFRESH";

	private const string ACTIVE_REFRESH_COUNTDOWN = "ACTIVE_REFRESH_COUNTDOWN";

	private const string ACTIVE_REFRESH_BLOCK = "ACTIVE_REFRESH_BLOCK";

	private LButtonBinderWrap<UnityAction> m_onClickFilter;

	private LButtonBinderWrap<UnityAction> m_onClickRefresh;

	private LButtonBinderWrap<UnityAction> m_onClickSwitch;

	private LTextMeshProUGUIBinderWrap<string> m_txtSwitchToOnlyAbleToJoin;

	private GameObjectBinderWrapBool m_activeEmpty;

	private GameObjectBinderWrapBool m_activeSwitchIsOn;

	private GameObjectBinderWrapBool m_activeSwitchIsOff;

	private LTextMeshProUGUIBinderWrap<string> m_txtEmpty;

	private LTextMeshProUGUIBinderWrap<string> m_txtRefreshCountdown;

	private CanvasGroupBinderWrapFloat m_alphaRefresh;

	private GameObjectBinderWrapBool m_activeRefreshCountdown;

	private GameObjectBinderWrapBool m_activeRefreshBlock;

	private const string HUB_NEST_COOP_PARAMS = "hubNestCoopParams";

	private const string CURVE_HOLDER = "curveHolder";

	private const string ANIM_LIST = "anim_List";

	private const string ANIM_CURVE_LAYOUT_GROUP = "animCurveLayoutGroup";

	private const string P_RECT_SCROLL = "p_rectScroll";

	private const string ANIM_FILTER_BLACK = "anim_filter_black";

	private const string LIST_CONTENT = "list_content";

	private const string REFRESH_DARK_HELPER = "refreshDarkHelper";

	private HubNestCoopParamsComp m_hubNestCoopParams;

	private LAnimationCurveHolder m_curveHolder;

	private Animation m_animList;

	private LAnimCurveLayoutGroup m_animCurveLayoutGroup;

	private RectTransform m_pRectScroll;

	private Animator m_animFilterBlack;

	private LList m_listContent;

	private UIDarkenSafeHelper m_refreshDarkHelper;

	private List<TempNestCoopTeamInfo> cacheTeamInfoList;

	private Dictionary<int, CellMultiTeamHubNestCoopTeamInfo> index2TeamInfoDict = new Dictionary<int, CellMultiTeamHubNestCoopTeamInfo>();

	private LList infoList;

	private TableComponent<CellMultiTeamHubNestCoopTeamInfo> m_TableNestCoopTeamInfo;

	private int refreshTimerId = -1;

	private float countDown;

	protected Vector2 p_direction = Vector2.zero;

	protected int? p_fingerId;

	protected Vector2 p_lastPosition = Vector2.zero;

	protected float p_dragSpeed;

	protected float p_totalDragDistance;

	protected float p_curOffset;

	protected bool bIsDraging;

	protected int m_curIndex;

	private const float ELASTIC_MAX = 0.1f;

	protected float p_elastic;

	private bool bEnableClickCard = true;

	private bool bIsJumpToTarget;

	private float jumpLerpTime;

	private float jumpLerpStartValue;

	private float jumpLerpEndValue;

	private float jumpEndElastic;

	private int tempJumpIndex = -1;

	private bool bAppendToNearest;

	private bool bIsHiding;

	private float hideLerpTime;

	private float hideLerpStartValue;

	private float hideLerpEndValue;

	private List<GameObject> animCurveLayoutTargets = new List<GameObject>();

	private bool isRevertAnim
	{
		get
		{
			if (m_animCurveLayoutGroup != null)
			{
				return m_animCurveLayoutGroup.reverseLayoutProperty;
			}
			return false;
		}
	}

	private int maxIndex
	{
		get
		{
			if (cacheTeamInfoList != null)
			{
				return cacheTeamInfoList.Count - 1;
			}
			return -1;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_hubNestCoopParams = bind.GetComponent<HubNestCoopParamsComp>("hubNestCoopParams");
		m_curveHolder = bind.GetComponent<LAnimationCurveHolder>("curveHolder");
		m_animList = bind.GetComponent<Animation>("anim_List");
		m_animCurveLayoutGroup = bind.GetComponent<LAnimCurveLayoutGroup>("animCurveLayoutGroup");
		m_pRectScroll = bind.GetComponent<RectTransform>("p_rectScroll");
		m_animFilterBlack = bind.GetComponent<Animator>("anim_filter_black");
		m_listContent = bind.GetComponent<LList>("list_content");
		m_refreshDarkHelper = bind.GetComponent<UIDarkenSafeHelper>("refreshDarkHelper");
		m_onClickFilter = new LButtonBinderWrap<UnityAction>("ON_CLICK_FILTER", bind);
		m_onClickRefresh = new LButtonBinderWrap<UnityAction>("ON_CLICK_REFRESH", bind);
		m_onClickSwitch = new LButtonBinderWrap<UnityAction>("ON_CLICK_SWITCH", bind);
		m_txtSwitchToOnlyAbleToJoin = new LTextMeshProUGUIBinderWrap<string>("TXT_SWITCH_TO_ONLY_ABLE_TO_JOIN", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("ACTIVE_EMPTY", bind);
		m_activeSwitchIsOn = new GameObjectBinderWrapBool("ACTIVE_SWITCH_IS_ON", bind);
		m_activeSwitchIsOff = new GameObjectBinderWrapBool("ACTIVE_SWITCH_IS_OFF", bind);
		m_txtEmpty = new LTextMeshProUGUIBinderWrap<string>("TXT_EMPTY", bind);
		m_txtRefreshCountdown = new LTextMeshProUGUIBinderWrap<string>("TXT_REFRESH_COUNTDOWN", bind);
		m_alphaRefresh = new CanvasGroupBinderWrapFloat("ALPHA_REFRESH", bind);
		m_activeRefreshCountdown = new GameObjectBinderWrapBool("ACTIVE_REFRESH_COUNTDOWN", bind);
		m_activeRefreshBlock = new GameObjectBinderWrapBool("ACTIVE_REFRESH_BLOCK", bind);
	}

	public override void Created()
	{
		m_txtEmpty.Value = TDWordsTable.GetValue("multiteamhub_nestcoop_ui_4");
		m_txtSwitchToOnlyAbleToJoin.Value = TDWordsTable.GetValue("multiteamhub_nestcoop_ui_5");
		m_onClickFilter.Add = OnClickFilter;
		m_onClickSwitch.Add = OnClickSwitch;
		m_onClickRefresh.Add = OnClickRefresh;
		infoList = m_listContent;
		LList lList = infoList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddInfo));
		m_TableNestCoopTeamInfo = AddComponent<TableComponent<CellMultiTeamHubNestCoopTeamInfo>>();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RegisterEvents();
		RegisterDragEvent();
	}

	public override void OnClose()
	{
		UnRegisterDragEvent();
		UnRegisterEvents();
		LList lList = infoList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddInfo));
		ResetRefreshTimer();
	}

	private void RegisterEvents()
	{
		EventAdapter<EMultiTeamHubStoreEvent>.instance.Listen(EMultiTeamHubStoreEvent.TeamInfoUpdate, OnTeamInfoUpdate);
		EventAdapter<EMultiTeamHubStoreEvent>.instance.Listen(EMultiTeamHubStoreEvent.JoinTeamFailed, OnJoinTeamFailed);
		EventAdapter<EMultiTeamHubStoreEvent>.instance.Listen(EMultiTeamHubStoreEvent.NestCoop_FilterConditionUpdate, OnFilterConditionUpdate);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EMultiTeamHubStoreEvent>.instance.Cancel(EMultiTeamHubStoreEvent.TeamInfoUpdate, OnTeamInfoUpdate);
		EventAdapter<EMultiTeamHubStoreEvent>.instance.Cancel(EMultiTeamHubStoreEvent.JoinTeamFailed, OnJoinTeamFailed);
		EventAdapter<EMultiTeamHubStoreEvent>.instance.Cancel(EMultiTeamHubStoreEvent.NestCoop_FilterConditionUpdate, OnFilterConditionUpdate);
	}

	public void SetOnShow()
	{
		MultiTeamHubStore store = StoreManager.GetStore<MultiTeamHubStore>();
		store.ResetFilters();
		bool isOn = store.NestCoop_GetOnlyJoinable();
		UpdateSwitchState(isOn);
		UpdateCountDownState(countDown > 0f);
		RefreshInfo(showEmpty: true);
		Refresh();
	}

	public void RefreshInfo(bool showEmpty = false)
	{
		ResetAnimParams();
		ClearTeamInfoDict();
		if (showEmpty)
		{
			cacheTeamInfoList = null;
			RefreshEmptyState();
			infoList.totalCount = 0;
			infoList.ReloadData();
			ReCollectTargets(reset: true);
			m_animList.Stop();
		}
		else
		{
			MultiTeamHubStore store = StoreManager.GetStore<MultiTeamHubStore>();
			bool isOnlyJoinable = store.NestCoop_GetOnlyJoinable();
			cacheTeamInfoList = store.NestCoop_GetShowTeamInfo(isOnlyJoinable);
			RefreshEmptyState();
			RefreshFilterState();
			infoList.totalCount = cacheTeamInfoList.Count;
			infoList.ReloadData();
			ReCollectTargets();
			SetDefaultTargetIndex();
			m_animList.Stop();
			m_animList.Play();
		}
		CheckAddRefreshTimer();
	}

	private void SetDefaultTargetIndex()
	{
		if (cacheTeamInfoList != null)
		{
			int count = cacheTeamInfoList.Count;
			int num = 0;
			if (count > 4)
			{
				num = ((!AppConfigManager.IsPcPlatformForUI) ? 2 : 3);
			}
			else
			{
				num = ((count > 2) ? (count - 1 - 1) : 0);
			}
			SetTargetIndex(num, immediately: true);
		}
	}

	private void ClearTeamInfoDict()
	{
		index2TeamInfoDict.Clear();
	}

	private void UpdateAllTeamInfoDict()
	{
		index2TeamInfoDict.Clear();
		if (cacheTeamInfoList == null || m_TableNestCoopTeamInfo == null)
		{
			return;
		}
		for (int i = 0; i < cacheTeamInfoList.Count; i++)
		{
			TempNestCoopTeamInfo tempNestCoopTeamInfo = cacheTeamInfoList.get_Item(i);
			foreach (CellMultiTeamHubNestCoopTeamInfo item in m_TableNestCoopTeamInfo)
			{
				if (item.m_TeamInfo?.teamId == tempNestCoopTeamInfo.teamId)
				{
					index2TeamInfoDict.set_Item(i, item);
				}
			}
		}
	}

	private void UpdateSingleTeamInfo(int index, CellMultiTeamHubNestCoopTeamInfo info)
	{
		index2TeamInfoDict.set_Item(index, info);
	}

	private void RefreshEmptyState()
	{
		int num = cacheTeamInfoList?.Count ?? 0;
		m_activeEmpty.Value = num <= 0;
	}

	private void RefreshFilterState()
	{
		bool value = StoreManager.GetStore<MultiTeamHubStore>().NestCoop_CheckHasFilterCondition();
		m_animFilterBlack.SetBool("On", value);
	}

	private void OnAddInfo(GameObject go, int index, bool isAnim)
	{
		CellMultiTeamHubNestCoopTeamInfo cellMultiTeamHubNestCoopTeamInfo = m_TableNestCoopTeamInfo.Spawn(go, index);
		if (cacheTeamInfoList != null)
		{
			TempNestCoopTeamInfo data = cacheTeamInfoList.get_Item(index);
			cellMultiTeamHubNestCoopTeamInfo.SetData(data);
			cellMultiTeamHubNestCoopTeamInfo.m_IndexAction = OnClickCard;
			cellMultiTeamHubNestCoopTeamInfo.m_ShowPlayerInfo = ShowPlayerInfo;
			UpdateSingleTeamInfo(index, cellMultiTeamHubNestCoopTeamInfo);
			if (index == m_curIndex)
			{
				cellMultiTeamHubNestCoopTeamInfo.SetSelectedAnim(isSelected: true);
			}
		}
	}

	private void OnClickFilter()
	{
		UIManager.Open("pageMultiTeamHubNestCoopSortFilter");
	}

	private void OnClickRefresh()
	{
		if (refreshTimerId == -1)
		{
			StoreManager.GetStore<MultiTeamHubStore>().NestCoop_UpdateManuallyRefreshTime();
			CheckAddRefreshTimer();
			Refresh();
			GameAudioManager.PlaySound("Play_SFX_System_UI_Nest_Refresh");
		}
	}

	private void CheckAddRefreshTimer()
	{
		ResetRefreshTimer();
		MultiTeamHubStore store = StoreManager.GetStore<MultiTeamHubStore>();
		double nowServer = TimeUtility.NowServer;
		double num = store.NestCoop_GetLastManuallyRefreshServerTime();
		int intVal = TDGameTable.GetData("MULTITEAMHUB_NESTCOOP_CD_BUTTON").intVal;
		int num2 = (int)Math.Floor(nowServer - num);
		if (num2 >= 0 && num2 <= intVal)
		{
			countDown = intVal - num2;
			refreshTimerId = TimerMgr.instance.Repeat(UpdateRefreshTimer, 1f);
			UpdateCountDownState(countDown > 0f);
			UpdateRefreshTimer(0f);
		}
	}

	private void Refresh()
	{
		StoreManager.GetStore<MultiTeamHubStore>().NestCoop_ReqRefresh(enableCacheInfoShuffle: true);
	}

	private void UpdateRefreshTimer(float delta)
	{
		countDown -= delta;
		m_txtRefreshCountdown.Value = $"{Math.Ceiling(countDown)}S";
		if (countDown <= 0f)
		{
			ResetRefreshTimer();
		}
	}

	private void ResetRefreshTimer()
	{
		if (refreshTimerId != -1)
		{
			TimerMgr.instance.Stop(refreshTimerId);
			refreshTimerId = -1;
		}
		countDown = 0f;
		UpdateCountDownState(showRefreshCountDown: false);
	}

	private void UpdateCountDownState(bool showRefreshCountDown)
	{
		m_activeRefreshCountdown.Value = showRefreshCountDown;
		m_activeRefreshBlock.Value = showRefreshCountDown;
		if (showRefreshCountDown)
		{
			m_refreshDarkHelper.SetGray();
			m_alphaRefresh.Value = 0.5f;
		}
		else
		{
			m_refreshDarkHelper.ResetColors();
			m_alphaRefresh.Value = 1f;
		}
	}

	private void UpdateSwitchState(bool isOn)
	{
		m_activeSwitchIsOn.Value = isOn;
		m_activeSwitchIsOff.Value = !isOn;
	}

	private void OnClickSwitch()
	{
		MultiTeamHubStore store = StoreManager.GetStore<MultiTeamHubStore>();
		bool flag = store.NestCoop_GetOnlyJoinable();
		flag = !flag;
		store.NestCoop_SetOnlyJoinableFilter(flag);
		UpdateSwitchState(flag);
		RefreshInfo();
	}

	private void OnClickCard(int teamId)
	{
		if (cacheTeamInfoList == null || (bAppendToNearest && p_totalDragDistance > 0.01f))
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < cacheTeamInfoList.Count; i++)
		{
			if (cacheTeamInfoList.get_Item(i).teamId == teamId)
			{
				num = i;
			}
		}
		if (num != m_curIndex)
		{
			SetTargetIndex(num, immediately: false);
		}
	}

	public void OnTeamInfoUpdate(EMultiTeamHubStoreEvent id, VarList args)
	{
		RefreshInfo();
	}

	public void OnJoinTeamFailed(EMultiTeamHubStoreEvent id, VarList args)
	{
		if (args.GetInt(0) != 22)
		{
			return;
		}
		double num = StoreManager.GetStore<MultiTeamHubStore>().NestCoop_GetLastRefreshServerTime();
		double nowServer = TimeUtility.NowServer;
		int intVal = TDGameTable.GetData("MULTITEAMHUB_NESTCOOP_WAITTIME").intVal;
		if (nowServer - num >= (double)intVal)
		{
			Refresh();
		}
		else
		{
			if (cacheTeamInfoList == null)
			{
				return;
			}
			int num2 = args.GetInt(1);
			int num3 = -1;
			for (int i = 0; i < cacheTeamInfoList.Count; i++)
			{
				if (cacheTeamInfoList.get_Item(i).teamId == num2)
				{
					num3 = i;
				}
			}
			if (num3 == -1)
			{
				return;
			}
			if (bIsHiding)
			{
				for (int j = 0; j <= maxIndex; j++)
				{
					animCurveLayoutTargets.get_Item(j).transform.GetComponent<LAnimCurveLayoutItem>().timeOffset = 0f;
				}
			}
			bool flag = true;
			float timeOffset;
			if ((num3 != m_curIndex) ? (num3 < m_curIndex) : (m_curIndex > 0))
			{
				timeOffset = m_animCurveLayoutGroup.timeDeltaProperty;
				for (int k = 0; k < num3; k++)
				{
					animCurveLayoutTargets.get_Item(k).transform.GetComponent<LAnimCurveLayoutItem>().timeOffset = timeOffset;
				}
			}
			else
			{
				timeOffset = 0f - m_animCurveLayoutGroup.timeDeltaProperty;
				for (int l = num3 + 1; l <= maxIndex; l++)
				{
					animCurveLayoutTargets.get_Item(l).transform.GetComponent<LAnimCurveLayoutItem>().timeOffset = timeOffset;
				}
			}
			bIsHiding = true;
			hideLerpStartValue = timeOffset;
			hideLerpTime = 0f;
			float offsetByIndex = GetOffsetByIndex(m_curIndex);
			float num4 = p_curOffset - offsetByIndex;
			if (index2TeamInfoDict.TryGetValue(num3, out var value))
			{
				value.PlayHideAnim();
			}
			cacheTeamInfoList.RemoveAt(num3);
			animCurveLayoutTargets.RemoveAt(num3);
			UpdateAllTeamInfoDict();
			if (num3 != m_curIndex && num3 > m_curIndex)
			{
				p_curOffset = GetOffsetByIndex(m_curIndex) + num4;
			}
			UpdateCurrOffset();
			if (index2TeamInfoDict.TryGetValue(m_curIndex, out var value2))
			{
				value2.SetSelectedAnim(isSelected: true);
			}
			RefreshEmptyState();
		}
	}

	private void OnFilterConditionUpdate(EMultiTeamHubStoreEvent id, VarList args)
	{
		RefreshFilterState();
	}

	private void ShowPlayerInfo(Transform trans, int teamId, int playerId)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		if (playerId == (int)myPlayerId || cacheTeamInfoList == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < cacheTeamInfoList.Count; i++)
		{
			if (cacheTeamInfoList.get_Item(i).teamId == teamId)
			{
				num = i;
			}
		}
		Vector2 zero = Vector2.zero;
		if (StoreManager.GetStore<MultiTeamHubStore>().bFake && playerId < 100)
		{
			playerId = (int)myPlayerId;
		}
		Vector3 vector = UIManager.root.InverseTransformPoint(trans.position);
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		if (num <= m_curIndex)
		{
			int num2 = (isPcPlatformForUI ? 470 : 120);
			zero.x = vector.x + (float)num2;
			zero.y = -143f;
		}
		else
		{
			int num3 = (isPcPlatformForUI ? (-478) : (-710));
			zero.x = vector.x + (float)num3;
			zero.y = -143f;
		}
		AzurWorld.FriendManager.ViewPlayerInfoWithBgCloseNoConsume((uint)playerId, null, EFriendTeamType.MultiPlayer, zero, null);
	}

	private void ResetAnimParams()
	{
		p_fingerId = null;
		p_lastPosition = Vector2.zero;
		p_dragSpeed = 0f;
		p_totalDragDistance = 0f;
		p_curOffset = 0f;
		bIsDraging = false;
		p_elastic = 0f;
		bEnableClickCard = true;
		bIsJumpToTarget = false;
		jumpLerpTime = 0f;
		jumpLerpStartValue = 0f;
		jumpLerpEndValue = 0f;
		jumpEndElastic = 0f;
		tempJumpIndex = -1;
		bAppendToNearest = false;
		bIsHiding = false;
		hideLerpTime = 0f;
		hideLerpStartValue = 0f;
		hideLerpEndValue = 0f;
	}

	private void ReCollectTargets(bool reset = false)
	{
		if (reset)
		{
			animCurveLayoutTargets.Clear();
			m_animCurveLayoutGroup.SetTargetList(null);
			return;
		}
		animCurveLayoutTargets.Clear();
		Transform transform = infoList.gameObject.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child.gameObject.activeSelf)
			{
				LAnimCurveLayoutItem component = child.GetComponent<LAnimCurveLayoutItem>();
				if ((bool)component)
				{
					component.timeOffset = 0f;
				}
				animCurveLayoutTargets.Add(child.gameObject);
			}
		}
		m_animCurveLayoutGroup.SetTargetList(animCurveLayoutTargets);
	}

	private void OnUIDragStart(Gesture gesture)
	{
		if (cacheTeamInfoList == null || cacheTeamInfoList.Count == 0)
		{
			return;
		}
		if (m_animList.isPlaying)
		{
			float length = m_animList.clip.length;
			if (m_animList.get_Item(m_animList.clip.name).time / length < m_hubNestCoopParams.inAnimDragPercent)
			{
				return;
			}
		}
		if (!p_fingerId.HasValue && (bool)m_pRectScroll.gameObject)
		{
			Transform transform = gesture.go.transform;
			while ((bool)transform && transform != m_pRectScroll.gameObject.transform)
			{
				transform = transform.parent;
			}
			if ((bool)transform)
			{
				p_fingerId = gesture.fingerId;
				p_lastPosition = gesture.position;
				p_totalDragDistance = 0f;
				p_dragSpeed = 0f;
				ResetJumpParams();
				bIsDraging = false;
			}
		}
	}

	private void OnUIDragEnd(Gesture gesture)
	{
		if (cacheTeamInfoList != null && cacheTeamInfoList.Count != 0 && p_fingerId == gesture.fingerId)
		{
			DoGesture(gesture.position, 0f);
			p_fingerId = null;
			if (bIsDraging)
			{
				bAppendToNearest = true;
			}
			bIsDraging = false;
		}
	}

	private void DoGesture(Vector2 position, float deltaTime)
	{
		Vector2 vector = position - p_lastPosition;
		if (!(vector == Vector2.zero))
		{
			p_lastPosition = position;
			Vector2 lhs = vector / m_pRectScroll.rect.size.magnitude;
			float num = m_hubNestCoopParams.dragSpeed * Vector2.Dot(lhs, p_direction);
			if (deltaTime > 0f)
			{
				p_dragSpeed = num / deltaTime;
			}
			p_totalDragDistance = Math.Max(p_totalDragDistance + Math.Abs(num), 1f);
			if (p_totalDragDistance > 0.01f && !bIsDraging)
			{
				bIsDraging = true;
				AzurWorld.IntegrateMgr.FriendModule.ClosePlayerDetailPageIfOpen();
			}
			DoDrag(num);
		}
	}

	private void AppendToNearestIndex()
	{
		int nearestIndexByCurOffset = GetNearestIndexByCurOffset();
		float offsetByIndex = GetOffsetByIndex(nearestIndexByCurOffset);
		float x = p_curOffset - offsetByIndex;
		p_curOffset = offsetByIndex;
		if ((double)math.abs(x) > 0.0001)
		{
			p_elastic = x;
		}
	}

	private int GetNearestIndexByCurOffset()
	{
		int value = ((!isRevertAnim) ? ((int)Math.Ceiling((double)math.abs(p_curOffset / m_animCurveLayoutGroup.timeDeltaProperty) - 0.5)) : (maxIndex - (int)Math.Ceiling((double)math.abs(p_curOffset / m_animCurveLayoutGroup.timeDeltaProperty) - 0.5)));
		return Math.Clamp(value, 0, Math.Max(maxIndex, 0));
	}

	private float GetOffsetByIndex(int index)
	{
		if (isRevertAnim)
		{
			return (float)(-(maxIndex - index)) * m_animCurveLayoutGroup.timeDeltaProperty;
		}
		return (float)(-index) * m_animCurveLayoutGroup.timeDeltaProperty;
	}

	private void DoDrag(float distance)
	{
		if (p_elastic * distance < 0f)
		{
			if (p_elastic > 0f)
			{
				float num = Math.Max(p_elastic + distance, 0f);
				distance += p_elastic - num;
				p_elastic = num;
			}
			else
			{
				float num2 = Math.Min(p_elastic + distance, 0f);
				distance += p_elastic - num2;
				p_elastic = num2;
			}
		}
		float num3 = (float)(-Math.Max(maxIndex, 0)) * m_animCurveLayoutGroup.timeDeltaProperty;
		float num4 = 0f;
		p_curOffset += distance;
		if (p_curOffset < num3)
		{
			float num5 = num3 - p_curOffset;
			p_curOffset = num3;
			float num6 = 0.1f * p_elastic / (0.1f + p_elastic) - num5;
			p_elastic = 0.1f * num6 / (0.1f - num6);
		}
		else if (p_curOffset > num4)
		{
			float num7 = p_curOffset - num4;
			p_curOffset = num4;
			float num8 = 0.1f * p_elastic / (0.1f - p_elastic) + num7;
			p_elastic = 0.1f * num8 / (0.1f + num8);
		}
		ChangeTargetOffset(p_curOffset + p_elastic);
	}

	private void UpdateCurrOffset()
	{
		float num = (float)(-Math.Max(maxIndex, 0)) * m_animCurveLayoutGroup.timeDeltaProperty;
		float num2 = 0f;
		if (p_curOffset > num2 || p_curOffset < num)
		{
			if (p_curOffset < num)
			{
				p_curOffset = num;
			}
			else if (p_curOffset > num2)
			{
				p_curOffset = num2;
			}
		}
		ChangeTargetOffset(p_curOffset + p_elastic);
		m_animCurveLayoutGroup.CalculateAnimCurveLayout();
	}

	private void ChangeTargetOffset(float targetOffset)
	{
		m_animCurveLayoutGroup.timeShift = targetOffset;
		int nearestIndexByCurOffset = GetNearestIndexByCurOffset();
		nearestIndexByCurOffset = Math.Clamp(nearestIndexByCurOffset, 0, Math.Max(maxIndex, 0));
		if (nearestIndexByCurOffset == m_curIndex)
		{
			return;
		}
		if (tempJumpIndex != -1 && !bIsJumpToTarget)
		{
			if (tempJumpIndex != m_curIndex && index2TeamInfoDict.TryGetValue(m_curIndex, out var value))
			{
				value.SetSelectedAnim(isSelected: false);
			}
			tempJumpIndex = -1;
		}
		if (index2TeamInfoDict.TryGetValue(m_curIndex, out var value2))
		{
			value2.SetSelectedAnim(isSelected: false);
		}
		if (index2TeamInfoDict.TryGetValue(nearestIndexByCurOffset, out var value3))
		{
			value3.SetSelectedAnim(isSelected: true);
		}
		m_curIndex = nearestIndexByCurOffset;
	}

	private void SetTargetIndex(int index, bool immediately)
	{
		bIsJumpToTarget = false;
		if (immediately)
		{
			float offsetByIndex = GetOffsetByIndex(index);
			p_curOffset = offsetByIndex;
			p_elastic = 0f;
			ChangeTargetOffset(p_curOffset + p_elastic);
			return;
		}
		float offsetByIndex2 = GetOffsetByIndex(index);
		float num = offsetByIndex2 - p_curOffset;
		if (!((double)math.abs(num) < 0.01))
		{
			jumpLerpTime = 0f;
			int num2 = ((num * m_animCurveLayoutGroup.timeDeltaProperty > 0f) ? 1 : (-1));
			jumpEndElastic = (float)num2 * m_hubNestCoopParams.jumpToIndexEndElastic * m_animCurveLayoutGroup.timeDeltaProperty;
			jumpLerpStartValue = p_curOffset;
			jumpLerpEndValue = offsetByIndex2 + jumpEndElastic;
			bIsJumpToTarget = true;
			if (tempJumpIndex != -1 && tempJumpIndex != m_curIndex && index2TeamInfoDict.TryGetValue(tempJumpIndex, out var value))
			{
				value.SetSelectedAnim(isSelected: false);
			}
			tempJumpIndex = index;
			if (index2TeamInfoDict.TryGetValue(tempJumpIndex, out var value2))
			{
				value2.SetSelectedAnim(isSelected: true);
			}
		}
	}

	private void ResetJumpParams()
	{
		bIsJumpToTarget = false;
		if (tempJumpIndex != -1)
		{
			if (tempJumpIndex != m_curIndex && index2TeamInfoDict.TryGetValue(tempJumpIndex, out var value))
			{
				value.SetSelectedAnim(isSelected: false);
			}
			tempJumpIndex = -1;
		}
	}

	public void RegisterDragEvent()
	{
		ScreenTouch.OnUI_Touch += OnUIDragStart;
		ScreenTouch.OnUI_TouchEnd += OnUIDragEnd;
		if (isRevertAnim)
		{
			p_direction = new Vector2(-1f, 0f);
		}
		else
		{
			p_direction = new Vector2(1f, 0f);
		}
	}

	public void UnRegisterDragEvent()
	{
		ScreenTouch.OnUI_Touch -= OnUIDragStart;
		ScreenTouch.OnUI_TouchEnd -= OnUIDragEnd;
		p_fingerId = null;
	}

	public void OnUpdate(float time)
	{
		if (!m_animCurveLayoutGroup)
		{
			return;
		}
		if (bIsHiding)
		{
			DoHiding(time);
		}
		if (!p_fingerId.HasValue)
		{
			if (bIsJumpToTarget)
			{
				p_dragSpeed = 0f;
				bAppendToNearest = false;
				jumpLerpTime += time;
				float num = jumpLerpTime / m_hubNestCoopParams.jumpToIndexTime;
				if (num >= 1f)
				{
					ResetJumpParams();
				}
				num = Mathf.Clamp(num, 0f, 1f);
				float jumpCurveProgress = GetJumpCurveProgress(num);
				float num2 = jumpLerpStartValue + jumpCurveProgress * (jumpLerpEndValue - jumpLerpStartValue);
				p_curOffset = num2 - jumpEndElastic;
				p_elastic = jumpEndElastic;
				ChangeTargetOffset(p_curOffset + p_elastic);
				return;
			}
			if (bAppendToNearest && (double)p_dragSpeed <= 0.02)
			{
				p_dragSpeed = 0f;
				AppendToNearestIndex();
				bAppendToNearest = false;
			}
			if (p_elastic != 0f)
			{
				p_dragSpeed = 0f;
				p_elastic *= (float)Math.Pow(0.005, time);
				if ((double)Math.Abs(p_elastic) < 0.0001)
				{
					p_elastic = 0f;
				}
				ChangeTargetOffset(p_curOffset + p_elastic);
			}
			else if (p_dragSpeed != 0f)
			{
				p_dragSpeed *= (float)Math.Pow(0.01, time);
				if ((double)Math.Abs(p_dragSpeed) < 0.0001)
				{
					p_dragSpeed = 0f;
				}
				DoDrag(p_dragSpeed * time);
			}
		}
		else
		{
			Finger finger = ScreenTouch.instance.center.GetFinger(p_fingerId.Value);
			DoGesture(finger.position, time);
		}
	}

	private void DoHiding(float time)
	{
		bool flag = false;
		hideLerpTime += time;
		float num = hideLerpTime / m_hubNestCoopParams.removeAnimTime;
		if (num >= 1f)
		{
			bIsHiding = false;
		}
		num = Mathf.Clamp(num, 0f, 1f);
		float hideCurveProgress = GetHideCurveProgress(num);
		float timeOffset = hideLerpStartValue + hideCurveProgress * (hideLerpEndValue - hideLerpStartValue);
		for (int i = 0; i < animCurveLayoutTargets.Count; i++)
		{
			LAnimCurveLayoutItem component = animCurveLayoutTargets.get_Item(i).transform.GetComponent<LAnimCurveLayoutItem>();
			if ((bool)component && component.timeOffset != 0f)
			{
				component.timeOffset = timeOffset;
				flag = true;
			}
		}
		if (flag)
		{
			m_animCurveLayoutGroup.CalculateAnimCurveLayout();
		}
	}

	private float GetJumpCurveProgress(float t)
	{
		return m_curveHolder.curves.get_Item(0).Evaluate(t);
	}

	private float GetHideCurveProgress(float t)
	{
		return m_curveHolder.curves.get_Item(1).Evaluate(t);
	}
}
