using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfAfterAttack : ActorBufAttachBuf4Self
{
	public ActorBufAttachBuf4SelfAfterAttack(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024MFC()
	{
		if (m_confInfo.FuncParams.Count > 2 && m_confInfo.FuncParams.get_Item(2) == 1)
		{
			ActorSkillBase currentContextSkill = m_owner._0024OBC().CurrentContextSkill;
			if (currentContextSkill != null && currentContextSkill._0024wCA())
			{
				return false;
			}
		}
		return base._0024MFC();
	}
}
