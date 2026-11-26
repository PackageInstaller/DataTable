using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemAutoCastSkillOnOffBehaviour : WorldItemBehaviourBaseV2WithShadowForceUpdate<WorldItemAutoCastSkillOnOffConfig>
{
	private bool m_HasSet;

	private bool m_IsOn = true;

	protected override void OnPlay(WorldItemAutoCastSkillOnOffConfig config)
	{
		m_HasSet = false;
		m_IsOn = config.isOn;
	}

	protected override void OnTick(float deltaTime)
	{
		if (!m_HasSet)
		{
			TrySetAutoCastSkillState();
		}
	}

	public override void SetNormalizedTime(string performName, float normalizedTime)
	{
		if (TryGetPerform(performName, out var perform))
		{
			m_CurrentPerformName = perform.performanceName;
			m_IsOn = perform.isOn;
			float num = ((perform.delay < 0f) ? 0f : perform.delay);
			m_PassTime = Mathf.Max(0f, normalizedTime) * num;
			if (!m_HasSet && m_PassTime >= num)
			{
				TrySetAutoCastSkillState();
			}
		}
	}

	private void TrySetAutoCastSkillState()
	{
		if (m_HasSet)
		{
			return;
		}
		m_HasSet = true;
		m_IsPlaying = false;
		if (!m_DataAggregate)
		{
			return;
		}
		ulong worldUnitId = m_DataAggregate.WorldUnitId;
		if (worldUnitId == 0L)
		{
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId);
		if (worldUnit == null)
		{
			return;
		}
		WorldEntity instance = worldUnit.GetInstance<WorldEntity>();
		if (instance != null)
		{
			if (m_IsOn)
			{
				instance.Transmit(ETransmitType.WorldItemAutoCastSkillOn, null);
			}
			else
			{
				instance.Transmit(ETransmitType.WorldItemAutoCastSkillOff, null);
			}
		}
	}
}
