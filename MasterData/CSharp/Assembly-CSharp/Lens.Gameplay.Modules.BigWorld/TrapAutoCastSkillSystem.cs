using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class TrapAutoCastSkillSystem : ISystem, IClass, IUpdate, IEvent, ITransmit
{
	private const int C_DEFAULT_SLOT = 1;

	private const int C_DEFAULT_OFFSET = 0;

	private const float C_DEFAULT_INTERVAL = 3f;

	private EntityHandle m_EntityHandle;

	private float m_Timer;

	private float m_TimeOffset;

	private float m_Interval;

	private int m_SkillSlot;

	private bool m_IsActive = true;

	private bool m_IsSkillCastingPaused;

	public string className { get; set; } = "TrapAutoCastSkillSystem";

	public bool isUpdateFrameAble { get; }

	public bool staticBeforeUpdateCondition { get; }

	public bool staticLateUpdateCondition { get; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public async UniTask Initialize(EntityHandle entity)
	{
		m_EntityHandle = entity;
		(int slot, int offset, float interval) autoCastSkillConfig = GetAutoCastSkillConfig(entity);
		int item = autoCastSkillConfig.slot;
		int item2 = autoCastSkillConfig.offset;
		float item3 = autoCastSkillConfig.interval;
		m_SkillSlot = item;
		m_TimeOffset = item2;
		m_Interval = item3;
		m_Timer = ((m_Interval > 0f) ? Mathf.Floor((Time.time - m_TimeOffset) / m_Interval) : (-1f));
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnUpdate()
	{
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
		if (!m_IsActive || m_IsSkillCastingPaused || m_EntityHandle == null || !m_EntityHandle.IsValid() || m_Interval <= 0f)
		{
			return;
		}
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		SkillProperty.Skill skillBySlot = entity.data.skillProperty.GetSkillBySlot(m_SkillSlot);
		if (skillBySlot != null)
		{
			float num = Mathf.Floor((Time.time - m_TimeOffset) / m_Interval);
			if (num > m_Timer)
			{
				m_Timer = num;
				SkillUtility.CastSkill(m_EntityHandle, skillBySlot.id);
			}
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnEvent(EEventType type, BaseEventArgs args)
	{
		if (type == EEventType.WorldItemSwitchGroupStateChange && args is WorldItemSwitchGroupStateChangeArgs worldItemSwitchGroupStateChangeArgs)
		{
			m_IsActive = worldItemSwitchGroupStateChangeArgs.isOn;
		}
	}

	public void SetActive(bool active)
	{
		m_IsActive = active;
	}

	public void PauseSkillCasting()
	{
		m_IsSkillCastingPaused = true;
	}

	public void ResumeSkillCasting()
	{
		m_IsSkillCastingPaused = false;
		if (!(m_Interval <= 0f))
		{
			float num = Time.time - m_TimeOffset;
			m_Timer = Mathf.Floor(num / m_Interval);
		}
	}

	public void OnReset()
	{
		m_EntityHandle = null;
		m_Timer = -1f;
		m_TimeOffset = 0f;
		m_Interval = 0f;
		m_SkillSlot = 1;
		m_IsActive = true;
		m_IsSkillCastingPaused = false;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.WorldItemAutoCastSkillOn:
			ResumeSkillCasting();
			break;
		case ETransmitType.WorldItemAutoCastSkillOff:
			PauseSkillCasting();
			break;
		}
	}

	private (int slot, int offset, float interval) GetAutoCastSkillConfig(EntityHandle entity)
	{
		int item = 1;
		int item2 = 0;
		float item3 = 3f;
		WorldItemEntity entity2 = entity.GetEntity<WorldItemEntity>();
		if (entity2 == null)
		{
			return (slot: item, offset: item2, interval: item3);
		}
		WorldItemData data = entity2.data;
		if (data.worldMapId > 0)
		{
			TDWorldmap data2 = TDWorldmapTable.GetData(data.worldMapId, data.worldId);
			if (data2 != null && data2.expandParams != null && data2.expandParams.TryGetValue("autoCastSkill", out var value))
			{
				string[] array = value.Split(":");
				if (array.Length == 3)
				{
					item = int.Parse(array[0]);
					item2 = int.Parse(array[1]);
					item3 = float.Parse(array[2]);
				}
			}
		}
		return (slot: item, offset: item2, interval: item3);
	}
}
