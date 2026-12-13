using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfOnOtherDeadAndKillByMe : ActorBufAttachBuf4Self
{
	public ActorBufAttachBuf4SelfOnOtherDeadAndKillByMe(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024TFC(params object[] _1)
	{
		if (!(_1[0] is BattleActorChar battleActorChar) || battleActorChar == m_owner)
		{
			return false;
		}
		if (((IBattleActorCompOwner)battleActorChar)._0024uNC()._0024vkC() == m_owner)
		{
			return true;
		}
		if (((IBattleActorCompOwner)battleActorChar)._0024uNC()._0024wkC() == m_owner)
		{
			return true;
		}
		return false;
	}

	protected override int _0024rFC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024RFC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
