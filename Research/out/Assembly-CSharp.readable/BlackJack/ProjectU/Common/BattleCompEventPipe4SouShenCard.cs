namespace BlackJack.ProjectU.Common;

public class BattleCompEventPipe4SouShenCard : BattleCompEventPipe
{
	public BattleCompEventPipe4SouShenCard(IBattleCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		if (m_owner._0024Fed() is BattleCompPlayerEnv4SouShenCard item)
		{
			m_processorList.Add(item);
		}
		return true;
	}
}
