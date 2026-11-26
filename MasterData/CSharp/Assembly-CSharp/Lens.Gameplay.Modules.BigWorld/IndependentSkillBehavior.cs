using Azur.Core.MMap;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class IndependentSkillBehavior : SkillBehaviorBase
{
	private ConfigIndependentSkillBehaviorData m_data;

	private EntityHandle m_entity;

	private AliveSkillSystem m_ass;

	public override string behaviorName { get; set; } = "IndependentSkillBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_data = data.ReadAs<ConfigIndependentSkillBehaviorData>();
		m_ass = entity.entity.GetSystem<AliveSkillSystem>();
	}

	public override void Start()
	{
		base.Start();
		int skillId = ((ISkillBehavior)this).skillId;
		EntityManager.CreateIndependentSkill(m_entity, skillId, m_data.setIndependentSkillGroup, m_data.startFrame, (EntityHandle independent) =>
		{
			if (independent != null)
			{
				using (SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>())
				{
					skillTransmitArgs.skillId = skillId;
					if (m_ass.TryGetSkillPlayer(skillId, out var skillPlayer))
					{
						skillTransmitArgs.index = skillPlayer.currentSubSkillIndex;
					}
					independent.entity.Transmit(ETransmitType.IndependentSkillStart, skillTransmitArgs);
				}
			}
		}, CreateRelatedVerifyInfo(), subSkillPlayer.detectTarget);
	}

	public override void Update(int frame)
	{
		base.Update(frame);
	}

	public void UpdateTime(float deltaTime)
	{
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	public override void End()
	{
		base.End();
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_data = default;
	}
}
