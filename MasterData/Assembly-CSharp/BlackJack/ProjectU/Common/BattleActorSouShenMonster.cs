using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorSouShenMonster(ConfigDataCharacterInfo _1) : BattleActorSouShenCharacterBase(_1)
{
	private ConfigDataSouShenMonsterCardInfo _0024OP;

	private int _0024pP = -1;

	protected override void _0024OPC()
	{
		if (m_instanceCardInfo != null)
		{
			_0024OP = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(m_instanceCardInfo._0024MLA());
			if (_0024OP != null)
			{
				_0024pP = _0024OP.LifeTurn;
				_0024whA();
			}
		}
	}

	protected override bool _0024pPC()
	{
		if (_0024OP.CanFirstTurnAction > 0)
		{
			return true;
		}
		return base._0024pPC();
	}

	protected override IBattleActorCompAction _0024meC()
	{
		return new BattleActorCompAction4SouShenMonster(this);
	}

	public void _0024WhA()
	{
		if (_0024pP > 0)
		{
			if (_0024pP > 0)
			{
				_0024pP--;
			}
			if (_0024pP <= 0)
			{
				_0024SEC();
				m_actorEnv._0024oab(this, false);
			}
		}
	}
}
