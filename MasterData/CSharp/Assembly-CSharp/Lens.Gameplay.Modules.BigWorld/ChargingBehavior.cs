using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(2)]
public class ChargingBehavior : SkillBehaviorBase, ISkillStartEvent
{
	private enum ChargingState
	{
		Inactive,
		Increase,
		Hold,
		Decrease
	}

	private ConfigChargingBehaviorData m_data;

	private EntityHandle m_entity;

	private ChargingState m_state;

	private float m_holdTimer;

	private float m_curChargingValue;

	private const float UpperLimit = 100f;

	private const float LowerLimit = 0f;

	public override string behaviorName { get; set; } = "ChargingBehavior";

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_data = data.ReadAs<ConfigChargingBehaviorData>();
		m_entity = entity;
	}

	public void SkillStart()
	{
		m_holdTimer = 0f;
		m_curChargingValue = 0f;
		float num = ClampChargingProgress(m_curChargingValue);
		m_entity.GetData<AliveData>().skillSyncInfo.SetChargingValue(ClampChargingProgress(num), num);
	}

	public override void Start()
	{
		base.Start();
		m_state = ChargingState.Increase;
	}

	private float CalcCurChargingProgress(float value)
	{
		return (value - 0f) / 100f;
	}

	private float ClampChargingProgress(float value)
	{
		if (value < GetMinChargeProcess())
		{
			return GetMinChargeProcess();
		}
		return value;
	}

	private float GetMinChargeProcess()
	{
		return m_data.minChargeProcess / 100f;
	}

	public override void UpdateTime(float deltaTime, int frame)
	{
		base.UpdateTime(deltaTime, frame);
		switch (m_state)
		{
		case ChargingState.Increase:
			m_curChargingValue += m_data.increaseSpeed * deltaTime;
			if (m_curChargingValue >= 100f)
			{
				m_curChargingValue = 100f;
				m_holdTimer = 0f;
				m_state = ChargingState.Hold;
			}
			break;
		case ChargingState.Hold:
			m_holdTimer += deltaTime;
			if (m_holdTimer >= m_data.delayTime)
			{
				m_state = ChargingState.Decrease;
			}
			break;
		case ChargingState.Decrease:
			m_curChargingValue -= m_data.decreaseSpeed * deltaTime;
			if (m_curChargingValue <= 0f)
			{
				m_curChargingValue = 0f;
				m_state = ChargingState.Increase;
			}
			break;
		}
		float num = CalcCurChargingProgress(m_curChargingValue);
		m_entity.GetData<AliveData>().skillSyncInfo.SetChargingValue(ClampChargingProgress(num), num);
	}

	public override void End()
	{
		m_state = ChargingState.Inactive;
		m_holdTimer = 0f;
		m_curChargingValue = 0f;
		base.End();
	}

	public override void OnReset()
	{
		base.OnReset();
		m_data = default;
		m_state = ChargingState.Inactive;
		m_holdTimer = 0f;
		m_curChargingValue = 0f;
		m_entity.GetData<AliveData>().skillSyncInfo.SetChargingValue(0, 0);
		m_entity = null;
	}
}
