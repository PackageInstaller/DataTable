using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufTurnBackTime(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	private TurnBackTimeSkillInfoOld _0024pj = new TurnBackTimeSkillInfoOld();

	private int _0024Pj = -1;

	private BattleGrid _0024qj;

	protected override void _0024LFC()
	{
		IBattleActorCompOwner battleActorCompOwner = _0024al();
		battleActorCompOwner._0024tNC()._0024SYC().ActionInitiatorIsTurnBackTime = true;
		battleActorCompOwner._0024XNC()._0024yLC(_0024pj);
		if (_0024Pj <= 0)
		{
			_0024Pj = _0024al().GetCurrHp();
		}
		else if (_0024Pj > _0024al()._0024dBC())
		{
			_0024Pj = _0024al()._0024dBC();
		}
		int num = _0024Pj - _0024al().GetCurrHp();
		if (num > 0)
		{
			ActorBufTriggerHelper._0024eU(m_owner, m_owner, num);
		}
		else if (num < 0)
		{
			ActorBufTriggerHelper._0024DU(m_owner, -num, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, null, new DamageSourceInfo(DamageSourceType.Buff, _0024wK()));
		}
		if (_0024qj == _0024al()._0024WbC())
		{
			return;
		}
		BattleGrid destGrid = null;
		GridUtility._0024Df(battleActorCompOwner._0024tNC()._0024gYC(), _0024qj._0024dH(), 1, (BattleGrid battleGrid) =>
		{
			if (!_0024al()._0024NI(battleGrid))
			{
				return false;
			}
			destGrid = battleGrid;
			return true;
		});
		if (destGrid != null)
		{
			BattlePassiveMoveHelper._0024Zcb(battleActorCompOwner._0024tNC(), _0024al(), destGrid, false, true);
		}
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		((IBattleActorCompOwner)_0024al())._0024XNC()._0024XLC(_0024pj);
		_0024Pj = _0024al().GetCurrHp();
		_0024qj = _0024al()._0024XbC();
	}

	public void _0024lU(int _1)
	{
		if (!_0024pj.m_skillsUsed.Contains(_1))
		{
			_0024pj.m_skillsUsed.Add(_1);
		}
	}
}
