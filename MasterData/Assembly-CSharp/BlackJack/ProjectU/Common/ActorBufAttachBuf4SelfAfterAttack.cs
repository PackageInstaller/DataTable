using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfAfterAttack : ActorBufAttachBuf4Self
{
	public ActorBufAttachBuf4SelfAfterAttack(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GlC()
	{
		if (m_confInfo.FuncParams.Count > 2 && m_confInfo.FuncParams.get_Item(2) == 1)
		{
			ActorSkillBase currentContextSkill = m_owner._0024ghC().CurrentContextSkill;
			if (currentContextSkill != null && currentContextSkill._0024YCA())
			{
				return false;
			}
		}
		return base._0024GlC();
	}
}
