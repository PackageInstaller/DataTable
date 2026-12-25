using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfOnOtherDeadAndKillByMe : ActorBufAttachBuf4Self
{
	public ActorBufAttachBuf4SelfOnOtherDeadAndKillByMe(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024NlC(params object[] p1)
	{
		if (!(p1[0] is BattleActorChar battleActorChar) || battleActorChar == m_owner)
		{
			return false;
		}
		if (((IBattleActorCompOwner)battleActorChar)._0024PtC()._0024qPC() == m_owner)
		{
			return true;
		}
		if (((IBattleActorCompOwner)battleActorChar)._0024PtC()._0024rPC() == m_owner)
		{
			return true;
		}
		return false;
	}

	protected override int _0024llC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024LlC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
