using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorSouShenMonster(ConfigDataCharacterInfo _1) : BattleActorSouShenCharacterBase(_1)
{
	private ConfigDataSouShenMonsterCardInfo _0024jP;

	private int _0024JP = -1;

	protected override void _0024muC()
	{
		if (m_instanceCardInfo != null)
		{
			_0024jP = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(m_instanceCardInfo._0024rLA());
			if (_0024jP != null)
			{
				_0024JP = _0024jP.LifeTurn;
				_0024thA();
			}
		}
	}

	protected override bool _0024MuC()
	{
		if (_0024jP.CanFirstTurnAction > 0)
		{
			return true;
		}
		return base._0024MuC();
	}

	protected override IBattleActorCompAction _0024HIC()
	{
		return new BattleActorCompAction4SouShenMonster(this);
	}

	public void _0024ThA()
	{
		if (_0024JP > 0)
		{
			if (_0024JP > 0)
			{
				_0024JP--;
			}
			if (_0024JP <= 0)
			{
				_0024OjC();
				m_actorEnv._0024Pab(this, false);
			}
		}
	}
}
