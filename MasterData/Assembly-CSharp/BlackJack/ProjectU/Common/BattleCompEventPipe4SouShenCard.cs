namespace BlackJack.ProjectU.Common;

public class BattleCompEventPipe4SouShenCard : BattleCompEventPipe
{
	public BattleCompEventPipe4SouShenCard(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		if (m_owner._0024BYC() is BattleCompPlayerEnv4SouShenCard item)
		{
			m_processorList.Add(item);
		}
		return true;
	}
}
