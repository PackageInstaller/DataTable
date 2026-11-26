using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

public class MoveRotateModeBehavior : SkillBehaviorBase
{
	private ConfigMoveRotateModeBehaviorData m_data;

	private int frameDataCount;

	private AliveEntity m_entity;

	private IModel m_model;

	private int m_modeId;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override string behaviorName { get; set; } = "HenShinBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_data = data.ReadAs<ConfigMoveRotateModeBehaviorData>();
		m_entity = entity.entity as AliveEntity;
	}

	public override void Start()
	{
		base.Start();
		frameDataCount = m_data.moveRotateModeFrameDatas.Count;
		m_modeId = -1;
		for (int i = 0; i < frameDataCount; i++)
		{
			ConfigMoveRotateModeBehaviorFrameData configMoveRotateModeBehaviorFrameData = m_data.moveRotateModeFrameDatas[i];
			if (configMoveRotateModeBehaviorFrameData.frame == 0)
			{
				if (m_modeId != -1)
				{
					m_entity.state.UnSetStateMoveRotateMode(EFsmStateType.Skill, m_modeId);
					m_modeId = -1;
				}
				m_modeId = m_entity.state.SetStateMoveRotateMode(ESettingType.MoveRotateModeBehavior, EFsmStateType.Skill, configMoveRotateModeBehaviorFrameData.combineType, (configMoveRotateModeBehaviorFrameData.kiboBattleOver && KiboDuelAPI.IsInKiBoDuel()) ? configMoveRotateModeBehaviorFrameData.kiboBattleVelocityType : configMoveRotateModeBehaviorFrameData.velocityType, (configMoveRotateModeBehaviorFrameData.kiboBattleOver && KiboDuelAPI.IsInKiBoDuel()) ? configMoveRotateModeBehaviorFrameData.kiboBattleRotationType : configMoveRotateModeBehaviorFrameData.rotationType);
				break;
			}
		}
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		int num = frame - startFrame;
		if (num <= 0)
		{
			return;
		}
		for (int i = 0; i < frameDataCount; i++)
		{
			ConfigMoveRotateModeBehaviorFrameData configMoveRotateModeBehaviorFrameData = m_data.moveRotateModeFrameDatas[i];
			if (configMoveRotateModeBehaviorFrameData.frame != num)
			{
				continue;
			}
			if (configMoveRotateModeBehaviorFrameData.combineType == MoveRotateModeBehaviorData.ECombineType.Reset)
			{
				if (m_modeId != -1)
				{
					m_entity.state.UnSetStateMoveRotateMode(EFsmStateType.Skill, m_modeId);
					m_modeId = -1;
				}
				break;
			}
			if (m_modeId != -1)
			{
				m_entity.state.UnSetStateMoveRotateMode(EFsmStateType.Skill, m_modeId);
				m_modeId = -1;
			}
			m_modeId = m_entity.state.SetStateMoveRotateMode(ESettingType.MoveRotateModeBehavior, EFsmStateType.Skill, configMoveRotateModeBehaviorFrameData.combineType, (configMoveRotateModeBehaviorFrameData.kiboBattleOver && KiboDuelAPI.IsInKiBoDuel()) ? configMoveRotateModeBehaviorFrameData.kiboBattleVelocityType : configMoveRotateModeBehaviorFrameData.velocityType, (configMoveRotateModeBehaviorFrameData.kiboBattleOver && KiboDuelAPI.IsInKiBoDuel()) ? configMoveRotateModeBehaviorFrameData.kiboBattleRotationType : configMoveRotateModeBehaviorFrameData.rotationType);
			break;
		}
	}

	public override void End()
	{
		base.End();
		if (m_modeId != -1)
		{
			m_entity.state.UnSetStateMoveRotateMode(EFsmStateType.Skill, m_modeId);
			m_modeId = -1;
		}
	}
}
