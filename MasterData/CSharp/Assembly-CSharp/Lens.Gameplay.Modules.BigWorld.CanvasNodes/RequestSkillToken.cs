using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/技能")]
[Description("尝试申请技能Token，根据申请结果返回成功或者失败")]
[Name("申请技能Token", 0)]
public class RequestSkillToken : ActionTask
{
	[RequiredField]
	[Name("技能槽位", 0)]
	public BBParameter<int> skillSlot;

	private SkillProperty.Skill m_skill;

	protected override void OnExecute()
	{
		m_skill = entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(skillSlot.value);
		if (m_skill == null)
		{
			EndAction(success: false);
			return;
		}
		ETokenType aiTokenType = (ETokenType)m_skill.config.aiTokenType;
		AttackTokenManager.RequestToken(entity, aiTokenType, m_skill.config.aiToken, OnRequestToken);
	}

	private void OnRequestToken(TokenResponse response)
	{
		if (isRunning)
		{
			EndAction(response.result);
		}
	}

	protected override void OnStop()
	{
	}
}
