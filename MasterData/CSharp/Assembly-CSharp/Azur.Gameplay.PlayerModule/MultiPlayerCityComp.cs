using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Setting;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class MultiPlayerCityComp
{
	private enum ECreateState
	{
		Ready,
		CanCreate,
		NeedRequest
	}

	private PlayerDataCenter m_DataCenter;

	private PlayerManager m_PlayerMgr;

	private Vector3 m_PlayerPos;

	private List<MultiCityOtherPlayerData> m_CurOtherPlayerList = new List<MultiCityOtherPlayerData>();

	private Dictionary<uint, MultiCityOtherPlayerData> m_PresentPlayerId2AOIIdDict = new Dictionary<uint, MultiCityOtherPlayerData>();

	private Dictionary<uint, int> m_PlayerInteractSids = new Dictionary<uint, int>();

	private Dictionary<uint, MultiCityOtherPlayerData> m_PrepareToCreateDict = new Dictionary<uint, MultiCityOtherPlayerData>();

	public HashSet<uint> playerOnceAppearSet = new HashSet<uint>();

	private List<MultiCityOtherPlayerData> m_TempRemoveList = new List<MultiCityOtherPlayerData>();

	private List<uint> m_TempPrepareKeyList = new List<uint>();

	private List<ulong> m_PendingAppearReqList = new List<ulong>();

	private float m_FadeInDuration;

	private float m_FadeOutDuration;

	private float m_CurTime;

	private float m_RefreshCreateEntityTime;

	private const float AppearReqInterval = 2f;

	public void Init(PlayerManager mgr, PlayerDataCenter dataCenter)
	{
		m_PlayerMgr = mgr;
		m_DataCenter = dataCenter;
		m_FadeInDuration = TDGameTable.QueryFloat(ConstType.MULTIPLAYERCITY_FADEIN_DURATION, 1f);
		m_FadeOutDuration = TDGameTable.QueryFloat(ConstType.MULTIPLAYERCITY_FADEOUT_DURATION, 2f);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EOnOtherPlayerHeroEntityCreate, OnOtherPlayerEntityCreate);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EOnOtherPlayerReady, OnOtherPlayerReady);
		EventAdapter<EFriendStoreEvent>.instance.Listen(EFriendStoreEvent.RefreshFriendIDList, OnFriendChanged);
	}

	private void OnOtherPlayerHeroChange(long playerId, EPlayerInternalEvent id, VarList args)
	{
		if (IsInMultiPlayerCity() && m_PresentPlayerId2AOIIdDict.TryGetValue((uint)playerId, out var value))
		{
			RemoveInteract(value);
			AddInteract(value);
		}
	}

	private void OnOtherPlayerReady(EPlayerEvent id, VarList args)
	{
		if (!IsInMultiPlayerCity())
		{
			return;
		}
		uint num = args.GetUint(0);
		if (num == 0)
		{
			return;
		}
		playerOnceAppearSet.Remove(num);
		bool flag = m_PresentPlayerId2AOIIdDict.TryGetValue(num, out var value);
		_ = (AzurWorld.playerMgr.GetOtherPlayerData(num)?.mainControlFormationHero?.GetHeroEntity())?.GetEntity<AliveEntity>()?.data?.entityId;
		if (flag && value != null)
		{
			if (!value.isVisible)
			{
				DisposeUnit(value);
				value.fadeState = EMultiCityFadeState.Hidden;
			}
			else
			{
				AddInteract(value);
			}
		}
	}

	private void OnOtherPlayerEntityCreate(EPlayerEvent id, VarList args)
	{
		if (!IsInMultiPlayerCity())
		{
			return;
		}
		uint num = args.GetUint(0);
		if (num == 0)
		{
			return;
		}
		bool flag = m_PresentPlayerId2AOIIdDict.TryGetValue(num, out var value);
		EntityHandle entityHandle = AzurWorld.playerMgr.GetOtherPlayerData(num)?.mainControlFormationHero?.GetHeroEntity();
		int? num2 = entityHandle?.GetEntity<AliveEntity>()?.data?.entityId;
		if (!flag || value == null)
		{
			return;
		}
		int entityId = value.entityId;
		value.entityHandle = entityHandle;
		value.entityId = num2.GetValueOrDefault();
		if (!value.isVisible)
		{
			ForceEntityAlpha(value, 0f);
			value.fadeState = EMultiCityFadeState.Hidden;
			return;
		}
		if (entityId != 0 && entityId != num2 && value.fadeState != EMultiCityFadeState.Hidden)
		{
			RemoveInteract(value);
			value.fadeState = EMultiCityFadeState.Hidden;
		}
		TryInitOtherPlayerEntity(value);
		CheckFade(value);
	}

	private void OnFriendChanged(EFriendStoreEvent id, VarList args)
	{
		if (!IsInMultiPlayerCity())
		{
			return;
		}
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(6000);
		foreach (KeyValuePair<uint, MultiCityOtherPlayerData> item in m_PresentPlayerId2AOIIdDict)
		{
			MultiCityOtherPlayerData value = item.Value;
			if (m_PlayerInteractSids.TryGetValue(value.playerId, out var value2))
			{
				WorldInteractObject worldInteract = AzurWorld.InteractMgr.GetWorldInteract(value2);
				if (worldInteract != null)
				{
					WorldInteractData data2 = worldInteract.GetData();
					data2.SetLangString(data.desc, GetDisplayName(value, useRemarkRichColor: true));
					AzurWorld.InteractMgr.SetWorldInteractUI(data2, bForceRefreshUI: true);
				}
			}
		}
	}

	public void Dispose()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EOnOtherPlayerHeroEntityCreate, OnOtherPlayerEntityCreate);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EOnOtherPlayerReady, OnOtherPlayerReady);
		EventAdapter<EFriendStoreEvent>.instance.Cancel(EFriendStoreEvent.RefreshFriendIDList, OnFriendChanged);
		DisposeAllOtherPlayer();
	}

	public void DisposeAllOtherPlayer()
	{
		foreach (KeyValuePair<uint, MultiCityOtherPlayerData> item in m_PresentPlayerId2AOIIdDict)
		{
			MultiCityOtherPlayerData value = item.Value;
			AzurWorld.AOI.RemoveItem(value.aoiId);
			RemoveInteract(value);
			m_PlayerMgr.GetPlayerUnit(value.playerId)?.RemoveEvent(EPlayerInternalEvent.OnOtherPlayerHeroRefresh, OnOtherPlayerHeroChange);
			m_PlayerMgr.DisposeOtherPlayerUnit(value.playerId);
			value.playerData.ResetUnitData();
			ClassManager.Free(value);
		}
		m_PrepareToCreateDict.Clear();
		playerOnceAppearSet.Clear();
		m_PendingAppearReqList.Clear();
		m_PresentPlayerId2AOIIdDict.Clear();
		m_CurOtherPlayerList.Clear();
	}

	public void FadeOutAllOtherPlayer()
	{
		foreach (KeyValuePair<uint, MultiCityOtherPlayerData> item in m_PresentPlayerId2AOIIdDict)
		{
			item.Value.isDisappear = true;
		}
		RefreshVisible();
	}

	public bool OnPlayerAppear(uint playerId, OtherPlayerData data, bool hasAppearData = true)
	{
		if (!IsInMultiPlayerCity())
		{
			return false;
		}
		if (hasAppearData)
		{
			playerOnceAppearSet.Add(playerId);
		}
		Vector3 pos = Vector3.zero;
		if (data.mainControlFormationHero == null)
		{
			MJLog.LogError("[MultiPlayerCity]TryCreateOtherPlayer [{0}]", playerId, ELogModule.MultiTeam);
		}
		else if (data.mainControlFormationHero.createData == null)
		{
			MJLog.LogError("[MultiPlayerCity]TryCreateOtherPlayer createData [{0}]", playerId, ELogModule.MultiTeam);
		}
		else
		{
			pos = data.mainControlFormationHero.createData.position;
		}
		int aoiId = AzurWorld.AOI.CreateOtherPlayerEntity(new AOIBaseInfo
		{
			ignoreView = true,
			pos = pos,
			logicType = EAOILogicType.OtherPlayer,
			ignoreAoiHeightLimit = false
		}, playerId, OnPlayerInRange, OnPlayerOutOfRange);
		if (m_PresentPlayerId2AOIIdDict.Remove(playerId, out var value))
		{
			m_PrepareToCreateDict.Remove(playerId);
			AzurWorld.AOI.RemoveItem(value.aoiId);
			RemoveInteract(value);
		}
		else
		{
			value = ClassManager.Get<MultiCityOtherPlayerData>();
		}
		value.playerId = playerId;
		value.aoiId = aoiId;
		value.playerData = data;
		value.pos = pos;
		value.isDisappear = false;
		m_PresentPlayerId2AOIIdDict.set_Item(playerId, value);
		return true;
	}

	public bool OnPlayerDisappear(uint playerId)
	{
		if (!IsInMultiPlayerCity())
		{
			return false;
		}
		playerOnceAppearSet.Remove(playerId);
		m_PrepareToCreateDict.Remove(playerId);
		if (m_PresentPlayerId2AOIIdDict.TryGetValue(playerId, out var value))
		{
			value.isDisappear = true;
		}
		RefreshVisible();
		return true;
	}

	public void Update(float deltaTime)
	{
		if (IsInMultiPlayerCity())
		{
			m_CurTime += deltaTime;
			if (m_CurTime > 10f)
			{
				m_CurTime = 0f;
				RefreshVisible();
			}
			TickReconcile();
			m_RefreshCreateEntityTime += deltaTime;
			if (m_RefreshCreateEntityTime > 1f)
			{
				m_RefreshCreateEntityTime = 0f;
				RefreshCreateEntity();
			}
			FlushAppearReq();
		}
	}

	private void RefreshCreateEntity()
	{
		m_TempPrepareKeyList.Clear();
		m_TempPrepareKeyList.AddRange(m_PrepareToCreateDict.Keys);
		foreach (uint tempPrepareKey in m_TempPrepareKeyList)
		{
			if (m_PrepareToCreateDict.TryGetValue(tempPrepareKey, out var value))
			{
				ProcessCreate(value);
			}
		}
	}

	private ECreateState GetCreateState(MultiCityOtherPlayerData data)
	{
		if (data.entityHandle != null && data.entityHandle.IsValid())
		{
			return ECreateState.Ready;
		}
		if (m_PlayerMgr.GetPlayerUnit(data.playerId) != null)
		{
			return ECreateState.Ready;
		}
		if (playerOnceAppearSet.Contains(data.playerId) && m_PlayerMgr.GetPlayerData(data.playerId) != null)
		{
			return ECreateState.CanCreate;
		}
		return ECreateState.NeedRequest;
	}

	private void ProcessCreate(MultiCityOtherPlayerData data)
	{
		switch (GetCreateState(data))
		{
		case ECreateState.Ready:
			playerOnceAppearSet.Remove(data.playerId);
			if (data.isVisible)
			{
				AddInteract(data);
			}
			m_PrepareToCreateDict.Remove(data.playerId);
			break;
		case ECreateState.CanCreate:
			TryInitOtherPlayerEntity(data);
			playerOnceAppearSet.Remove(data.playerId);
			CheckFade(data);
			m_PrepareToCreateDict.Remove(data.playerId);
			break;
		case ECreateState.NeedRequest:
			m_PrepareToCreateDict.set_Item(data.playerId, data);
			MaybeRequestAppear(data);
			break;
		}
	}

	public void OnObjAppearReqError()
	{
		foreach (KeyValuePair<uint, MultiCityOtherPlayerData> item in m_PrepareToCreateDict)
		{
			item.Value.lastAppearReqTime = 0f;
		}
	}

	private void MaybeRequestAppear(MultiCityOtherPlayerData data)
	{
		if (!(Time.time - data.lastAppearReqTime < 2f) && TryGetAgentUid(data.playerId, out var agentUid))
		{
			data.lastAppearReqTime = Time.time;
			m_PendingAppearReqList.Add(agentUid);
		}
	}

	private void FlushAppearReq()
	{
		if (m_PendingAppearReqList.Count != 0)
		{
			SendObjAppearReq(m_PendingAppearReqList);
			m_PendingAppearReqList.Clear();
		}
	}

	private bool TryGetAgentUid(uint playerId, out ulong agentUid)
	{
		foreach (KeyValuePair<ulong, MultipleAoiRecord> item in AzurWorld.service.multipleAoiRecordDict)
		{
			if (item.Value.playerId == playerId)
			{
				agentUid = item.Key;
				return true;
			}
		}
		agentUid = 0uL;
		return false;
	}

	private void SendObjAppearReq(List<ulong> agentUids)
	{
		CSObjAppearReq data = new CSObjAppearReq
		{
			agentUids = agentUids.ToArray()
		};
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoObjAppearReq, data);
	}

	public void RefreshOtherPlayerPos(ulong entityUUID, Vector3 pos)
	{
		if (IsInMultiPlayerCity())
		{
			uint num = (uint)DataUtil.GetUuid2PlayerId(entityUUID);
			if (NetManager.PlayerID != num && m_PresentPlayerId2AOIIdDict.TryGetValue(num, out var value))
			{
				value.pos = pos;
				AzurWorld.AOI.SetPos(value.aoiId, pos);
			}
		}
	}

	public void OnMultiPlayerVisibleCountChange()
	{
		if (IsInMultiPlayerCity())
		{
			RefreshVisible();
		}
	}

	private OtherPlayerData OnPlayerInRange(int sId, uint playerId)
	{
		if (!m_PresentPlayerId2AOIIdDict.TryGetValue(playerId, out var value))
		{
			return null;
		}
		value.isInRange = true;
		RefreshVisible();
		return value?.playerData;
	}

	private void OnPlayerOutOfRange(int sId, uint playerId)
	{
		if (m_PresentPlayerId2AOIIdDict.TryGetValue(playerId, out var value))
		{
			value.isInRange = false;
			RefreshVisible();
		}
	}

	private void RefreshVisible()
	{
		Vector3? vector = EntityManager.ControllingEntity?.GetEntity<AliveEntity>()?.data?.transform?.position;
		if (!vector.HasValue)
		{
			return;
		}
		m_PlayerPos = vector.GetValueOrDefault();
		m_CurOtherPlayerList.Clear();
		foreach (KeyValuePair<uint, MultiCityOtherPlayerData> item in m_PresentPlayerId2AOIIdDict)
		{
			m_CurOtherPlayerList.Add(item.Value);
		}
		m_CurOtherPlayerList.Sort(SortFunc);
		int visibleCount = GetVisibleCount();
		for (int num = m_CurOtherPlayerList.Count - 1; num >= 0; num--)
		{
			MultiCityOtherPlayerData multiCityOtherPlayerData = m_CurOtherPlayerList.SafeGetDataSlient(num);
			if (multiCityOtherPlayerData != null)
			{
				bool isVisible = num < visibleCount && !multiCityOtherPlayerData.IsInvisible();
				_ = multiCityOtherPlayerData.isVisible;
				multiCityOtherPlayerData.isVisible = isVisible;
				if (multiCityOtherPlayerData.isVisible)
				{
					ProcessCreate(multiCityOtherPlayerData);
				}
				else
				{
					m_PrepareToCreateDict.Remove(multiCityOtherPlayerData.playerId);
				}
				if (multiCityOtherPlayerData.entityId == 0 && multiCityOtherPlayerData.entityHandle != null && multiCityOtherPlayerData.entityHandle.IsValid())
				{
					multiCityOtherPlayerData.entityId = multiCityOtherPlayerData.entityHandle.GetEntity<AliveEntity>().data.entityId;
				}
				CheckFade(multiCityOtherPlayerData);
			}
		}
	}

	private int GetVisibleCount()
	{
		if (AzurWorld.MultiPlayerCityMgr.IsForbidden())
		{
			return 0;
		}
		return GameSettingManager.GetSettingValue(SettingType.MultiPlayerNum, 0);
	}

	private void TickReconcile()
	{
		m_TempRemoveList.Clear();
		foreach (KeyValuePair<uint, MultiCityOtherPlayerData> item in m_PresentPlayerId2AOIIdDict)
		{
			MultiCityOtherPlayerData value = item.Value;
			CheckFade(value, isEnumerator: true);
			if (value.isDisappear && value.fadeState == EMultiCityFadeState.Hidden)
			{
				m_TempRemoveList.Add(item.Value);
			}
		}
		foreach (MultiCityOtherPlayerData tempRemove in m_TempRemoveList)
		{
			DisposeOtherPlayer(tempRemove);
		}
	}

	private void TryInitOtherPlayerEntity(MultiCityOtherPlayerData data)
	{
		if (data.entityHandle == null || !data.entityHandle.IsValid())
		{
			EntityHandle entityHandle = DoCreate(data);
			if (entityHandle != null && entityHandle.IsValid())
			{
				data.entityHandle = entityHandle;
				data.entityId = entityHandle.GetEntity<AliveEntity>().data.entityId;
			}
		}
		AddInteract(data);
	}

	private void CheckFade(MultiCityOtherPlayerData data, bool isEnumerator = false)
	{
		AliveEntity entity = data.entityHandle?.GetEntity<AliveEntity>();
		if (data.isVisible)
		{
			if (data.entityId > 0)
			{
				if (data.fadeState == EMultiCityFadeState.Hidden || data.fadeState == EMultiCityFadeState.FadingOut)
				{
					StartFadeIn(data, entity);
					data.fadeState = EMultiCityFadeState.FadingIn;
				}
				else if (data.fadeState == EMultiCityFadeState.FadingIn && TimeUtility.NowServer >= data.fadeEndTime)
				{
					ForceEntityAlpha(data, 1f);
					data.fadeState = EMultiCityFadeState.Visible;
				}
			}
		}
		else if (data.entityId > 0)
		{
			if (data.fadeState == EMultiCityFadeState.Visible || data.fadeState == EMultiCityFadeState.FadingIn)
			{
				StartFadeOut(data, entity);
				data.fadeState = EMultiCityFadeState.FadingOut;
			}
			else if (data.fadeState == EMultiCityFadeState.FadingOut && TimeUtility.NowServer >= data.fadeEndTime)
			{
				if (!data.isDisappear)
				{
					DisposeUnit(data);
				}
				data.fadeState = EMultiCityFadeState.Hidden;
			}
		}
		else
		{
			if (data.fadeState == EMultiCityFadeState.Hidden && !data.isDisappear)
			{
				return;
			}
			if (!isEnumerator && data.isDisappear)
			{
				DisposeOtherPlayer(data);
				return;
			}
			if (!data.isDisappear)
			{
				DisposeUnit(data);
			}
			data.fadeState = EMultiCityFadeState.Hidden;
		}
	}

	private EntityHandle DoCreate(MultiCityOtherPlayerData data)
	{
		PlayerUnit playerUnit = m_PlayerMgr.GetPlayerUnit(data.playerId);
		if (playerUnit == null)
		{
			m_PlayerMgr.TryCreateOtherPlayerUnit(data.playerId);
		}
		return (m_PlayerMgr.GetPlayerData(data.playerId) as OtherPlayerData)?.mainControlFormationHero?.GetHeroEntity();
	}

	private void AddInteract(MultiCityOtherPlayerData data)
	{
		if (!data.isVisible)
		{
			return;
		}
		PlayerUnit playerUnit = m_PlayerMgr.GetPlayerUnit(data.playerId);
		if (playerUnit == null)
		{
			return;
		}
		OtherPlayerFormationHero otherPlayerFormationHero = (m_PlayerMgr.GetPlayerData(data.playerId) as OtherPlayerData)?.mainControlFormationHero;
		if (otherPlayerFormationHero == null || otherPlayerFormationHero.heroEntityCreateStatus != EntityCreateStatus.Completed)
		{
			return;
		}
		EntityHandle heroEntity = otherPlayerFormationHero.GetHeroEntity();
		if (heroEntity == null || !heroEntity.IsValid())
		{
			return;
		}
		GameObject gameObject = heroEntity.GetEntity<AliveEntity>()?.model?.gameObject;
		if (gameObject != null && !m_PlayerInteractSids.TryGetValue(data.playerId, out var _))
		{
			WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddMonoInteractByConfigId(gameObject, 6000, heroEntity, data.playerId.ToString(), checkConflict: false);
			if (worldInteractObject != null)
			{
				TDWorldInteract data2 = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(6000);
				string displayName = GetDisplayName(data, useRemarkRichColor: true);
				worldInteractObject.GetData().SetLangString(data2.desc, displayName);
				m_PlayerInteractSids.set_Item(data.playerId, worldInteractObject.GetSID());
				playerUnit.AttachEvent(EPlayerInternalEvent.OnOtherPlayerHeroRefresh, OnOtherPlayerHeroChange);
			}
		}
	}

	private string GetDisplayName(MultiCityOtherPlayerData data, bool useRemarkRichColor)
	{
		string text = data.playerData?.playerName;
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (!AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
		{
			return text;
		}
		FriendStore store = StoreManager.GetStore<FriendStore>();
		if (!store.GetIsFriend((int)data.playerId))
		{
			return text;
		}
		string friendMarkName = store.GetFriendMarkName((int)data.playerId);
		if (!string.IsNullOrEmpty(friendMarkName))
		{
			return friendMarkName;
		}
		return text;
	}

	private void DisposeUnit(MultiCityOtherPlayerData data)
	{
		playerOnceAppearSet.Remove(data.playerId);
		RemoveInteract(data);
		m_PlayerMgr.GetPlayerUnit(data.playerId)?.RemoveEvent(EPlayerInternalEvent.OnOtherPlayerHeroRefresh, OnOtherPlayerHeroChange);
		m_PlayerMgr.DisposeOtherPlayerUnit(data.playerId);
		data.entityHandle = null;
		data.entityId = 0;
	}

	private void DisposeOtherPlayer(MultiCityOtherPlayerData data)
	{
		m_PresentPlayerId2AOIIdDict.Remove(data.playerId);
		RemoveInteract(data);
		m_PlayerMgr.GetPlayerUnit(data.playerId)?.RemoveEvent(EPlayerInternalEvent.OnOtherPlayerHeroRefresh, OnOtherPlayerHeroChange);
		m_PlayerMgr.DisposeOtherPlayerUnit(data.playerId);
		AzurWorld.AOI.RemoveItem(data.aoiId);
		data.playerData.ResetUnitData();
		ClassManager.Free(data);
	}

	private void RemoveInteract(MultiCityOtherPlayerData data)
	{
		if (m_PlayerInteractSids.TryGetValue(data.playerId, out var value))
		{
			m_PlayerInteractSids.Remove(data.playerId);
			AzurWorld.InteractMgr.RemoveWorldInteract(value);
		}
	}

	private void StartFadeIn(MultiCityOtherPlayerData data, AliveEntity entity)
	{
		if (entity != null && entity.IsValid())
		{
			data.fadeEndTime = TimeUtility.NowServer + (double)m_FadeInDuration;
			entity.Transmit(ETransmitType.ForceGraduallyFadeEnd, null);
			GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
			graduallyFadeArgs.visible = true;
			graduallyFadeArgs.duration = m_FadeInDuration;
			graduallyFadeArgs.resetProgress = true;
			entity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
			ClassManager.Free(graduallyFadeArgs);
		}
	}

	private void StartFadeOut(MultiCityOtherPlayerData data, AliveEntity entity)
	{
		if (entity != null && entity.IsValid())
		{
			data.fadeEndTime = TimeUtility.NowServer + (double)m_FadeOutDuration;
			entity.Transmit(ETransmitType.ForceGraduallyFadeEnd, null);
			GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
			graduallyFadeArgs.visible = false;
			graduallyFadeArgs.duration = m_FadeOutDuration;
			entity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
			ClassManager.Free(graduallyFadeArgs);
		}
	}

	private void ForceEntityAlpha(MultiCityOtherPlayerData data, float alpha)
	{
		AliveEntity aliveEntity = data.playerData?.mainControlFormationHero?.GetHeroEntity()?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			aliveEntity.Transmit(ETransmitType.ForceGraduallyFadeEnd, null);
			ChangeEntityFadeArgs changeEntityFadeArgs = ClassManager.Get<ChangeEntityFadeArgs>();
			changeEntityFadeArgs.fadeValue = alpha;
			aliveEntity.Transmit(ETransmitType.ChangeEntityFade, changeEntityFadeArgs);
			ClassManager.Free(changeEntityFadeArgs);
		}
	}

	private int SortFunc(MultiCityOtherPlayerData data1, MultiCityOtherPlayerData data2)
	{
		Vector3 pos = data1.pos;
		Vector3 pos2 = data2.pos;
		float num = Vector3.SqrMagnitude(m_PlayerPos - pos);
		float num2 = Vector3.SqrMagnitude(m_PlayerPos - pos2);
		if (data1.IsInvisible() && data2.IsInvisible())
		{
			if (Mathf.Approximately(num, num2))
			{
				return 0;
			}
			if (!(num > num2))
			{
				return -1;
			}
			return 1;
		}
		if (data1.IsInvisible())
		{
			return 1;
		}
		if (data2.IsInvisible())
		{
			return -1;
		}
		if (Mathf.Approximately(num, num2))
		{
			return 0;
		}
		if (!(num > num2))
		{
			return -1;
		}
		return 1;
	}

	private bool IsInMultiPlayerCity()
	{
		if (AzurWorld.MultiPlayerCityMgr != null)
		{
			return AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity();
		}
		return false;
	}
}
