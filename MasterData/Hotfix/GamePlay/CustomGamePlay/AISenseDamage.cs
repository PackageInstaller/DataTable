using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public sealed class AISenseDamage : AISense
{
	public struct AIDamageEvent
	{
		public float Age;

		public uint DamageInstigatorEntityId;

		public uint DamageCauserEntityId;

		public uint DamagedEntityId;

		public string OptionalTag;

		public ApplyDamageInfo DamageInfo;

		public float ThreatValue;

		public bool InCrosshair;

		public float3 CacheInstigatorPosition;

		public float3 CacheCauserPosition;

		public float3 CacheDamagedPosition;

		public GenericTeamId TeamId;

		public AIDamageEvent(World world, ApplyDamageInfo damageInfo, bool inInCrosshair = false, float threatValue = 0f, string inOptionalTag = "")
		{
			CacheInstigatorPosition = default;
			CacheCauserPosition = default;
			CacheDamagedPosition = default;
			DamageInfo = damageInfo;
			DamageInstigatorEntityId = DamageInfo.HatredEntityID;
			DamagedEntityId = DamageInfo.TargetEntityID;
			TeamId = TeamUtils.GetGenericTeamId(world, damageInfo.HatredEntityID);
			ThreatValue = threatValue;
			DamageCauserEntityId = damageInfo.HatredEntityID;
			OptionalTag = inOptionalTag;
			Age = 0f;
			InCrosshair = inInCrosshair;
			Entity entity = world.GetEntity(DamageInstigatorEntityId);
			Entity entity2 = world.GetEntity(DamageCauserEntityId);
			Entity entity3 = world.GetEntity(DamagedEntityId);
			if (entity != null)
			{
				IEntityActor entityActor = entity.GetEntityActor<IEntityActor>();
				if (entityActor != null)
				{
					CacheInstigatorPosition = ((entityActor is ITransformView transformView) ? transformView.GetPosition() : float3.zero);
				}
			}
			if (entity2 != null)
			{
				IEntityActor entityActor2 = entity2.GetEntityActor<IEntityActor>();
				if (entityActor2 != null)
				{
					CacheCauserPosition = ((entityActor2 is ITransformView transformView2) ? transformView2.GetPosition() : float3.zero);
				}
			}
			if (entity3 != null)
			{
				IEntityActor entityActor3 = entity2.GetEntityActor<IEntityActor>();
				if (entityActor3 != null)
				{
					CacheDamagedPosition = ((entityActor3 is ITransformView transformView3) ? transformView3.GetPosition() : float3.zero);
				}
			}
		}
	}

	public struct AISenseDamageSourceInfo : IComparable<AISenseDamageSourceInfo>
	{
		public ApplyDamageInfo LastDamageInfo;

		public uint DamageInstigatorEntityId;

		public uint DamageCauserEntityId;

		public float ThreatValue;

		public float UnDamagedTime;

		public AIStimulus LastSenseDamageStimulus;

		private float m_DecreaseInterval;

		private AISenseDamageConfig m_Config;

		public float UnDamagedTimeLimit => m_Config.UnDamagedTimeLimit;

		public float ThreatDecreaseRate => m_Config.ThreatDecreaseRate;

		public bool EnableThreatDecrease => m_Config.EnableThreatValueDecrease;

		public float DecreaseIntervalLimit => m_Config.ThreatDecreaseIntervalLimit;

		public bool IsDecreaseThreat { get; private set; }

		public bool IsValid => DamageInstigatorEntityId != 0;

		public void UpdateConfig(ref AISenseDamageConfig config)
		{
			m_Config = config;
		}

		public void OnForget()
		{
			UnDamagedTime = 0f;
		}

		public void OnUpdate(float deltaTime)
		{
			UnDamagedTime += deltaTime;
			if (!EnableThreatDecrease)
			{
				return;
			}
			IsDecreaseThreat = UnDamagedTime >= UnDamagedTimeLimit;
			if (IsDecreaseThreat)
			{
				m_DecreaseInterval += deltaTime;
				if (m_DecreaseInterval >= DecreaseIntervalLimit)
				{
					m_DecreaseInterval -= DecreaseIntervalLimit;
					SetThreatValue(ThreatValue - ThreatDecreaseRate);
				}
			}
			else
			{
				m_DecreaseInterval = 0f;
			}
		}

		public void OnNewDamageAddThreat(float threatValue, ref AIStimulus stimulus)
		{
			UnDamagedTime = 0f;
			AddThreatValue(threatValue);
			stimulus.SetThreatValue(ThreatValue);
			LastSenseDamageStimulus = stimulus;
		}

		public void OnNewDamage(float threatValue, ref AIStimulus stimulus)
		{
			UnDamagedTime = 0f;
			SetThreatValue(threatValue);
			stimulus.SetThreatValue(ThreatValue);
			LastSenseDamageStimulus = stimulus;
		}

		private void SetThreatValue(float value)
		{
			ThreatValue = math.max(0f, value);
		}

		private void AddThreatValue(float addedValue)
		{
			ThreatValue += addedValue;
			SetThreatValue(ThreatValue);
		}

		public int CompareTo(AISenseDamageSourceInfo other)
		{
			return ThreatValue.CompareTo(other.ThreatValue) * -1;
		}
	}

	private Dictionary<uint, List<AISenseDamageSourceInfo>> _damageSources = new Dictionary<uint, List<AISenseDamageSourceInfo>>();

	private List<AIDamageEvent> _damageEvents = new List<AIDamageEvent>();

	private Dictionary<uint, AISenseDamageConfig> _configContainer = new Dictionary<uint, AISenseDamageConfig>();

	public override PerceptionSourceType SourceType { get; protected set; } = PerceptionSourceType.kSenseDamage;

	public override AISenseNotifyType NotifyType => AISenseNotifyType.OnEveryPerception;

	public override void Clear()
	{
		_damageSources.Clear();
		_damageEvents.Clear();
		_configContainer.Clear();
		base.Clear();
	}

	public override void UnregisterSource(uint inEntityId = 0u)
	{
		List<int> list = CollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<uint, List<AISenseDamageSourceInfo>> damageSource in _damageSources)
		{
			list.Clear();
			for (int i = 0; i < damageSource.Value.Count; i++)
			{
				if (damageSource.Value[i].DamageInstigatorEntityId == inEntityId)
				{
					list.Add(i);
				}
			}
			for (int num = list.Count - 1; num >= 0; num--)
			{
				damageSource.Value.RemoveAt(num);
			}
		}
		list.Clear();
		CollectionPool<List<int>, int>.Release(list);
		CollectionPool<List<int>, int>.Release(list);
	}

	public void ClearThreateningSourceInfo(uint listenerEntityId)
	{
		foreach (KeyValuePair<uint, List<AISenseDamageSourceInfo>> damageSource in _damageSources)
		{
			List<int> list = CollectionPool<List<int>, int>.Get();
			for (int i = 0; i < damageSource.Value.Count; i++)
			{
				if (damageSource.Value[i].DamageInstigatorEntityId == listenerEntityId)
				{
					list.Add(i);
				}
			}
			for (int num = list.Count - 1; num >= 0; num--)
			{
				damageSource.Value.RemoveAt(num);
			}
			list.Clear();
			CollectionPool<List<int>, int>.Release(list);
		}
		if (_damageSources.TryGetValue(listenerEntityId, out List<AISenseDamageSourceInfo> value))
		{
			value.Clear();
			CollectionPool<List<AISenseDamageSourceInfo>, AISenseDamageSourceInfo>.Release(value);
		}
		_damageSources.Remove(listenerEntityId);
	}

	public bool HasThreateningSourceInfo(uint entityId)
	{
		if (_damageSources.TryGetValue(entityId, out List<AISenseDamageSourceInfo> value) && value.Count > 0)
		{
			return true;
		}
		return false;
	}

	public AISenseDamageSourceInfo GetMostThreateningSourceInfo(uint entityId)
	{
		if (_damageSources.ContainsKey(entityId) && _damageSources[entityId].Count > 0)
		{
			_damageSources[entityId].Sort();
			return _damageSources[entityId][0];
		}
		return default;
	}

	public override void OnListenerAdded(uint listenerEntityId)
	{
		Entity entity = AttachedWorld.GetEntity(listenerEntityId);
		AISenseConfig senseConfig = GetSenseConfig(entity.GetComponent<AIPerceptionComponent, Game>(), SourceType);
		if (senseConfig != null)
		{
			_configContainer.Add(listenerEntityId, senseConfig as AISenseDamageConfig);
		}
	}

	public override void OnListenerRemoved(uint listenerId)
	{
		if (_configContainer.ContainsKey(listenerId))
		{
			ClearThreateningSourceInfo(listenerId);
			_configContainer.Remove(listenerId);
		}
	}

	public override void OnListenerUpdate(uint listenerId)
	{
		if (_configContainer.TryGetValue(listenerId, out AISenseDamageConfig value))
		{
			value.DigestPropertyDirty = false;
		}
	}

	public override void OnListenerForgetAll(uint listenerId)
	{
		if (_damageSources.TryGetValue(listenerId, out List<AISenseDamageSourceInfo> value))
		{
			value.Clear();
			_damageSources.Remove(listenerId);
		}
	}

	public override void OnListenerForgetSource(uint listenerId, FAISenseSourceId forgetSourceId)
	{
		if (!_damageSources.TryGetValue(listenerId, out List<AISenseDamageSourceInfo> value))
		{
			return;
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		for (int i = 0; i < value.Count; i++)
		{
			if (value[i].DamageInstigatorEntityId == forgetSourceId.EntityId)
			{
				list.Add(i);
			}
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			value.RemoveAt(num);
		}
		list.Clear();
		CollectionPool<List<int>, int>.Release(list);
	}

	public override float OnUpdate(float deltaTime)
	{
		UpdateDamageSource(deltaTime);
		foreach (KeyValuePair<uint, AISenseDamageConfig> item in _configContainer)
		{
			uint key = item.Key;
			Entity entity = AttachedWorld.GetEntity(key);
			if (entity == null || !PawnUtil.IsAlive(entity))
			{
				continue;
			}
			AISenseDamageConfig config = _configContainer[key];
			foreach (AIDamageEvent damageEvent in _damageEvents)
			{
				if (damageEvent.DamagedEntityId != key)
				{
					continue;
				}
				Entity entity2 = AttachedWorld.GetEntity(damageEvent.DamagedEntityId);
				if (entity2 != null && PawnUtil.IsAlive(entity2))
				{
					AIPerceptionComponent component = entity.GetComponent<AIPerceptionComponent, Game>();
					if (AISenseAffiliationFilter.ShouldSenseTeam(AttachedWorld, component.TeamId, damageEvent.TeamId, config.DetectionByAffiliation.GetAsFlags()))
					{
						TransformPositionComponent component2 = entity.GetComponent<TransformPositionComponent, Game>();
						AIStimulus stimulus = new AIStimulus(this, 1f, damageEvent.CacheInstigatorPosition, component2.LogicPosition);
						ProcessDamageThreat(damageEvent, ref stimulus, ref config);
						AIPerceptionUtility.RegisterStimulusToListener(new FAISenseSourceId(damageEvent.DamageInstigatorEntityId), component, ref stimulus);
					}
				}
			}
		}
		_damageEvents.Clear();
		return float.MaxValue;
	}

	private void UpdateDamageSource(float deltaTime)
	{
		foreach (KeyValuePair<uint, List<AISenseDamageSourceInfo>> damageSource in _damageSources)
		{
			for (int i = 0; i < damageSource.Value.Count; i++)
			{
				AISenseDamageSourceInfo value = damageSource.Value[i];
				value.OnUpdate(deltaTime);
				damageSource.Value[i] = value;
			}
		}
	}

	private void ProcessDamageThreat(AIDamageEvent damageEvent, ref AIStimulus stimulus, ref AISenseDamageConfig config)
	{
		bool flag = true;
		float threatValue = damageEvent.ThreatValue + (damageEvent.InCrosshair ? config.InCrosshairRadiusAdd : config.OriginMulti);
		if (_damageSources.TryGetValue(damageEvent.DamagedEntityId, out List<AISenseDamageSourceInfo> value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				AISenseDamageSourceInfo value2 = value[i];
				if (value2.DamageInstigatorEntityId == damageEvent.DamageInstigatorEntityId)
				{
					flag = false;
					value2.UpdateConfig(ref config);
					if (config.OverrideThreatValueWhenDamaged)
					{
						value2.OnNewDamage(threatValue, ref stimulus);
					}
					else
					{
						value2.OnNewDamageAddThreat(threatValue, ref stimulus);
					}
					value[i] = value2;
					break;
				}
			}
		}
		else
		{
			_damageSources[damageEvent.DamagedEntityId] = CollectionPool<List<AISenseDamageSourceInfo>, AISenseDamageSourceInfo>.Get();
		}
		if (flag)
		{
			AISenseDamageSourceInfo item = new AISenseDamageSourceInfo
			{
				LastDamageInfo = damageEvent.DamageInfo,
				DamageCauserEntityId = damageEvent.DamageCauserEntityId,
				DamageInstigatorEntityId = damageEvent.DamageInstigatorEntityId,
				ThreatValue = threatValue,
				UnDamagedTime = 0f,
				LastSenseDamageStimulus = stimulus
			};
			item.UpdateConfig(ref config);
			_damageSources[damageEvent.DamagedEntityId].Add(item);
			stimulus.SetThreatValue(threatValue);
		}
	}

	public static void ReportDamageEvent(World world, ApplyDamageInfo damageInfo, bool inInCrosshair = false, float threatValue = 0f, string optionalTag = "")
	{
		if (AIPerceptionUtility.GetData(world).Senses.TryGetValue(PerceptionSourceType.kSenseDamage, out AISense value))
		{
			AIDamageEvent damageEvent = new AIDamageEvent(world, damageInfo, inInCrosshair, threatValue, optionalTag);
			(value as AISenseDamage).RegisterEvent(damageEvent);
		}
	}

	private void RegisterEvent(AIDamageEvent damageEvent)
	{
		_damageEvents.Add(damageEvent);
		RequestImmediateUpdate();
	}
}
