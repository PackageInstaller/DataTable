using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/技能")]
[Description("通过Boss类Token比例返还Boss类Token,必定返回成功")]
[Name("返还Boss类Token", 0)]
public class RecoverBossToken : ActionTask
{
	[RequiredField]
	[Name("技能槽位", 0)]
	public BBParameter<int> skillSlot;

	private SkillProperty.Skill m_skill;

	protected override string info => $"技能id[{m_skill?.id}]token[{m_skill?.config.aiToken}]";

	protected override void OnExecute()
	{
		m_skill = entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(skillSlot.value);
		if (m_skill == null)
		{
			EndAction(success: false);
			return;
		}
		Singleton<AttackTokenManager>.Instance.RecoverBossSkillTokenByPercent(m_skill.config.aiToken);
		EndAction(success: true);
	}
}
