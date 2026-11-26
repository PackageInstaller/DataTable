using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.PlayerModule;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Gameplay.Modules.Service.BigWorld.AttributeService;

public class AttributeService : BaseService, IServiceUpdate, IService
{
	private class AttributeWatcher
	{
		public EAttributeType attributeType;

		public Func<AliveEntity, bool> boolValueGetter;

		public Func<AliveEntity, int> intValueGetter;

		public Func<AliveEntity, float> floatValueGetter;

		public Func<AliveEntity, string> stringValueGetter;

		public Func<AliveEntity, long> longValueGetter;

		public Type valueType;

		public int lastIntValue;

		public float lastFloatValue;

		public string lastStringValue;

		public bool lastBoolValue;

		public long lastLongValue;

		public EAttributeValueType lastValueType;

		public EEntityTypeFilter entityType;

		public float checkInterval;

		public float lastCheckTime;

		public bool useRegistrationMode;

		public bool isDirty;
	}

	private Dictionary<ulong, List<AttributeEntry>> m_attributeChangesCache = new Dictionary<ulong, List<AttributeEntry>>();

	private EntryInfosCache m_entryInfosCache = new EntryInfosCache();

	private Dictionary<ulong, Dictionary<EAttributeType, AttributeWatcher>> m_entityWatchers = new Dictionary<ulong, Dictionary<EAttributeType, AttributeWatcher>>();

	private List<AttributeWatcher> m_globalWatcherTemplates = new List<AttributeWatcher>();

	private Dictionary<EAttributeType, EAttributeValueType> m_attributeValueTypes = new Dictionary<EAttributeType, EAttributeValueType>();

	public float updateFrequency => -1f;

	public override void InitService()
	{
		base.InitService();
		AddNetListener(CSProtoIDType.CSProtoAttributeUpdateBC, OnAttributeUpdateBroadcast);
		InitializeAttributeWatchers();
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		GameFlow.flowEvent.Listen(EGameFlowEvent.MultiPlayerCityChangeFlowEnd, OnMultiPlayerCityChangeFlowEnd);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
		m_entryInfosCache.ClearEntryInfosCache();
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
		{
			ForceSyncAllPlayerData();
		}
	}

	private void InitializeAttributeWatchers()
	{
		AddAttributeWatcher(EAttributeType.IsGrounded, (AliveEntity entity) => entity.characterMovement.isGrounded, typeof(bool), 0f, EEntityTypeFilter.SyncEntity | EEntityTypeFilter.KiBoBoss | EEntityTypeFilter.Pet | EEntityTypeFilter.Mount);
		AddAttributeWatcher(EAttributeType.ForbiddenGroupMask, (AliveEntity entity) => entity.data.skillSyncInfo.forbiddenGroupMask, typeof(int), 0f, EEntityTypeFilter.Hero);
		AddAttributeWatcher(EAttributeType.IsEvadeBack, (AliveEntity entity) => entity.data.skillSyncInfo.evadeType == EEvadeDirectionType.Back, typeof(bool), 0f, EEntityTypeFilter.Hero);
		AddAttributeWatcher(EAttributeType.SpeedRate, (AliveEntity entity) => Converter.ToInt(entity.data.doMoveProperty.speedRate), typeof(int), 0.1f, EEntityTypeFilter.KiBoBoss | EEntityTypeFilter.KiBoMonster | EEntityTypeFilter.Pet | EEntityTypeFilter.Monster | EEntityTypeFilter.KiBo);
		AddAttributeWatcher(EAttributeType.MoveDirX, (AliveEntity entity) => Converter.ToInt(entity.data.doMoveProperty.moveDirX), typeof(int), 0.1f, EEntityTypeFilter.KiBoBoss | EEntityTypeFilter.KiBoMonster | EEntityTypeFilter.Pet | EEntityTypeFilter.Monster | EEntityTypeFilter.KiBo);
		AddAttributeWatcher(EAttributeType.MoveDirZ, (AliveEntity entity) => Converter.ToInt(entity.data.doMoveProperty.moveDirZ), typeof(int), 0.1f, EEntityTypeFilter.KiBoBoss | EEntityTypeFilter.KiBoMonster | EEntityTypeFilter.Pet | EEntityTypeFilter.Monster | EEntityTypeFilter.KiBo);
		AddAttributeWatcher(EAttributeType.FlyVerticalDir, (AliveEntity entity) => entity.state.globalData.flyVerticalDir, typeof(int), 0.1f, EEntityTypeFilter.Mount);
		AddAttributeWatcher(EAttributeType.Swim, (AliveEntity entity) => entity.data.characterControlProperty.swim, typeof(bool), 0f, EEntityTypeFilter.Hero | EEntityTypeFilter.Mount);
		AddAttributeWatcher(EAttributeType.WaterDepth, (AliveEntity entity) => Converter.ToInt(entity.data.characterControlProperty.waterDepth), typeof(int), 0f, EEntityTypeFilter.Hero | EEntityTypeFilter.Mount);
		AddAttributeWatcher(EAttributeType.WaterLevel, (AliveEntity entity) => Converter.ToInt(entity.data.characterControlProperty.waterLevel), typeof(int), 0f, EEntityTypeFilter.Hero | EEntityTypeFilter.Mount);
		AddAttributeWatcher(EAttributeType.FlyWaterCheck, (AliveEntity entity) => entity.data.characterControlProperty.flyWaterCheck, typeof(bool), 0f, EEntityTypeFilter.Mount);
		AddAttributeWatcher(EAttributeType.CurrentMoveType, (AliveEntity entity) => (int)entity.data.controlProperty.currentMoveType, typeof(int), 0f, EEntityTypeFilter.SyncEntity | EEntityTypeFilter.KiBoBoss | EEntityTypeFilter.Pet);
		AddAttributeWatcher(EAttributeType.WeakState, (AliveEntity entity) => (int)entity.data.controlProperty.GetWeakState(), typeof(int), 0f, EEntityTypeFilter.KiBoBoss | EEntityTypeFilter.KiBoMonster | EEntityTypeFilter.Monster);
		AddAttributeWatcher(EAttributeType.LastVelocitySpeed, (AliveEntity entity) => Converter.ToInt(entity.state.globalData.lastVelocitySpeed), typeof(int), 0f, EEntityTypeFilter.Hero | EEntityTypeFilter.Pet | EEntityTypeFilter.Mount);
		AddAttributeWatcher(EAttributeType.LocomotionX, (AliveEntity entity) => Converter.ToInt(entity.data.doMoveProperty.LocomotionX), typeof(int), 0f, EEntityTypeFilter.KiBoBoss | EEntityTypeFilter.KiBoMonster | EEntityTypeFilter.Monster | EEntityTypeFilter.KiBo);
		AddAttributeWatcher(EAttributeType.LocomotionZ, (AliveEntity entity) => Converter.ToInt(entity.data.doMoveProperty.LocomotionZ), typeof(int), 0f, EEntityTypeFilter.KiBoBoss | EEntityTypeFilter.KiBoMonster | EEntityTypeFilter.Monster | EEntityTypeFilter.KiBo);
		AddAttributeWatcher(EAttributeType.IsEvadeKeyPressOverTime, (AliveEntity entity) => entity.data.controlProperty.isEvadeKeyPressOverTime, typeof(bool), 0f, EEntityTypeFilter.Hero);
		AddAttributeWatcher(EAttributeType.MonsterIKTarget, (AliveEntity entity) => (long)entity.data.characterControlProperty.lookAtEntityUUID, typeof(long), 0.1f, EEntityTypeFilter.KiBoBoss | EEntityTypeFilter.KiBoMonster | EEntityTypeFilter.Pet | EEntityTypeFilter.Monster | EEntityTypeFilter.KiBo);
		AddAttributeWatcher(EAttributeType.MonsterIKPoint, (AliveEntity entity) => entity.data.characterControlProperty.lookAtPoint, typeof(string), 0.1f, EEntityTypeFilter.KiBoBoss | EEntityTypeFilter.KiBoMonster | EEntityTypeFilter.Pet | EEntityTypeFilter.Monster | EEntityTypeFilter.KiBo);
		AddAttributeWatcher(EAttributeType.StealthCounter, (AliveEntity entity) => entity.data.controlProperty.stealthCounter, typeof(int), 0f, EEntityTypeFilter.Hero);
		AddAttributeWatcher(EAttributeType.PetBackgroundState, (AliveEntity entity) => entity.data.controlProperty.background, typeof(bool), 0f, EEntityTypeFilter.Pet);
		AddAttributeWatcher(EAttributeType.OnWalk, (AliveEntity entity) => entity.data.onWalk, typeof(bool), 0f, EEntityTypeFilter.Hero);
		AddAttributeWatcher(EAttributeType.RemoteEvadeFastRun, (AliveEntity entity) => entity.data.characterControlProperty.remoteEvadeFastRun, typeof(bool), 0f, EEntityTypeFilter.Hero);
		AddAttributeWatcher(EAttributeType.SlopAngle, (AliveEntity entity) => (int)entity.state.globalData.slopAngle, typeof(int), 0f, EEntityTypeFilter.Hero);
		AddAttributeWatcher(EAttributeType.PopperParty, (AliveEntity entity) => entity.data.IsInPopperPartyObserveState, typeof(bool), 0f, EEntityTypeFilter.Hero);
		AddAttributeWatcher(EAttributeType.AnimStateName, (AliveEntity entity) => (!AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity()) ? string.Empty : entity.state.globalData.currAnimStateName, typeof(string), 0.1f, EEntityTypeFilter.Hero | EEntityTypeFilter.Pet);
		AddAttributeWatcher(EAttributeType.CollectWeaponId, (AliveEntity entity) => entity.data.collectProperty?.weaponId ?? 0, typeof(int), 0f, EEntityTypeFilter.Hero);
		AddAttributeWatcher(EAttributeType.CollectTargetId, (AliveEntity entity) => entity.data.collectProperty?.collectEntityId ?? 0, typeof(int), 0f, EEntityTypeFilter.Hero);
		AddAttributeWatcher(EAttributeType.CollectTargetGuid, (AliveEntity entity) => entity.data.collectProperty?.targetGuid ?? 0, typeof(int), 0f, EEntityTypeFilter.Hero);
		AddAttributeWatcher(EAttributeType.CollectType, (AliveEntity entity) => (int)(entity.data.collectProperty?.collectType ?? ECollectType.None), typeof(int), 0f, EEntityTypeFilter.Hero);
		AddAttributeWatcher(EAttributeType.CollectComplete, (AliveEntity entity) => entity.data.collectProperty?.collectComplete ?? false, typeof(bool), 0f, EEntityTypeFilter.Hero);
	}

	public void AddAttributeWatcher(EAttributeType attributeType, Func<AliveEntity, bool> valueGetter, Type valueType, float checkInterval = 0.1f, EEntityTypeFilter entityType = EEntityTypeFilter.NONE, bool useRegistrationMode = false)
	{
		AttributeWatcher item = new AttributeWatcher
		{
			attributeType = attributeType,
			boolValueGetter = valueGetter,
			valueType = valueType,
			lastValueType = EAttributeValueType.Bool,
			entityType = entityType,
			checkInterval = checkInterval,
			lastCheckTime = 0f,
			useRegistrationMode = useRegistrationMode,
			isDirty = false
		};
		m_globalWatcherTemplates.Add(item);
		m_attributeValueTypes.set_Item(attributeType, EAttributeValueType.Bool);
	}

	public void AddAttributeWatcher(EAttributeType attributeType, Func<AliveEntity, int> valueGetter, Type valueType, float checkInterval = 0.1f, EEntityTypeFilter entityType = EEntityTypeFilter.NONE, bool useRegistrationMode = false)
	{
		AttributeWatcher item = new AttributeWatcher
		{
			attributeType = attributeType,
			intValueGetter = valueGetter,
			valueType = valueType,
			lastValueType = EAttributeValueType.Int,
			entityType = entityType,
			checkInterval = checkInterval,
			lastCheckTime = 0f,
			useRegistrationMode = useRegistrationMode,
			isDirty = false
		};
		m_globalWatcherTemplates.Add(item);
		m_attributeValueTypes.set_Item(attributeType, EAttributeValueType.Int);
	}

	public void AddAttributeWatcher(EAttributeType attributeType, Func<AliveEntity, long> valueGetter, Type valueType, float checkInterval = 0.1f, EEntityTypeFilter entityType = EEntityTypeFilter.NONE, bool useRegistrationMode = false)
	{
		AttributeWatcher item = new AttributeWatcher
		{
			attributeType = attributeType,
			longValueGetter = valueGetter,
			valueType = valueType,
			lastValueType = EAttributeValueType.Long,
			entityType = entityType,
			checkInterval = checkInterval,
			lastCheckTime = 0f,
			useRegistrationMode = useRegistrationMode,
			isDirty = false
		};
		m_globalWatcherTemplates.Add(item);
		m_attributeValueTypes.set_Item(attributeType, EAttributeValueType.Long);
	}

	public void AddAttributeWatcher(EAttributeType attributeType, Func<AliveEntity, float> valueGetter, Type valueType, float checkInterval = 0.1f, EEntityTypeFilter entityType = EEntityTypeFilter.NONE, bool useRegistrationMode = false)
	{
		AttributeWatcher item = new AttributeWatcher
		{
			attributeType = attributeType,
			floatValueGetter = valueGetter,
			valueType = valueType,
			lastValueType = EAttributeValueType.Float,
			entityType = entityType,
			checkInterval = checkInterval,
			lastCheckTime = 0f,
			useRegistrationMode = useRegistrationMode,
			isDirty = false
		};
		m_globalWatcherTemplates.Add(item);
		m_attributeValueTypes.set_Item(attributeType, EAttributeValueType.Float);
	}

	public void AddAttributeWatcher(EAttributeType attributeType, Func<AliveEntity, string> valueGetter, Type valueType, float checkInterval = 0.1f, EEntityTypeFilter entityType = EEntityTypeFilter.NONE, bool useRegistrationMode = false)
	{
		AttributeWatcher item = new AttributeWatcher
		{
			attributeType = attributeType,
			stringValueGetter = valueGetter,
			valueType = valueType,
			lastValueType = EAttributeValueType.String,
			entityType = entityType,
			checkInterval = checkInterval,
			lastCheckTime = 0f,
			useRegistrationMode = useRegistrationMode,
			isDirty = false
		};
		m_globalWatcherTemplates.Add(item);
		m_attributeValueTypes.set_Item(attributeType, EAttributeValueType.String);
	}

	private void CheckAttributeChanges()
	{
		if (m_entityWatchers.Count == 0)
		{
			return;
		}
		using (new ProfilerScopeName("AttributeService.CheckAttributeChanges"))
		{
			float time = Time.time;
			foreach (KeyValuePair<ulong, Dictionary<EAttributeType, AttributeWatcher>> entityWatcher in m_entityWatchers)
			{
				AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(entityWatcher.Key);
				if (!CanAttributeChange(aliveEntityByUUID))
				{
					continue;
				}
				foreach (KeyValuePair<EAttributeType, AttributeWatcher> item in entityWatcher.Value)
				{
					if (item.Value.useRegistrationMode)
					{
						switch (item.Value.lastValueType)
						{
						case EAttributeValueType.Bool:
							AddAttributeChange_Bool(aliveEntityByUUID, item.Value.attributeType, item.Value.lastBoolValue);
							break;
						case EAttributeValueType.Int:
							AddAttributeChange_Int(aliveEntityByUUID, item.Value.attributeType, item.Value.lastIntValue);
							break;
						case EAttributeValueType.Float:
							AddAttributeChange_Float(aliveEntityByUUID, item.Value.attributeType, item.Value.lastFloatValue);
							break;
						case EAttributeValueType.String:
							AddAttributeChange_String(aliveEntityByUUID, item.Value.attributeType, item.Value.lastStringValue);
							break;
						case EAttributeValueType.Long:
							AddAttributeChange_Long(aliveEntityByUUID, item.Value.attributeType, item.Value.lastLongValue);
							break;
						}
						item.Value.isDirty = false;
						item.Value.lastCheckTime = time;
						continue;
					}
					item.Value.lastCheckTime = time;
					try
					{
						switch (item.Value.lastValueType)
						{
						case EAttributeValueType.Bool:
						{
							bool flag = item.Value.boolValueGetter(aliveEntityByUUID);
							if (flag != item.Value.lastBoolValue)
							{
								AddAttributeChange_Bool(aliveEntityByUUID, item.Value.attributeType, flag);
								item.Value.lastBoolValue = flag;
							}
							break;
						}
						case EAttributeValueType.Int:
						{
							int num2 = item.Value.intValueGetter(aliveEntityByUUID);
							if (num2 != item.Value.lastIntValue)
							{
								AddAttributeChange_Int(aliveEntityByUUID, item.Value.attributeType, num2);
								item.Value.lastIntValue = num2;
							}
							break;
						}
						case EAttributeValueType.Float:
						{
							float num3 = item.Value.floatValueGetter(aliveEntityByUUID);
							if (!Mathf.Approximately(num3, item.Value.lastFloatValue))
							{
								AddAttributeChange_Float(aliveEntityByUUID, item.Value.attributeType, num3);
								item.Value.lastFloatValue = num3;
							}
							break;
						}
						case EAttributeValueType.String:
						{
							string text = item.Value.stringValueGetter(aliveEntityByUUID);
							if (text != item.Value.lastStringValue)
							{
								AddAttributeChange_String(aliveEntityByUUID, item.Value.attributeType, text);
								item.Value.lastStringValue = text;
							}
							break;
						}
						case EAttributeValueType.Long:
						{
							long num = item.Value.longValueGetter(aliveEntityByUUID);
							if (num != item.Value.lastLongValue)
							{
								AddAttributeChange_Long(aliveEntityByUUID, item.Value.attributeType, num);
								item.Value.lastLongValue = num;
							}
							break;
						}
						}
					}
					catch (Exception)
					{
					}
				}
			}
		}
	}

	public void RegisterEntityWatchers(EntityHandle entityHandle)
	{
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (entity == null || !CanAttributeChange(entity))
		{
			return;
		}
		using (new ProfilerScopeName("AttributeService.RegisterEntityWatchers"))
		{
			Dictionary<EAttributeType, AttributeWatcher> dictionary = new Dictionary<EAttributeType, AttributeWatcher>();
			foreach (AttributeWatcher globalWatcherTemplate in m_globalWatcherTemplates)
			{
				if (globalWatcherTemplate.entityType == EEntityTypeFilter.NONE || ((ulong)globalWatcherTemplate.entityType & (ulong)(1L << (int)entity.data.entityType)) != 0L)
				{
					AttributeWatcher attributeWatcher = new AttributeWatcher
					{
						attributeType = globalWatcherTemplate.attributeType,
						boolValueGetter = globalWatcherTemplate.boolValueGetter,
						valueType = globalWatcherTemplate.valueType,
						lastValueType = globalWatcherTemplate.lastValueType,
						intValueGetter = globalWatcherTemplate.intValueGetter,
						longValueGetter = globalWatcherTemplate.longValueGetter,
						floatValueGetter = globalWatcherTemplate.floatValueGetter,
						stringValueGetter = globalWatcherTemplate.stringValueGetter,
						entityType = globalWatcherTemplate.entityType,
						checkInterval = globalWatcherTemplate.checkInterval,
						lastCheckTime = Time.time,
						useRegistrationMode = globalWatcherTemplate.useRegistrationMode,
						isDirty = false
					};
					switch (globalWatcherTemplate.lastValueType)
					{
					case EAttributeValueType.Bool:
						attributeWatcher.lastBoolValue = attributeWatcher.boolValueGetter(entity);
						break;
					case EAttributeValueType.Int:
						attributeWatcher.lastIntValue = attributeWatcher.intValueGetter(entity);
						break;
					case EAttributeValueType.Float:
						attributeWatcher.lastFloatValue = attributeWatcher.floatValueGetter(entity);
						break;
					case EAttributeValueType.String:
						attributeWatcher.lastStringValue = attributeWatcher.stringValueGetter(entity);
						break;
					case EAttributeValueType.Long:
						attributeWatcher.lastLongValue = attributeWatcher.longValueGetter(entity);
						break;
					}
					dictionary.Add(attributeWatcher.attributeType, attributeWatcher);
				}
			}
			m_entityWatchers.set_Item(entity.data.UUID, dictionary);
		}
	}

	public void UnregisterEntityWatchers(EntityHandle entityHandle)
	{
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (entity != null && m_entityWatchers.ContainsKey(entity.data.UUID))
		{
			m_entityWatchers.Remove(entity.data.UUID);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		CheckAttributeChanges();
	}

	public void ClearPauseData()
	{
		m_attributeChangesCache.Clear();
	}

	public AttributeUpdateList GetSyncData()
	{
		if (m_attributeChangesCache.Count == 0)
		{
			return null;
		}
		using (new ProfilerScopeName("AttributeService.GetSyncData"))
		{
			AttributeUpdateList attributeUpdateList = null;
			foreach (KeyValuePair<ulong, List<AttributeEntry>> item in m_attributeChangesCache)
			{
				List<AttributeEntry> value = item.Value;
				if (value.Count > 0)
				{
					if (attributeUpdateList == null)
					{
						attributeUpdateList = ProtoFactory.Get<AttributeUpdateList>();
					}
					AttributeUpdate attributeUpdate = ProtoFactory.Get<AttributeUpdate>();
					attributeUpdate.uuid = item.Key;
					attributeUpdate.attributes.AddRange(value);
					attributeUpdateList.infos.Add(attributeUpdate);
					value.Clear();
				}
				AzurCollectionPool<List<AttributeEntry>, AttributeEntry>.Release(value);
			}
			m_attributeChangesCache.Clear();
			return attributeUpdateList;
		}
	}

	public void AddAttributeChange_Int(AliveEntity entity, EAttributeType key, int value)
	{
		List<AttributeEntry> attributeChanges = GetAttributeChanges(entity);
		NetSyncDebugRecord.DebugNetSync("AttributeService.AddAttributeChange_Int", entity.data.UUID, (int)key, value);
		AttributeEntry attributeEntry = ProtoFactory.Get<AttributeEntry>();
		attributeEntry.key = (int)key;
		attributeEntry.SetI32Value(value);
		attributeChanges.Add(attributeEntry);
	}

	public void AddAttributeChange_Long(AliveEntity entity, EAttributeType key, long value)
	{
		List<AttributeEntry> attributeChanges = GetAttributeChanges(entity);
		NetSyncDebugRecord.DebugNetSync("AttributeService.AddAttributeChange_Long", entity.data.UUID, (int)key, value);
		AttributeEntry attributeEntry = ProtoFactory.Get<AttributeEntry>();
		attributeEntry.key = (int)key;
		attributeEntry.SetI64Value(value);
		attributeChanges.Add(attributeEntry);
	}

	public void AddAttributeChange_Float(AliveEntity entity, EAttributeType key, float value)
	{
		List<AttributeEntry> attributeChanges = GetAttributeChanges(entity);
		NetSyncDebugRecord.DebugNetSync("AttributeService.AddAttributeChange_Float", entity.data.UUID, (int)key, value);
		AttributeEntry attributeEntry = ProtoFactory.Get<AttributeEntry>();
		attributeEntry.key = (int)key;
		attributeEntry.SetF32Value(value);
		attributeChanges.Add(attributeEntry);
	}

	public void AddAttributeChange_String(AliveEntity entity, EAttributeType key, string value)
	{
		List<AttributeEntry> attributeChanges = GetAttributeChanges(entity);
		NetSyncDebugRecord.DebugNetSync("AttributeService.AddAttributeChange_String", entity.data.UUID, (int)key, value);
		AttributeEntry attributeEntry = ProtoFactory.Get<AttributeEntry>();
		attributeEntry.key = (int)key;
		attributeEntry.SetStrValue(value);
		attributeChanges.Add(attributeEntry);
	}

	public void AddAttributeChange_Bool(AliveEntity entity, EAttributeType key, bool value)
	{
		List<AttributeEntry> attributeChanges = GetAttributeChanges(entity);
		NetSyncDebugRecord.DebugNetSync("AttributeService.AddAttributeChange_Bool", entity.data.UUID, (int)key, value);
		AttributeEntry attributeEntry = ProtoFactory.Get<AttributeEntry>();
		attributeEntry.key = (int)key;
		attributeEntry.SetBoolValue(value);
		attributeChanges.Add(attributeEntry);
	}

	public void AttributeChangeNotifier(AliveEntity entity, EAttributeType key, int value)
	{
		m_entityWatchers.TryGetValue(entity.data.UUID, out var value2);
		if (value2 != null && value2.TryGetValue(key, out var value3) && value3.lastIntValue != value)
		{
			value3.lastIntValue = value;
			value3.isDirty = true;
		}
	}

	public void AttributeChangeNotifier(AliveEntity entity, EAttributeType key, float value)
	{
		m_entityWatchers.TryGetValue(entity.data.UUID, out var value2);
		if (value2 != null && value2.TryGetValue(key, out var value3) && !Mathf.Approximately(value3.lastFloatValue, value))
		{
			value3.lastFloatValue = value;
			value3.isDirty = true;
		}
	}

	public void AttributeChangeNotifier(AliveEntity entity, EAttributeType key, string value)
	{
		m_entityWatchers.TryGetValue(entity.data.UUID, out var value2);
		if (value2 != null && value2.TryGetValue(key, out var value3) && value3.lastStringValue != value)
		{
			value3.lastStringValue = value;
			value3.isDirty = true;
		}
	}

	public void AttributeChangeNotifier(AliveEntity entity, EAttributeType key, bool value)
	{
		m_entityWatchers.TryGetValue(entity.data.UUID, out var value2);
		if (value2 != null && value2.TryGetValue(key, out var value3) && value3.lastBoolValue != value)
		{
			value3.lastBoolValue = value;
			value3.isDirty = true;
		}
	}

	private bool CanAttributeChange(AliveEntity entity)
	{
		if (entity == null)
		{
			return false;
		}
		if (entity.data.onlineMode == SceneMode.SceneModeSingleWorld || entity.data.playerNetworkState != EPlayerNetworkState.LocalControlled)
		{
			return false;
		}
		if (entity.data.entityType != EEntityType.Pet && entity.data.entityType != EEntityType.Hero && entity.data.entityType != EEntityType.KiBo && entity.data.controlProperty.background)
		{
			return false;
		}
		return true;
	}

	private List<AttributeEntry> GetAttributeChanges(AliveEntity entity)
	{
		if (!m_attributeChangesCache.TryGetValue(entity.data.UUID, out var value))
		{
			value = AzurCollectionPool<List<AttributeEntry>, AttributeEntry>.Get();
			m_attributeChangesCache.set_Item(entity.data.UUID, value);
		}
		return value;
	}

	public void OnAttributeUpdateBroadcast(int errorCode, object msgData)
	{
		if (msgData is AttributeUpdateList attributeUpdateList)
		{
			for (int i = 0; i < attributeUpdateList.infos.Count; i++)
			{
				AttributeUpdate attributeUpdate = attributeUpdateList.infos.get_Item(i);
				OnAttributeCache(attributeUpdate.uuid, attributeUpdate.attributes);
			}
		}
	}

	public void OnAttributeCache(ulong uuid, List<AttributeEntry> entryInfos)
	{
		using (new ProfilerScopeName("AttributeService.OnAttributeCache"))
		{
			NetSyncDebugRecord.DebugNetSync("AttributeService.OnAttributeCache", uuid, entryInfos);
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(uuid);
			if (aliveEntityByUUID != null)
			{
				if (aliveEntityByUUID.data.playerNetworkState != EPlayerNetworkState.RemoteControlled)
				{
					return;
				}
				AttributeNetwork attributeNetwork = aliveEntityByUUID.attributeNetwork;
				if (attributeNetwork == null)
				{
					return;
				}
				{
					foreach (AttributeEntry entryInfo in entryInfos)
					{
						if (entryInfo.key == 25)
						{
							List<AttributeEntry> list = AzurCollectionPool<List<AttributeEntry>, AttributeEntry>.Get();
							list.Add(entryInfo);
							m_entryInfosCache.AddEntryInfos(uuid, list);
							AzurCollectionPool<List<AttributeEntry>, AttributeEntry>.Release(list);
						}
						else
						{
							EAttributeValueType attributeValueType = GetAttributeValueType((EAttributeType)entryInfo.key);
							attributeNetwork.OnAttributeSync(entryInfo, attributeValueType);
						}
					}
					return;
				}
			}
			m_entryInfosCache.AddEntryInfos(uuid, entryInfos);
		}
	}

	public void OnAttributeCache(ulong uuid, EntryInfo entryInfo)
	{
		m_entryInfosCache.AddEntryInfo(uuid, entryInfo);
	}

	public void OnAttributeUpdate(EntityHandle targetEntityHandle)
	{
		AliveEntity entity = targetEntityHandle.GetEntity<AliveEntity>();
		Dictionary<int, EntryInfo> dictionary = m_entryInfosCache.RetrieveEntryInfos(entity.data.UUID);
		AttributeNetwork attributeNetwork = entity.attributeNetwork;
		if (attributeNetwork != null && dictionary != null)
		{
			foreach (KeyValuePair<int, EntryInfo> item in dictionary)
			{
				entity.handler.InvokeAttributeCacheUpdateHandler(item.Key, item.Value);
				attributeNetwork.OnAttributeSync(item.Value, GetAttributeValueType((EAttributeType)item.Value.key));
			}
		}
		m_entryInfosCache.ClearEntryInfosCache(entity.data.UUID);
	}

	private EAttributeValueType GetAttributeValueType(EAttributeType attributeType)
	{
		EAttributeValueType value = EAttributeValueType.None;
		m_attributeValueTypes.TryGetValue(attributeType, out value);
		return value;
	}

	private void OnMultiPlayerCityChangeFlowEnd(EGameFlowEvent id, VarList args)
	{
		ForceSyncAllPlayerData();
	}

	private void ForceSyncAllPlayerData()
	{
		foreach (KeyValuePair<ulong, Dictionary<EAttributeType, AttributeWatcher>> entityWatcher in m_entityWatchers)
		{
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(entityWatcher.Key);
			ForceSyncPlayerData(aliveEntityByUUID);
		}
		ServiceProxy.Instance.Get<StateUpdateService>().OnUpdate(0f);
	}

	private void ForceSyncPlayerData(AliveEntity entity, bool forceUpdate = false)
	{
		if (!CanAttributeChange(entity))
		{
			return;
		}
		ulong uUID = entity.data.UUID;
		if (!m_entityWatchers.TryGetValue(uUID, out var value))
		{
			return;
		}
		foreach (KeyValuePair<EAttributeType, AttributeWatcher> item in value)
		{
			item.Value.lastCheckTime = Time.time;
			try
			{
				switch (item.Value.lastValueType)
				{
				case EAttributeValueType.Bool:
				{
					bool flag = item.Value.boolValueGetter(entity);
					AddAttributeChange_Bool(entity, item.Value.attributeType, flag);
					item.Value.lastBoolValue = flag;
					break;
				}
				case EAttributeValueType.Int:
				{
					int num3 = item.Value.intValueGetter(entity);
					AddAttributeChange_Int(entity, item.Value.attributeType, num3);
					item.Value.lastIntValue = num3;
					break;
				}
				case EAttributeValueType.Float:
				{
					float num2 = item.Value.floatValueGetter(entity);
					AddAttributeChange_Float(entity, item.Value.attributeType, num2);
					item.Value.lastFloatValue = num2;
					break;
				}
				case EAttributeValueType.String:
				{
					string text = item.Value.stringValueGetter(entity);
					AddAttributeChange_String(entity, item.Value.attributeType, text);
					item.Value.lastStringValue = text;
					break;
				}
				case EAttributeValueType.Long:
				{
					long num = item.Value.longValueGetter(entity);
					AddAttributeChange_Long(entity, item.Value.attributeType, num);
					item.Value.lastLongValue = num;
					break;
				}
				}
			}
			catch (Exception)
			{
			}
		}
		entity.state.ForceSendStateToService();
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		ForceSyncPlayerData(controllingEntity.GetEntity<AliveEntity>(), forceUpdate: true);
	}

	public override void Dispose()
	{
		base.Dispose();
		m_attributeChangesCache.Clear();
		m_entityWatchers.Clear();
		m_globalWatcherTemplates.Clear();
		m_entryInfosCache.ClearEntryInfosCache();
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.MultiPlayerCityChangeFlowEnd, OnMultiPlayerCityChangeFlowEnd);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
	}
}
