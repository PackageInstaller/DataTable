using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Flows;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Gameplay.Modules.Service.BigWorld.FsmService;

public class FsmService : BaseService
{
	private FsmInfosCache m_fsmInfosCache = new FsmInfosCache();

	private readonly Dictionary<ulong, FsmChange> m_fsmChangesCache = new Dictionary<ulong, FsmChange>();

	private readonly Dictionary<string, int> m_paramNameToIndex = new Dictionary<string, int>();

	private readonly List<string> m_pendingStringMaps = new List<string>();

	public override void InitService()
	{
		base.InitService();
		AddNetListener(CSProtoIDType.CSProtoFsmChangeBc, OnFsmChangeMessage);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		m_fsmInfosCache.ClearFsmInfosCache();
	}

	private void ClearPendingChanges()
	{
		foreach (KeyValuePair<ulong, FsmChange> item in m_fsmChangesCache)
		{
			if (item.Value != null)
			{
				ProtoFactory.Recycle(item.Value);
			}
		}
		m_fsmChangesCache.Clear();
		m_paramNameToIndex.Clear();
		m_pendingStringMaps.Clear();
	}

	public CSFsmInfo GetSyncData()
	{
		if (!AzurWorld.Instance.IsMulitPlayerOnlineMode || m_fsmChangesCache.Count == 0)
		{
			return null;
		}
		using (new ProfilerScopeName("FsmService.GetSyncData"))
		{
			CSFsmInfo cSFsmInfo = ProtoFactory.Get<CSFsmInfo>();
			foreach (KeyValuePair<ulong, FsmChange> item in m_fsmChangesCache)
			{
				cSFsmInfo.changes.Add(item.Value);
			}
			m_fsmChangesCache.Clear();
			m_paramNameToIndex.Clear();
			m_pendingStringMaps.Clear();
			return cSFsmInfo;
		}
	}

	private FsmChange GetOrCreateFsmChange(ulong targetId)
	{
		if (!m_fsmChangesCache.TryGetValue(targetId, out var value))
		{
			value = ProtoFactory.Get<FsmChange>();
			value.targetId = targetId;
			m_fsmChangesCache.Add(targetId, value);
		}
		return value;
	}

	public void AddStateChange(EntityHandle entityHandle, EFsmStateType sourceStateType, EFsmStateType targetStateType, IFsmArgs args = null)
	{
		if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			return;
		}
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (entity == null || entity.data.controlProperty.background || entity.data.playerNetworkState != EPlayerNetworkState.LocalControlled)
		{
			return;
		}
		if (entity.data.entityType == EEntityType.Hero)
		{
			HeroData heroData = entity.data as HeroData;
			if (heroData.isPhantomHero || heroData.isPhotoHero || heroData.isClientOnly)
			{
				return;
			}
		}
		FsmChange orCreateFsmChange = GetOrCreateFsmChange(entity.data.UUID);
		FsmStateChange fsmStateChange = orCreateFsmChange.stateChanges ?? (orCreateFsmChange.stateChanges = ProtoFactory.Get<FsmStateChange>());
		fsmStateChange.sourceStateType = (int)sourceStateType;
		fsmStateChange.targetStateType = (int)targetStateType;
		ulong num = 0uL;
		switch (targetStateType)
		{
		case EFsmStateType.Hit:
			num = entity.state.globalData.hitStateArgs.elementUniqueId;
			break;
		case EFsmStateType.KnockUp:
			num = entity.state.globalData.knockUpStateArgs.elementUniqueId;
			break;
		case EFsmStateType.KnockBack:
			num = entity.state.globalData.heavyHitStateArgs.elementUniqueId;
			break;
		case EFsmStateType.HeavyHit:
			num = entity.state.globalData.heavyHitStateArgs.elementUniqueId;
			break;
		}
		if (num != 0)
		{
			fsmStateChange.elementUniqueId = num;
		}
	}

	public void AddParamChange<T>(EntityHandle entityHandle, string paramName, T value, EAnimatorControllerParameterType paramType, bool checkRepeated = false)
	{
		if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			return;
		}
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (entity == null || entity.data.controlProperty.background || entity.data.playerNetworkState != EPlayerNetworkState.LocalControlled)
		{
			return;
		}
		if (entity.data.entityType == EEntityType.Hero)
		{
			HeroData heroData = entity.data as HeroData;
			if (heroData.isPhantomHero || heroData.isPhotoHero || heroData.isClientOnly)
			{
				return;
			}
		}
		List<FsmParamChange> paramChanges = GetOrCreateFsmChange(entity.data.UUID).paramChanges;
		int num = 0;
		switch (paramType)
		{
		case EAnimatorControllerParameterType.Int:
			num = Unsafe.As<T, int>(ref value);
			break;
		case EAnimatorControllerParameterType.Float:
			num = Converter.ToInt(Unsafe.As<T, float>(ref value));
			break;
		case EAnimatorControllerParameterType.Bool:
			num = (Unsafe.As<T, bool>(ref value) ? 1 : 0);
			break;
		}
		bool flag = m_paramNameToIndex.TryGetValue(paramName, out var value2);
		if ((checkRepeated & flag) && paramType != EAnimatorControllerParameterType.Trigger)
		{
			for (int num2 = paramChanges.Count - 1; num2 >= 0; num2--)
			{
				FsmParamChange fsmParamChange = paramChanges.get_Item(num2);
				if (fsmParamChange.paramType == (int)paramType && fsmParamChange.paramNameIndex == (uint)value2)
				{
					switch (paramType)
					{
					case EAnimatorControllerParameterType.Float:
					case EAnimatorControllerParameterType.Int:
						if (fsmParamChange.intValue == num)
						{
							return;
						}
						break;
					case EAnimatorControllerParameterType.Bool:
						if (fsmParamChange.boolValue == (num == 1))
						{
							return;
						}
						break;
					}
					break;
				}
			}
		}
		FsmParamChange fsmParamChange2 = ProtoFactory.Get<FsmParamChange>();
		fsmParamChange2.paramType = (int)paramType;
		if (!flag)
		{
			value2 = m_pendingStringMaps.Count;
			m_pendingStringMaps.Add(paramName);
			m_paramNameToIndex.Add(paramName, value2);
		}
		fsmParamChange2.paramNameIndex = (uint)value2;
		switch (paramType)
		{
		case EAnimatorControllerParameterType.Int:
			fsmParamChange2.SetIntValue(num);
			break;
		case EAnimatorControllerParameterType.Float:
			fsmParamChange2.SetIntValue(num);
			break;
		case EAnimatorControllerParameterType.Bool:
			fsmParamChange2.SetBoolValue(num == 1);
			break;
		case EAnimatorControllerParameterType.Trigger:
		{
			ulong num3 = 0uL;
			switch (paramName)
			{
			case "Hit":
				num3 = entity.state.globalData.hitStateArgs.elementUniqueId;
				break;
			case "HeavyHit":
				num3 = entity.state.globalData.heavyHitStateArgs.elementUniqueId;
				break;
			case "KnockUp":
				num3 = entity.state.globalData.knockUpStateArgs.elementUniqueId;
				break;
			}
			if (num3 != 0)
			{
				fsmParamChange2.elementUniqueId = num3;
			}
			break;
		}
		}
		paramChanges.Add(fsmParamChange2);
	}

	public void AddParamChange<T>(EntityHandle entityHandle, int paramNameIndex, T value, EAnimatorControllerParameterType paramType, bool checkRepeated = false)
	{
		if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			return;
		}
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (entity == null || entity.data.controlProperty.background || entity.data.playerNetworkState != EPlayerNetworkState.LocalControlled)
		{
			return;
		}
		if (entity.data.entityType == EEntityType.Hero)
		{
			HeroData heroData = entity.data as HeroData;
			if (heroData.isPhantomHero || heroData.isPhotoHero || heroData.isClientOnly)
			{
				return;
			}
		}
		List<FsmParamChange> paramChanges = GetOrCreateFsmChange(entity.data.UUID).paramChanges;
		int num = 0;
		switch (paramType)
		{
		case EAnimatorControllerParameterType.Int:
			num = Unsafe.As<T, int>(ref value);
			break;
		case EAnimatorControllerParameterType.Float:
			num = Converter.ToInt(Unsafe.As<T, float>(ref value));
			break;
		case EAnimatorControllerParameterType.Bool:
			num = (Unsafe.As<T, bool>(ref value) ? 1 : 0);
			break;
		}
		if (checkRepeated && paramType != EAnimatorControllerParameterType.Trigger)
		{
			for (int num2 = paramChanges.Count - 1; num2 >= 0; num2--)
			{
				FsmParamChange fsmParamChange = paramChanges.get_Item(num2);
				if (fsmParamChange.paramType == (int)paramType && fsmParamChange.paramNameIndex == (uint)paramNameIndex)
				{
					switch (paramType)
					{
					case EAnimatorControllerParameterType.Float:
					case EAnimatorControllerParameterType.Int:
						if (fsmParamChange.intValue == num)
						{
							return;
						}
						break;
					case EAnimatorControllerParameterType.Bool:
						if (fsmParamChange.boolValue == (num == 1))
						{
							return;
						}
						break;
					}
					break;
				}
			}
		}
		FsmParamChange fsmParamChange2 = ProtoFactory.Get<FsmParamChange>();
		fsmParamChange2.paramType = (int)paramType;
		fsmParamChange2.paramNameIndex = (uint)paramNameIndex;
		switch (paramType)
		{
		case EAnimatorControllerParameterType.Int:
			fsmParamChange2.SetIntValue(num);
			break;
		case EAnimatorControllerParameterType.Float:
			fsmParamChange2.SetIntValue(num);
			break;
		case EAnimatorControllerParameterType.Bool:
			fsmParamChange2.SetBoolValue(num == 1);
			break;
		case EAnimatorControllerParameterType.Trigger:
		{
			ulong num3 = 0uL;
			FsmGlobalData globalData = entity.state.globalData;
			if (paramNameIndex == globalData.Hit)
			{
				num3 = globalData.hitStateArgs.elementUniqueId;
			}
			else if (paramNameIndex == globalData.HeavyHit)
			{
				num3 = globalData.heavyHitStateArgs.elementUniqueId;
			}
			else if (paramNameIndex == globalData.KnockUp)
			{
				num3 = globalData.knockUpStateArgs.elementUniqueId;
			}
			if (num3 != 0)
			{
				fsmParamChange2.elementUniqueId = num3;
			}
			break;
		}
		}
		paramChanges.Add(fsmParamChange2);
	}

	public void OnFsmChangeMessage(int errorcode, object msgdata)
	{
		using (new ProfilerScopeName("FsmService.OnFsmChangeMessage"))
		{
			if (msgdata is CSFsmInfo info)
			{
				OnFsmChangeCache(info);
			}
		}
	}

	public void OnFsmChangeCache(CSFsmInfo info)
	{
		NetSyncDebugRecord.DebugNetSync("FsmService.OnFsmChangeCache", info);
		if (info != null && info.changes.Count > 0)
		{
			HandleFsmChanges(info);
		}
	}

	public void OnFsmChangeUpdate(EntityHandle targetEntityHandle)
	{
		AliveEntity entity = targetEntityHandle.GetEntity<AliveEntity>();
		if (entity.data.entityType == EEntityType.Hero)
		{
			HeroData heroData = entity.data as HeroData;
			if (heroData.isPhantomHero || heroData.isPhotoHero || heroData.isClientOnly)
			{
				return;
			}
		}
		FsmNetwork fsmNetwork = entity.fsmNetwork;
		List<FsmParamChangeData> paramChangesCache = m_fsmInfosCache.GetParamChangesCache(entity.data.UUID);
		if (paramChangesCache != null)
		{
			foreach (FsmParamChangeData item in paramChangesCache)
			{
				fsmNetwork?.OnFsmParamChangeMessage(item);
			}
		}
		if (m_fsmInfosCache.GetStateChangesCache(entity.data.UUID, out var fsmStateChangeData))
		{
			fsmNetwork?.OnStateChangeSync(fsmStateChangeData);
		}
		m_fsmInfosCache.ClearFsmInfosCache(entity.data.UUID);
	}

	private void HandleFsmChanges(CSFsmInfo info)
	{
		using (new ProfilerScopeName("FsmService.HandleFsmChanges"))
		{
			for (int i = 0; i < info.changes.Count; i++)
			{
				FsmChange fsmChange = info.changes.get_Item(i);
				ulong targetId = fsmChange.targetId;
				AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(targetId);
				if (aliveEntityByUUID?.fsmNetwork != null && !aliveEntityByUUID.fsmNetwork.IsValid())
				{
					aliveEntityByUUID.fsmNetwork.InitNetwork(EntityManager.GetAliveEntityByUUIDFast(targetId));
				}
				List<FsmParamChange> paramChanges = fsmChange.paramChanges;
				for (int j = 0; j < paramChanges.Count; j++)
				{
					FsmParamChange fsmParamChange = paramChanges.get_Item(j);
					fsmParamChange.targetId = targetId;
					if (aliveEntityByUUID == null)
					{
						m_fsmInfosCache.AddParamChange(fsmParamChange);
					}
					else if (aliveEntityByUUID.data.playerNetworkState == EPlayerNetworkState.RemoteControlled)
					{
						aliveEntityByUUID.fsmNetwork?.OnFsmParamChangeMessage(fsmParamChange);
					}
				}
				FsmStateChange stateChanges = fsmChange.stateChanges;
				if (stateChanges != null)
				{
					stateChanges.targetId = targetId;
					if (aliveEntityByUUID == null)
					{
						m_fsmInfosCache.AddStateChange(stateChanges);
					}
					else if (aliveEntityByUUID.data.playerNetworkState == EPlayerNetworkState.RemoteControlled)
					{
						aliveEntityByUUID.fsmNetwork?.OnStateChangeSync(stateChanges);
					}
				}
			}
		}
	}

	public override void Dispose()
	{
		m_fsmInfosCache.ClearFsmInfosCache();
		ClearPendingChanges();
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		base.Dispose();
	}
}
