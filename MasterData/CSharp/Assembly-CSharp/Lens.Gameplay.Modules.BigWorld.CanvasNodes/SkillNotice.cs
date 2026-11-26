using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/技能")]
[Description("")]
[Name("技能喊话", 0)]
[Icon("Skill", false, "")]
public class SkillNotice : ActionTask
{
	[Name("喊话技能槽位", 0)]
	public BBParameter<int> slot;

	[Name("持续时间", 0)]
	public int time;

	private SkillProperty.Skill m_skill;

	protected override string info
	{
		get
		{
			if (m_skill != null)
			{
				return $"技能喊话[{slot.value}]:<color=#f7e404>{m_skill.config.skillId}</color>";
			}
			return $"技能喊话[{slot}]";
		}
	}

	protected override void OnExecute()
	{
		m_skill = entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(slot.value);
		if (m_skill != null)
		{
			PresentationUtility.SyncSkillNotice(entity, m_skill.config.skillId, time);
			EndAction();
			if (entity.GetEntity<AliveEntity>().data.campType == ECampType.Monster && (entity.GetEntity<AliveEntity>().data as MonsterData).config.enemyType == 1)
			{
				PresentationUtility.SyncCustomMediaPackPlay(entity, EMediaPackBattleEvent.UltraSkillCv);
			}
		}
	}
}
