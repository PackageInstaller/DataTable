using System.Collections.Generic;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillTuningPerformanceChecker
{
	private struct TuningCondition
	{
		public int elementId;

		public int requiredLayers;
	}

	private class SkillSlotData
	{
		public int skillSlot;

		public int skillId;

		public Dictionary<int, List<ParsedConfig>> configsBySubSkillId = new Dictionary<int, List<ParsedConfig>>();

		public bool isSatisfied;

		public HashSet<int> matchedConfigIds = new HashSet<int>();
	}

	private struct ParsedConfig
	{
		public TDSkillTuningPerformance tableConfig;

		public List<TuningCondition> conditions;
	}

	private static readonly int[] s_MonitoredSlots = new int[4] { 4, 1, 3, 206 };

	private readonly Dictionary<int, SkillSlotData> m_slotDataBySlot = new Dictionary<int, SkillSlotData>();

	private readonly HashSet<int> m_monitoredElementIds = new HashSet<int>();

	private static readonly HashSet<int> s_tempConfigIds = new HashSet<int>();

	private Dictionary<int, SkillPlayer> m_skills;

	private EntityHandle m_heroEntity;

	private AliveData m_data;

	private bool m_initialized;

	private HeroData m_heroData;

	private EntityHandle m_observedPetEntity;

	public void Initialize(EntityHandle heroEntity, Dictionary<int, SkillPlayer> skills, bool forceNotify = false)
	{
		m_heroEntity = heroEntity;
		m_skills = skills;
		m_data = heroEntity.entity.data as AliveData;
		m_heroData = heroEntity.GetEntity<HeroEntity>()?.data;
		m_slotDataBySlot.Clear();
		m_monitoredElementIds.Clear();
		if (m_data == null)
		{
			return;
		}
		for (int i = 0; i < s_MonitoredSlots.Length; i++)
		{
			int num = s_MonitoredSlots[i];
			SkillProperty.Skill skill = ((num != 206) ? m_data.skillProperty.GetSkillBySlot(num) : GetPetSkillBySlot(num));
			if (skill == null)
			{
				continue;
			}
			int id = skill.id;
			List<TDSkillTuningPerformance> allBySkillId = TDSkillTuningPerformanceTable.GetAllBySkillId(id);
			if (allBySkillId == null || allBySkillId.Count == 0)
			{
				continue;
			}
			SkillSlotData skillSlotData = new SkillSlotData
			{
				skillSlot = num,
				skillId = id
			};
			for (int j = 0; j < allBySkillId.Count; j++)
			{
				TDSkillTuningPerformance tableConfig = allBySkillId.get_Item(j);
				List<TuningCondition> list = new List<TuningCondition>();
				Dictionary<int, int> tuningCost = tableConfig.tuningCost;
				if (tuningCost != null)
				{
					foreach (KeyValuePair<int, int> item in tuningCost)
					{
						list.Add(new TuningCondition
						{
							elementId = item.Key,
							requiredLayers = item.Value
						});
					}
				}
				if (!skillSlotData.configsBySubSkillId.TryGetValue(tableConfig.subSkillID, out var value))
				{
					value = new List<ParsedConfig>();
					skillSlotData.configsBySubSkillId.set_Item(tableConfig.subSkillID, value);
				}
				value.Add(new ParsedConfig
				{
					tableConfig = tableConfig,
					conditions = list
				});
				for (int k = 0; k < list.Count; k++)
				{
					m_monitoredElementIds.Add(list.get_Item(k).elementId);
				}
			}
			m_slotDataBySlot.set_Item(num, skillSlotData);
		}
		if (m_heroData != null)
		{
			(m_heroEntity.GetEntity<AliveEntity>()?.handler)?.elementEventHandler.RegisterElementEventHandler(OnElementChange);
			m_heroEntity.GetEntity<HeroEntity>()?.handler.AddOnHeroExitHandler(OnHeroExit);
			EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.handler.onControllingEntitySwitch.Add(OnControllingEntitySwitch);
			m_data.skillProperty.RegisterSkillCooldownChangeEvent(OnSkillCooldownChanged);
			m_data.aliveProperty.RegisterSpHpChangeEvent(OnSpHpChange);
			m_initialized = true;
			m_heroData.RegisterPetEntityChangeEvent(OnPetEntityChange);
			BindPetEvents(m_heroData.petEntity);
			EvaluateAll(forceNotify);
		}
	}

	public void Dispose()
	{
		if (m_initialized && m_heroEntity != null)
		{
			(m_heroEntity.GetEntity<AliveEntity>()?.handler)?.elementEventHandler.UnRegisterElementEventHandle(OnElementChange);
			m_heroEntity.GetEntity<HeroEntity>()?.handler.RemoveOnHeroExitHandler(OnHeroExit);
			EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.handler.onControllingEntitySwitch.Remove(OnControllingEntitySwitch);
			m_data.skillProperty.RemoveSkillCooldownChangeEvent(OnSkillCooldownChanged);
			m_data.aliveProperty.RemoveSpHpChangeEvent(OnSpHpChange);
			m_heroData.RemovePetEntityChangeEvent(OnPetEntityChange);
			UnbindPetEvents();
		}
		m_slotDataBySlot.Clear();
		m_monitoredElementIds.Clear();
		m_skills = null;
		m_heroEntity = null;
		m_data = null;
		m_heroData = null;
		m_observedPetEntity = null;
		m_initialized = false;
	}

	public void OnSkillIndexChanged(int skillId)
	{
		foreach (KeyValuePair<int, SkillSlotData> item in m_slotDataBySlot)
		{
			if (item.Value.skillId == skillId)
			{
				EvaluateSlot(item.Value);
				break;
			}
		}
	}

	private void OnHeroExit(EntityHandle obj)
	{
		foreach (KeyValuePair<int, SkillSlotData> item in m_slotDataBySlot)
		{
			OnTuningStatusChanged(item.Key, isSatisfied: false, null);
		}
	}

	private void OnControllingEntitySwitch(EntityHandle lastEntity, EntityHandle nextEntity)
	{
		if (EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.controllingEntity == m_heroEntity)
		{
			EvaluateAll(forceNotify: true);
		}
	}

	private void OnElementChange(ElementEventInfo info)
	{
		if (EntityManager.MainPlayer.GetData<PlayerData>().controllingEntity != m_heroEntity || !m_monitoredElementIds.Contains(info.configId))
		{
			return;
		}
		foreach (KeyValuePair<int, SkillSlotData> item in m_slotDataBySlot)
		{
			EvaluateSlot(item.Value);
		}
	}

	private void EvaluateAll(bool forceNotify = false)
	{
		foreach (KeyValuePair<int, SkillSlotData> item in m_slotDataBySlot)
		{
			EvaluateSlot(item.Value, forceNotify);
		}
	}

	private void EvaluateSlot(SkillSlotData slotData, bool forceNotify = false)
	{
		List<TDSkillTuningPerformance> list = null;
		bool flag = false;
		SkillPlayer skillPlayerForSlot = GetSkillPlayerForSlot(slotData.skillSlot, slotData.skillId);
		if (skillPlayerForSlot != null)
		{
			int skillIndex = skillPlayerForSlot.skillIndex;
			if (slotData.configsBySubSkillId.TryGetValue(skillIndex, out var value))
			{
				flag = true;
				bool flag2 = IsSkillReady(slotData.skillSlot, slotData.skillId);
				for (int i = 0; i < value.Count; i++)
				{
					ParsedConfig parsedConfig = value.get_Item(i);
					if (flag2 && EvaluateConditions(parsedConfig.conditions))
					{
						if (list == null)
						{
							list = new List<TDSkillTuningPerformance>();
						}
						list.Add(parsedConfig.tableConfig);
					}
				}
			}
		}
		bool isSatisfied = list != null && list.Count > 0;
		s_tempConfigIds.Clear();
		if (list != null)
		{
			for (int j = 0; j < list.Count; j++)
			{
				s_tempConfigIds.Add(list.get_Item(j).id);
			}
		}
		if (!forceNotify && s_tempConfigIds.SetEquals(slotData.matchedConfigIds))
		{
			return;
		}
		slotData.isSatisfied = isSatisfied;
		slotData.matchedConfigIds.Clear();
		foreach (int s_tempConfigId in s_tempConfigIds)
		{
			slotData.matchedConfigIds.Add(s_tempConfigId);
		}
		if (flag)
		{
			OnTuningStatusChanged(slotData.skillSlot, isSatisfied, list);
		}
		else if (forceNotify)
		{
			OnTuningStatusChanged(slotData.skillSlot, isSatisfied: false, null);
		}
	}

	private bool EvaluateConditions(List<TuningCondition> conditions)
	{
		if (m_data == null || conditions == null || conditions.Count == 0)
		{
			return false;
		}
		List<BaseElement> existElements = m_data.elementProperty.existElements;
		for (int i = 0; i < conditions.Count; i++)
		{
			TuningCondition tuningCondition = conditions.get_Item(i);
			bool flag = false;
			for (int j = 0; j < existElements.Count; j++)
			{
				BaseElement baseElement = existElements.get_Item(j);
				if (!baseElement.free && baseElement.elementId == tuningCondition.elementId && baseElement.numberLayers >= tuningCondition.requiredLayers)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	private void InitializePetUltraSlot()
	{
		int num = 206;
		SkillProperty.Skill petSkillBySlot = GetPetSkillBySlot(num);
		if (petSkillBySlot == null)
		{
			return;
		}
		int id = petSkillBySlot.id;
		List<TDSkillTuningPerformance> allBySkillId = TDSkillTuningPerformanceTable.GetAllBySkillId(id);
		if (allBySkillId == null || allBySkillId.Count == 0)
		{
			return;
		}
		SkillSlotData skillSlotData = new SkillSlotData
		{
			skillSlot = num,
			skillId = id
		};
		for (int i = 0; i < allBySkillId.Count; i++)
		{
			TDSkillTuningPerformance tableConfig = allBySkillId.get_Item(i);
			List<TuningCondition> list = new List<TuningCondition>();
			Dictionary<int, int> tuningCost = tableConfig.tuningCost;
			if (tuningCost != null)
			{
				foreach (KeyValuePair<int, int> item in tuningCost)
				{
					list.Add(new TuningCondition
					{
						elementId = item.Key,
						requiredLayers = item.Value
					});
				}
			}
			if (!skillSlotData.configsBySubSkillId.TryGetValue(tableConfig.subSkillID, out var value))
			{
				value = new List<ParsedConfig>();
				skillSlotData.configsBySubSkillId.set_Item(tableConfig.subSkillID, value);
			}
			value.Add(new ParsedConfig
			{
				tableConfig = tableConfig,
				conditions = list
			});
			for (int j = 0; j < list.Count; j++)
			{
				m_monitoredElementIds.Add(list.get_Item(j).elementId);
			}
		}
		m_slotDataBySlot.set_Item(num, skillSlotData);
	}

	private SkillPlayer GetSkillPlayerForSlot(int slot, int skillId)
	{
		if (slot == 206)
		{
			return GetPetSkillBySlot(slot)?.skillPlayer;
		}
		if (m_skills != null && m_skills.TryGetValue(skillId, out var value))
		{
			return value;
		}
		return null;
	}

	private bool IsSkillReady(int slot, int skillId)
	{
		SkillProperty.Skill skill;
		AliveData aliveData;
		if (slot == 206)
		{
			skill = GetPetSkillBySlot(slot);
			aliveData = (m_heroData?.petEntity)?.GetEntity<AliveEntity>()?.data;
		}
		else
		{
			skill = m_data.skillProperty.GetSkillBySlot(slot);
			aliveData = m_data;
		}
		if (skill == null || aliveData == null)
		{
			return false;
		}
		if ((float)(BattleManager.IsInKiBoBattle() ? skill.config.kiBoSpMax : skill.config.spCost) > aliveData.aliveProperty.sp)
		{
			return false;
		}
		if (!skill.Ready())
		{
			return false;
		}
		if (!skill.CanReleaseSkill(aliveData))
		{
			return false;
		}
		return true;
	}

	private SkillProperty.Skill GetPetSkillBySlot(int slot)
	{
		return ((m_heroData?.petEntity)?.GetEntity<AliveEntity>()?.data)?.skillProperty?.GetSkillBySlot(slot);
	}

	private void BindPetEvents(EntityHandle petEntity)
	{
		if (petEntity != null && petEntity.IsValid())
		{
			m_observedPetEntity = petEntity;
			AliveData aliveData = petEntity.GetEntity<AliveEntity>()?.data;
			if (aliveData != null)
			{
				aliveData.skillProperty?.RegisterSkillCooldownChangeEvent(OnPetSkillCooldownChanged);
				aliveData.aliveProperty?.RegisterSpHpChangeEvent(OnPetSpHpChange);
			}
		}
	}

	private void UnbindPetEvents()
	{
		if (m_observedPetEntity == null)
		{
			return;
		}
		if (m_observedPetEntity.IsValid())
		{
			AliveData aliveData = m_observedPetEntity.GetEntity<AliveEntity>()?.data;
			if (aliveData != null)
			{
				aliveData.skillProperty?.RemoveSkillCooldownChangeEvent(OnPetSkillCooldownChanged);
				aliveData.aliveProperty?.RemoveSpHpChangeEvent(OnPetSpHpChange);
			}
		}
		m_observedPetEntity = null;
	}

	private void OnPetEntityChange(EntityHandle oldPet, EntityHandle newPet)
	{
		UnbindPetEvents();
		BindPetEvents(newPet);
		bool flag = m_slotDataBySlot.ContainsKey(206);
		bool flag2 = newPet?.IsValid() ?? false;
		if (!flag & flag2)
		{
			InitializePetUltraSlot();
		}
		else if (flag && !flag2)
		{
			OnTuningStatusChanged(206, isSatisfied: false, null);
			m_slotDataBySlot.Remove(206);
		}
		else if (flag & flag2)
		{
			m_slotDataBySlot.Remove(206);
			InitializePetUltraSlot();
		}
		EvaluateAll(forceNotify: true);
	}

	private void OnSkillCooldownChanged()
	{
		if (EntityManager.MainPlayer.GetData<PlayerData>().controllingEntity == m_heroEntity)
		{
			EvaluateAll();
		}
	}

	private void OnSpHpChange(EAliveSpHpChangeType changeType, int value)
	{
		if (changeType == EAliveSpHpChangeType.SpChange && EntityManager.MainPlayer.GetData<PlayerData>().controllingEntity == m_heroEntity)
		{
			EvaluateAll();
		}
	}

	private void OnPetSkillCooldownChanged()
	{
		if (EntityManager.MainPlayer.GetData<PlayerData>().controllingEntity == m_heroEntity)
		{
			EvaluateAll();
		}
	}

	private void OnPetSpHpChange(EAliveSpHpChangeType changeType, int value)
	{
		if (changeType == EAliveSpHpChangeType.SpChange && EntityManager.MainPlayer.GetData<PlayerData>().controllingEntity == m_heroEntity)
		{
			EvaluateAll();
		}
	}

	private void OnTuningStatusChanged(int skillSlot, bool isSatisfied, List<TDSkillTuningPerformance> configs)
	{
		if (isSatisfied && configs != null && configs.Count > 0)
		{
			EHeroUltimateOverLimitState eHeroUltimateOverLimitState = EHeroUltimateOverLimitState.None;
			for (int i = 0; i < configs.Count; i++)
			{
				switch (configs.get_Item(i).uIperformance)
				{
				case 1:
					eHeroUltimateOverLimitState |= EHeroUltimateOverLimitState.ClickOverLimit;
					break;
				case 2:
					eHeroUltimateOverLimitState |= EHeroUltimateOverLimitState.LongPressOverLimit;
					break;
				}
			}
			ModuleBattleEventDispatcher.DispatchHeroUltimateOverLimitChange(skillSlot, eHeroUltimateOverLimitState);
			string.Format("调谐UI: {0} - {1} - {2} - {3}", m_data.entityId, skillSlot, "满足", eHeroUltimateOverLimitState);
		}
		else
		{
			ModuleBattleEventDispatcher.DispatchHeroUltimateOverLimitChange(skillSlot, EHeroUltimateOverLimitState.None);
			string.Format("调谐UI: {0} - {1} - {2}", m_data.entityId, skillSlot, "不满足");
		}
	}
}
