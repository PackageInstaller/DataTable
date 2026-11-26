using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Flows;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Gameplay.Manager.UIManager;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Setting;
using Lens.Gameplay.UI;
using Lens.Gameplay.World;
using Pathfinding.Clipper2Lib;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class MultiPlayerCityMgr : BasePlay
{
	private enum UISwitchRequestState
	{
		None,
		Pending
	}

	public struct RangeData
	{
		public int id;

		public CommonPolygon inRangePolygon;

		public CommonPolygon outRangePolygon;
	}

	public static bool OpenMultiPlayerCity = true;

	private const string KEY_IS_OPEN_MULTI_PLAYER_CITY = "IsOpenMultiPlayerCity_{0}";

	private Dictionary<int, List<RangeData>> m_RangeDataDict = new Dictionary<int, List<RangeData>>();

	private List<Vector3> m_TempPosList = new List<Vector3>();

	private bool m_IsUISwitchOn;

	private UISwitchRequestState m_UISwitchRequestState;

	private bool m_IsInMultiPlayerCity;

	private int m_PlayerPosInAreaId;

	private int m_AreaId;

	private int m_LineId;

	private int m_NetMsgSeqId;

	private double m_EnterTime;

	private bool m_IsWaitingRsp;

	private bool m_IsSceneLoaded;

	private bool m_IsFullReconnecting;

	private float m_CurTime;

	private bool m_IsStoryForbidSwitching;

	private bool m_HasLeftByStory;

	private HashSet<MultiPlayerCityForbidReason> m_ForbidReasonSet = new HashSet<MultiPlayerCityForbidReason>();

	private IEffect m_Effect;

	private int m_EffectId;

	private EntityHandle m_EffectHost;

	private AzurPlayCommonDegradeItem m_degradeItem;

	private readonly List<GameObject> m_DebugRangeObjects = new List<GameObject>();

	private GameObject m_DebugRangeRoot;

	private const string GAME_MOUNT_DISMOUNT_DELAY = "MULTIMAINCITY_MOUNT_DISMOUNT_DELAY";

	private const string WORDS_MOUNT_DISMOUNT_TIP = "ui_multimaincity_mount_dismount_tip";

	private const int DEFAULT_MOUNT_DISMOUNT_DELAY_SEC = 5;

	private const string TIMER_TAG_MOUNT_DISMOUNT = "MultiPlayerCityMountDismount";

	private int m_PendingDismountTimerId = -1;

	private bool m_IsPendingDismount;

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		m_NetMsgSeqId = 0;
		m_ForbidReasonSet.Clear();
		float num = TDGameTable.QueryFloat(ConstType.MULTI_PLAYER_CITY_EXPAND_RANGE);
		foreach (KeyValuePair<int, TDWorldArea> item2 in TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance())
		{
			TDWorldArea value = item2.Value;
			if (value.isMultiPlayerCity == 0)
			{
				continue;
			}
			RangeData item = new RangeData
			{
				id = value.id
			};
			value.verticesVStr.ToListVec3(ref m_TempPosList);
			item.inRangePolygon = new CommonPolygon();
			item.inRangePolygon.Init(m_TempPosList, value.areaPos.ToVec3());
			item.outRangePolygon = new CommonPolygon();
			PathD pathD = new PathD();
			foreach (Vector3 tempPos in m_TempPosList)
			{
				pathD.Add(new PointD(tempPos.x, tempPos.z));
			}
			PathsD pathsD = Clipper.InflatePaths(new PathsD { pathD }, num, JoinType.Square, EndType.Polygon);
			if (pathsD.Count > 0 && ((List<PathD>)pathsD).get_Item(0).Count >= 3)
			{
				List<Vector3> list = new List<Vector3>(((List<PathD>)pathsD).get_Item(0).Count);
				foreach (PointD item3 in ((List<PathD>)pathsD).get_Item(0))
				{
					list.Add(new Vector3((float)item3.x, 0f, (float)item3.y));
				}
				item.outRangePolygon.Init(list, value.areaPos.ToVec3());
			}
			else
			{
				item.outRangePolygon.Init(m_TempPosList, value.areaPos.ToVec3());
			}
			if (!m_RangeDataDict.TryGetValue(value.sceneId, out var value2))
			{
				value2 = new List<RangeData>();
				m_RangeDataDict.set_Item(value.sceneId, value2);
			}
			value2.Add(item);
		}
		m_IsInMultiPlayerCity = false;
		ResetUISwitchRequest();
		m_AreaId = 0;
		m_LineId = 0;
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryStart, OnStoryStart);
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryEnd, OnStoryEnd);
		ListenNetMsg(CSProtoIDType.CSProtoEnterAreaLineResult, OnReqMultiCityResult);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnFullReconnectEnd);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.ReconnectFailure, OnFullReconnectEnd);
		RegisterMountDelayEvents();
		m_IsFullReconnecting = false;
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		m_NetMsgSeqId = 0;
		CancelPendingDismount();
		UnregisterMountDelayEvents();
		m_ForbidReasonSet.Clear();
		m_RangeDataDict.Clear();
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryStart, OnStoryStart);
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryEnd, OnStoryEnd);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnFullReconnectEnd);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.ReconnectFailure, OnFullReconnectEnd);
		CancelNetMsg(CSProtoIDType.CSProtoEnterAreaLineResult, OnReqMultiCityResult);
		m_IsInMultiPlayerCity = false;
		ResetUISwitchRequest();
		m_AreaId = 0;
		m_LineId = 0;
		m_IsWaitingRsp = false;
		m_IsSceneLoaded = false;
		m_CurTime = 0f;
		m_PlayerPosInAreaId = 0;
		if (m_Effect != null)
		{
			try
			{
				MediaPackUtility.MediaPackRemoveImmediately(m_EffectHost, m_EffectId);
			}
			catch (Exception)
			{
			}
		}
		m_Effect = null;
		m_EffectHost = null;
		m_EffectId = 0;
		m_IsFullReconnecting = false;
	}

	private void OnStartFullReconnect(EGameConnectStatus id, VarList args)
	{
		m_IsInMultiPlayerCity = false;
		m_AreaId = 0;
		m_LineId = 0;
		m_IsFullReconnecting = true;
	}

	private void OnFullReconnectEnd(EGameConnectStatus id, VarList args)
	{
		m_IsFullReconnecting = false;
	}

	private string GetPlayerIsOpenMultiPlayerCityKey()
	{
		try
		{
			return $"IsOpenMultiPlayerCity_{NetManager.PlayerID}";
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.Message);
			return "IsOpenMultiPlayerCity_{0}";
		}
	}

	private void OnTransferSceneEnd(EGameFlowEvent id, VarList args)
	{
		TryEnterMultiPlayerCity(isManualChange: false);
	}

	private void OnReqMultiCityResult(int errorCode, object msgData)
	{
		uint num = (msgData as SCEnterWorldAreaLineResult)?.errorCode ?? 0;
		if (errorCode != 0 || num != 0)
		{
			FinishUISwitchRequest(success: false);
		}
		RefreshWaitRsp();
	}

	private void OnStoryStart(EStoryEvent id, VarList args)
	{
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(args.GetInt(0));
		if (data.storyType != 1 && data.storyType != 2)
		{
			m_HasLeftByStory = IsInMultiPlayerCity();
			ForbidEnter(forbid: true, MultiPlayerCityForbidReason.Story);
		}
	}

	private void OnStoryEnd(EStoryEvent id, VarList args)
	{
		ForbidEnter(forbid: false, MultiPlayerCityForbidReason.Story);
		if (m_HasLeftByStory)
		{
			m_HasLeftByStory = false;
		}
	}

	public bool OnWorldMapSync(WorldMapNotify mapNotify)
	{
		if (mapNotify.cmd != 256)
		{
			return false;
		}
		bool flag = mapNotify.areaId != 0;
		bool isInMultiPlayerCity = m_IsInMultiPlayerCity;
		FinishUISwitchRequest(flag);
		bool flag2 = ChangeMultiCityState(flag, (int)mapNotify.areaId, (int)mapNotify.areaLine);
		RefreshWaitRsp();
		if (flag2)
		{
			PlayEffect();
		}
		if (flag != isInMultiPlayerCity)
		{
			ChangeDensityLevel();
			if (!flag)
			{
				FunctionJumpManager.Instance.Close(40000);
				return flag2;
			}
			TryScheduleDismountOnEnterMultiCity();
		}
		return flag2;
	}

	private void RefreshWaitRsp()
	{
		bool isWaitingRsp = m_IsWaitingRsp;
		m_IsWaitingRsp = false;
		if (isWaitingRsp)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.MultiPlayerCityReqStateChange, VarList.Get() < m_IsWaitingRsp);
		}
	}

	private void PlayEffect()
	{
		if (m_IsStoryForbidSwitching)
		{
			m_IsStoryForbidSwitching = false;
			return;
		}
		if (m_Effect != null && m_Effect.gameObject != null)
		{
			m_Effect.gameObject.SetActive(value: false);
			m_Effect.gameObject.SetActive(value: true);
			GameAudioManager.PlaySound("Play_SFX_System_UI_MultiplayerHub_SwitchComplete");
			return;
		}
		m_EffectHost = EntityManager.ControllingEntity;
		if (m_EffectHost != null && m_EffectHost.IsValid())
		{
			MediaPackOption option = default;
			option.Reset();
			option.packName = "pre_RippleRing_01";
			option.entity = m_EffectHost;
			option.duration = 999999f;
			option.bindType = EEffectBindType.World;
			option.bindTarget = EEffectBindTarget.Self;
			option.createCallback = OnEffectCreated;
			m_EffectId = MediaPackUtility.MediaPackPlay(option);
		}
		GameAudioManager.PlaySound("Play_SFX_System_UI_MultiplayerHub_SwitchComplete");
	}

	private void ChangeDensityLevel()
	{
		if (m_IsInMultiPlayerCity)
		{
			GameSettingManager.ApplySetting(SettingType.MultiPlayerDensityLevel);
		}
		else
		{
			GameSettingManager.ApplySetting(SettingType.AOI);
		}
	}

	public void SetActive()
	{
		if (m_Effect != null && m_Effect.gameObject != null)
		{
			m_Effect.gameObject.SetActive(value: false);
			m_Effect.gameObject.SetActive(value: true);
		}
	}

	private void OnEffectCreated(IEffect obj)
	{
		m_Effect = obj;
		if (m_Effect != null && m_Effect.gameObject != null)
		{
			m_Effect.gameObject.SetActive(value: false);
			m_Effect.gameObject.SetActive(value: true);
		}
	}

	private bool ChangeMultiCityState(bool isIn, int areaId, int lineId)
	{
		bool result = false;
		if (m_IsInMultiPlayerCity != isIn)
		{
			m_IsInMultiPlayerCity = isIn;
			_ = m_AreaId;
			m_AreaId = areaId;
			m_LineId = lineId;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.MultiPlayerCityChange, VarList.Get() < m_IsInMultiPlayerCity < m_AreaId < m_LineId < m_IsStoryForbidSwitching);
			result = true;
			if (isIn)
			{
				m_EnterTime = TimeUtility.NowServer;
			}
			else
			{
				_ = m_IsWaitingRsp;
				Math.Round(TimeUtility.NowServer - m_EnterTime);
				m_EnterTime = 0.0;
			}
		}
		else if (m_IsInMultiPlayerCity && (m_AreaId != areaId || m_LineId != lineId))
		{
			m_AreaId = areaId;
			m_LineId = lineId;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.MultiPlayerCityLineChange, VarList.Get() < m_IsInMultiPlayerCity < m_AreaId < m_LineId);
			result = true;
		}
		return result;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			m_CurTime += deltaTime;
			if (m_CurTime > 2f)
			{
				m_CurTime = 0f;
				TryEnterMultiPlayerCity(isManualChange: false);
			}
		}
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
		CancelPendingDismount();
		m_IsSceneLoaded = false;
	}

	private void OnSceneLoaded(EWorldEvent id, VarList args)
	{
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		m_IsSceneLoaded = true;
		RefreshWaitRsp();
		m_PlayerPosInAreaId = 0;
		TryEnterMultiPlayerCity(isManualChange: false);
	}

	public int CalcCurPosAreaId()
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (!m_RangeDataDict.TryGetValue(curWorldId, out var value))
		{
			return 0;
		}
		Vector3? vector = EntityManager.ControllingEntity?.GetEntity<AliveEntity>()?.transform?.position;
		if (!vector.HasValue)
		{
			return m_AreaId;
		}
		int num = 0;
		CommonPolygon commonPolygon = null;
		foreach (RangeData item in value)
		{
			if (item.id == m_AreaId)
			{
				commonPolygon = item.outRangePolygon;
			}
			if (item.inRangePolygon.IsInPolygon(vector.GetValueOrDefault()))
			{
				num = item.id;
				break;
			}
		}
		if (num > 0)
		{
			return num;
		}
		if (commonPolygon != null && commonPolygon.IsInPolygon(vector.GetValueOrDefault()))
		{
			return m_AreaId;
		}
		return num;
	}

	public bool IsMultiPlayerCityFuncValid()
	{
		if (!OpenMultiPlayerCity)
		{
			return false;
		}
		if (!StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(1600))
		{
			return false;
		}
		return true;
	}

	private bool InnerReqEnterScene(int areaId, int lineId, bool isManualChange, bool isForbid)
	{
		_ = EntityManager.ControllingEntity?.GetEntity<AliveEntity>()?.transform?.position;
		if (m_IsWaitingRsp)
		{
			return false;
		}
		if (areaId > 0)
		{
			Action<BlockedReason> onBlocked = null;
			if (isManualChange)
			{
				onBlocked = OnFuncBlocked;
			}
			if (!FunctionJumpManager.Instance.Open(40000, null, onBlocked))
			{
				return false;
			}
			TryScheduleDismountOnEnterMultiCity();
		}
		else
		{
			CancelPendingDismount();
		}
		m_IsWaitingRsp = true;
		m_NetMsgSeqId++;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.MultiPlayerCityReqStateChange, VarList.Get() < m_IsWaitingRsp);
		int bitReason = (isManualChange ? 1 : 2);
		if (isForbid)
		{
			bitReason = 3;
		}
		AzurWorld.service.RequestEnterScene(AzurWorld.Instance.CurWorldId, 0, ETranslateLoadingType.Default, isReconnect: false, areaId, lineId, OnReqCb, (uint)bitReason);
		return true;
	}

	private void OnFuncBlocked(BlockedReason obj)
	{
		WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_multimaincity_maincityconflicttip"));
	}

	private void OnReqCb(int errorcode, object msgdata)
	{
		if (errorcode != 0)
		{
			FinishUISwitchRequest(success: false);
		}
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("MultiPlayerCityMgr.OnUpdate", Macro.EWorldDegradeSlot.MultiPlayerCityMgr);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}

	public void ForbidEnter(bool forbid, MultiPlayerCityForbidReason reason)
	{
		bool flag = m_ForbidReasonSet.Count > 0;
		if (forbid)
		{
			m_ForbidReasonSet.Add(reason);
		}
		else
		{
			m_ForbidReasonSet.Remove(reason);
		}
		bool flag2 = m_ForbidReasonSet.Count > 0;
		if (flag != flag2)
		{
			AzurWorld.playerMgr?.DispatchEvent(EPlayerEvent.EMultiPlayerForbidChange);
			if (flag2)
			{
				IsInMultiPlayerCity();
			}
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.MultiPlayerCityForbidChange);
		}
	}

	public bool TryEnterMultiPlayerCity(bool isManualChange, int lineId = 0)
	{
		int num = CalcCurPosAreaId();
		if (num != m_PlayerPosInAreaId)
		{
			m_PlayerPosInAreaId = num;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.MultiPlayerCityAreaChange);
		}
		return TryChangeMultiPlayerCity(isEnter: true, num, lineId, isManualChange);
	}

	public void LeaveMultiPlayerCity(bool isManualChange, bool isForbid = false)
	{
		TryChangeMultiPlayerCity(isEnter: false, 0, 0, isManualChange, isForbid);
	}

	public bool IsMultiPlayerCityValid()
	{
		if (IsInMultiPlayerCity())
		{
			return true;
		}
		bool flag = IsMultiPlayerCityFuncValid();
		bool flag2 = IsForbidden();
		bool flag3 = m_PlayerPosInAreaId > 0;
		if (flag & flag3)
		{
			return !flag2;
		}
		return false;
	}

	public void RefreshCurPlayerUISwitch()
	{
		m_IsUISwitchOn = PlayerPrefsUtility.GetInt(GetPlayerIsOpenMultiPlayerCityKey()) == 1;
	}

	public bool IsReqEnterMulityPlayerCity()
	{
		return m_IsWaitingRsp;
	}

	public bool IsInMultiPlayerCity()
	{
		return m_IsInMultiPlayerCity;
	}

	public int GetAreaId()
	{
		return m_AreaId;
	}

	public int GetLineId()
	{
		return m_LineId;
	}

	public bool IsUISwitchOn()
	{
		return m_IsUISwitchOn;
	}

	public bool IsForbidden()
	{
		return m_ForbidReasonSet.Count > 0;
	}

	public void SetMultiPlayerCityModel(bool isOpenMulti, int lineId)
	{
		if (isOpenMulti)
		{
			if ((!m_IsUISwitchOn || m_AreaId <= 0 || m_LineId != lineId) && TryBeginUISwitchRequest() && !TryEnterMultiPlayerCity(isManualChange: true, lineId))
			{
				FinishUISwitchRequest(success: false);
			}
		}
		else if (m_IsUISwitchOn)
		{
			m_IsUISwitchOn = false;
			LeaveMultiPlayerCity(isManualChange: true);
			PlayerPrefsUtility.SetInt(GetPlayerIsOpenMultiPlayerCityKey(), 0);
		}
	}

	private bool TryBeginUISwitchRequest()
	{
		if (IsUISwitchRequestPending())
		{
			return false;
		}
		m_UISwitchRequestState = UISwitchRequestState.Pending;
		return true;
	}

	private bool IsUISwitchRequestPending()
	{
		return m_UISwitchRequestState == UISwitchRequestState.Pending;
	}

	private void ResetUISwitchRequest()
	{
		m_UISwitchRequestState = UISwitchRequestState.None;
	}

	private void FinishUISwitchRequest(bool success)
	{
		if (IsUISwitchRequestPending())
		{
			ResetUISwitchRequest();
			if (success)
			{
				m_IsUISwitchOn = true;
				PlayerPrefsUtility.SetInt(GetPlayerIsOpenMultiPlayerCityKey(), 1);
			}
		}
	}

	private bool TryChangeMultiPlayerCity(bool isEnter, int areaId, int lineId, bool isManualChange, bool isForbid = false)
	{
		if (isEnter)
		{
			if (!IsMultiPlayerCityFuncValid())
			{
				return false;
			}
			if (IsForbidden())
			{
				return false;
			}
			if (!IsUISwitchOn() && !IsUISwitchRequestPending())
			{
				return false;
			}
			if (!m_IsSceneLoaded || GameFlow.inLoading || m_IsFullReconnecting)
			{
				return false;
			}
		}
		else
		{
			if (GameFlow.inLoading)
			{
				return false;
			}
			if (!IsInMultiPlayerCity())
			{
				return false;
			}
		}
		if (areaId == m_AreaId && (lineId == m_LineId || lineId == 0))
		{
			return false;
		}
		return InnerReqEnterScene(areaId, lineId, isManualChange, isForbid);
	}

	public void DebugShowCityRangePolygons(float height = 1.5f)
	{
		DebugHideCityRangePolygons();
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (!m_RangeDataDict.TryGetValue(curWorldId, out var value) || value.Count == 0)
		{
			return;
		}
		m_DebugRangeRoot = new GameObject("MultiPlayerCityRangeDebug");
		foreach (RangeData item in value)
		{
			int id = item.id;
			CreateRangeDebugObject("InRange_" + id, item.inRangePolygon, height + 0.2f, new Color(0.15f, 0.9f, 0.25f));
			id = item.id;
			CreateRangeDebugObject("OutRange_" + id, item.outRangePolygon, height, new Color(1f, 0.75f, 0.1f));
		}
	}

	public void DebugHideCityRangePolygons()
	{
		foreach (GameObject debugRangeObject in m_DebugRangeObjects)
		{
			if (!(debugRangeObject == null))
			{
				MeshFilter component = debugRangeObject.GetComponent<MeshFilter>();
				if (component != null && component.sharedMesh != null)
				{
					UnityEngine.Object.Destroy(component.sharedMesh);
				}
				MeshRenderer component2 = debugRangeObject.GetComponent<MeshRenderer>();
				if (component2 != null && component2.sharedMaterial != null)
				{
					UnityEngine.Object.Destroy(component2.sharedMaterial);
				}
				UnityEngine.Object.Destroy(debugRangeObject);
			}
		}
		m_DebugRangeObjects.Clear();
		if (m_DebugRangeRoot != null)
		{
			UnityEngine.Object.Destroy(m_DebugRangeRoot);
			m_DebugRangeRoot = null;
		}
	}

	private void CreateRangeDebugObject(string name, CommonPolygon polygon, float height, Color color)
	{
		IReadOnlyList<Vector3> readOnlyList = polygon?.Vertices;
		if (readOnlyList == null || readOnlyList.Count < 3)
		{
			return;
		}
		List<int> list = TriangulateXZ(readOnlyList);
		if (list == null || list.Count < 3)
		{
			MJLog.LogError("[MultiPlayerCity][DebugRange]TriangulateFail [{0}]", name, ELogModule.MultiPlayerCity);
			return;
		}
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			zero += readOnlyList.get_Item(i);
		}
		zero /= (float)readOnlyList.Count;
		float y = height;
		if (Physics.Raycast(new Vector3(zero.x, zero.y + 500f, zero.z), Vector3.down, out var hitInfo, 2000f))
		{
			y = hitInfo.point.y + height;
		}
		List<Vector3> list2 = new List<Vector3>(readOnlyList.Count);
		for (int j = 0; j < readOnlyList.Count; j++)
		{
			list2.Add(new Vector3(readOnlyList.get_Item(j).x, y, readOnlyList.get_Item(j).z));
		}
		Mesh mesh = new Mesh
		{
			name = name
		};
		mesh.SetVertices(list2);
		mesh.SetTriangles(list, 0);
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		GameObject gameObject = new GameObject(name);
		if (m_DebugRangeRoot != null)
		{
			gameObject.transform.SetParent(m_DebugRangeRoot.transform, worldPositionStays: false);
		}
		gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
		gameObject.AddComponent<MeshRenderer>().sharedMaterial = CreateRangeDebugMaterial(color);
		m_DebugRangeObjects.Add(gameObject);
	}

	private static Material CreateRangeDebugMaterial(Color color)
	{
		Shader shader = Shader.Find("Lens Render Pipeline/Standard/Unlit");
		if (shader == null)
		{
			shader = Shader.Find("Universal Render Pipeline/Unlit");
		}
		if (shader == null)
		{
			shader = Shader.Find("Sprites/Default");
		}
		if (shader == null)
		{
			MJLog.LogError("[MultiPlayerCity][DebugRange]NoShader", ELogModule.MultiPlayerCity);
			return null;
		}
		Material material = new Material(shader);
		if (material.HasProperty("_BaseColor"))
		{
			material.SetColor("_BaseColor", color);
		}
		else if (material.HasProperty("_Color"))
		{
			material.SetColor("_Color", color);
		}
		return material;
	}

	private static List<int> TriangulateXZ(IReadOnlyList<Vector3> polygon)
	{
		int count = polygon.Count;
		float num = 0f;
		for (int i = 0; i < count; i++)
		{
			Vector3 vector = polygon.get_Item(i);
			Vector3 vector2 = polygon.get_Item((i + 1) % count);
			num += vector.x * vector2.z - vector2.x * vector.z;
		}
		bool ccw = num > 0f;
		List<int> list = new List<int>(count);
		for (int j = 0; j < count; j++)
		{
			list.Add(j);
		}
		List<int> list2 = new List<int>((count - 2) * 6);
		int num2 = count * count + 4;
		while (list.Count > 3 && num2-- > 0)
		{
			bool flag = false;
			for (int k = 0; k < list.Count; k++)
			{
				int num3 = list.get_Item((k - 1 + list.Count) % list.Count);
				int num4 = list.get_Item(k);
				int num5 = list.get_Item((k + 1) % list.Count);
				if (!IsConvexVertex(polygon.get_Item(num3), polygon.get_Item(num4), polygon.get_Item(num5), ccw))
				{
					continue;
				}
				bool flag2 = false;
				for (int l = 0; l < list.Count; l++)
				{
					int num6 = list.get_Item(l);
					if (num6 != num3 && num6 != num4 && num6 != num5 && IsPointStrictlyInTriangleXZ(polygon.get_Item(num6), polygon.get_Item(num3), polygon.get_Item(num4), polygon.get_Item(num5)))
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					AppendDoubleSidedTriangle(list2, num3, num4, num5);
					list.RemoveAt(k);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return null;
			}
		}
		if (list.Count == 3)
		{
			AppendDoubleSidedTriangle(list2, list.get_Item(0), list.get_Item(1), list.get_Item(2));
		}
		return list2;
	}

	private static bool IsConvexVertex(Vector3 prev, Vector3 curr, Vector3 next, bool ccw)
	{
		float num = (curr.x - prev.x) * (next.z - curr.z) - (curr.z - prev.z) * (next.x - curr.x);
		if (!ccw)
		{
			return num < -1E-06f;
		}
		return num > 1E-06f;
	}

	private static bool IsPointStrictlyInTriangleXZ(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
	{
		float num = CrossZ(a, b, p);
		float num2 = CrossZ(b, c, p);
		float num3 = CrossZ(c, a, p);
		bool flag = num > 1E-05f && num2 > 1E-05f && num3 > 1E-05f;
		bool flag2 = num < -1E-05f && num2 < -1E-05f && num3 < -1E-05f;
		return flag | flag2;
	}

	private static float CrossZ(Vector3 a, Vector3 b, Vector3 p)
	{
		return (b.x - a.x) * (p.z - a.z) - (b.z - a.z) * (p.x - a.x);
	}

	private static void AppendDoubleSidedTriangle(List<int> triangles, int i0, int i1, int i2)
	{
		triangles.Add(i0);
		triangles.Add(i1);
		triangles.Add(i2);
		triangles.Add(i0);
		triangles.Add(i2);
		triangles.Add(i1);
	}

	private void RegisterMountDelayEvents()
	{
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerMountStateChangeEvent, OnPlayerMountStateChange);
	}

	private void UnregisterMountDelayEvents()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerMountStateChangeEvent, OnPlayerMountStateChange);
	}

	private void OnPlayerMountStateChange(EPlayerEvent id, VarList args)
	{
		if (args != null && !args.GetBool(0))
		{
			CancelPendingDismount();
		}
	}

	private int GetMountDismountDelaySec()
	{
		TDGame data = TDGameTable.GetData("MULTIMAINCITY_MOUNT_DISMOUNT_DELAY");
		if (data == null)
		{
			return 5;
		}
		int num = TDGameExtend.intVal(data);
		if (num <= 0)
		{
			return 5;
		}
		return num;
	}

	private static bool IsPlayerRiding()
	{
		MyPlayerData myPlayerData = AzurWorld.playerMgr?.myPlayerData;
		if (myPlayerData == null)
		{
			return false;
		}
		if (!myPlayerData.isMountMainControl)
		{
			return myPlayerData.mapData.GetPlayerInMountStatus();
		}
		return true;
	}

	private void TryScheduleDismountOnEnterMultiCity()
	{
		if (!m_IsStoryForbidSwitching && IsPlayerRiding())
		{
			CancelPendingDismount();
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_multimaincity_mount_dismount_tip", 0));
			OnMountDismountDelayEnd();
		}
	}

	private void OnMountDismountDelayEnd()
	{
		m_PendingDismountTimerId = -1;
		m_IsPendingDismount = false;
		if (IsPlayerRiding())
		{
			TryExitFaceMode();
			AzurWorld.mountMgr.ForceLeaveMount();
		}
	}

	private static void TryExitFaceMode()
	{
		CameraFixedFollow cameraFixedFollow = (CameraManager.GetTactics() as RiderCameraTacticsManager)?.fixFollow;
		if ((object)cameraFixedFollow != null && cameraFixedFollow.isInFace)
		{
			cameraFixedFollow.ZoomOutWithTarget();
		}
		else if (UIManager.GetPage(UIPageName.pageFaceIn) != null)
		{
			UIManager.Close(UIPageName.pageFaceIn);
		}
	}

	private void CancelPendingDismount()
	{
		if (m_PendingDismountTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_PendingDismountTimerId);
		}
		m_PendingDismountTimerId = -1;
		m_IsPendingDismount = false;
	}
}
