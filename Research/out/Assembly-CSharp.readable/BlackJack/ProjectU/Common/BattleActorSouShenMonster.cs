using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorSouShenMonster(ConfigDataCharacterInfo p1) : BattleActorSouShenCharacterBase(p1)
{
	private ConfigDataSouShenMonsterCardInfo _0024tP;

	private int _0024TP = -1;

	protected override void _0024MvC()
	{
		if (m_instanceCardInfo != null)
		{
			_0024tP = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(m_instanceCardInfo._0024hmA());
			if (_0024tP != null)
			{
				_0024TP = _0024tP.LifeTurn;
				_0024HHA();
			}
		}
	}

	protected override bool _0024nvC()
	{
		if (_0024tP.CanFirstTurnAction > 0)
		{
			return true;
		}
		return base._0024nvC();
	}

	protected override IBattleActorCompAction _0024DJC()
	{
		return new BattleActorCompAction4SouShenMonster(this);
	}

	public void _0024iHA()
	{
		if (_0024TP > 0)
		{
			if (_0024TP > 0)
			{
				_0024TP--;
			}
			if (_0024TP <= 0)
			{
				_0024KkC();
				m_actorEnv._0024uAb(this, p3: false);
			}
		}
	}
}
