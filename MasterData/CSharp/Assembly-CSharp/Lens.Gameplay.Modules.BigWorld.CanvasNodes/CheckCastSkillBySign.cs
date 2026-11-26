using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonsterBattle/Condition")]
[Name("根据标识检查技能释放", 0)]
public class CheckCastSkillBySign : ConditionTask
{
	[Name("识别标识", 0)]
	public BBParameter<string> sign;

	[Name("技能Id", 0)]
	public BBParameter<int> skillId;

	private bool m_isCastSkill;

	private AliveEntity m_checkEntity;

	protected override string info => "检查技能释放";

	protected override void OnEnable()
	{
		base.OnEnable();
		m_isCastSkill = false;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		m_isCastSkill = false;
		if (m_checkEntity != null && m_checkEntity.IsValid())
		{
			m_checkEntity.handler.onCastSkill.Remove(OnCastSkill);
		}
		m_checkEntity = null;
	}

	public void OnCastSkill(SkillProperty.Skill skill)
	{
		m_isCastSkill = skill.id == skillId.value;
	}

	protected override bool OnCheck()
	{
		if (m_checkEntity == null && blackboard.variables.TryGetValue(sign.name, out var value))
		{
			m_checkEntity = EntityManager.GetAliveEntity((int)value.value)?.entity as AliveEntity;
			if (m_checkEntity != null && m_checkEntity.IsValid())
			{
				m_checkEntity.handler.onCastSkill.Add(OnCastSkill);
			}
		}
		return m_isCastSkill;
	}
}
