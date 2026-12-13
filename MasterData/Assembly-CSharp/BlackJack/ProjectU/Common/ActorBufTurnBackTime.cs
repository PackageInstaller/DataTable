using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufTurnBackTime(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	private TurnBackTimeSkillInfoOld _0024pj = new TurnBackTimeSkillInfoOld();

	private int _0024Pj = -1;

	private BattleGrid _0024qj;

	protected override void _0024ikC()
	{
		IBattleActorCompOwner battleActorCompOwner = _0024al();
		battleActorCompOwner._0024qsC()._0024Udd().ActionInitiatorIsTurnBackTime = true;
		battleActorCompOwner._0024UsC()._0024UqC(_0024pj);
		if (_0024Pj <= 0)
		{
			_0024Pj = _0024al().GetCurrHp();
		}
		else if (_0024Pj > _0024al()._0024zFC())
		{
			_0024Pj = _0024al()._0024zFC();
		}
		int num = _0024Pj - _0024al().GetCurrHp();
		if (num > 0)
		{
			ActorBufTriggerHelper._0024DU(m_owner, m_owner, num);
		}
		else if (num < 0)
		{
			ActorBufTriggerHelper._0024dU(m_owner, -num, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, null, new DamageSourceInfo(DamageSourceType.Buff, _0024wK()));
		}
		if (_0024qj == _0024al()._0024SFC())
		{
			return;
		}
		BattleGrid destGrid = null;
		GridUtility._0024ef(battleActorCompOwner._0024qsC()._0024idd(), _0024qj._0024DH(), 1, (BattleGrid battleGrid) =>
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
			BattlePassiveMoveHelper._0024bCb(battleActorCompOwner._0024qsC(), _0024al(), destGrid, false, true);
		}
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		((IBattleActorCompOwner)_0024al())._0024UsC()._0024uqC(_0024pj);
		_0024Pj = _0024al().GetCurrHp();
		_0024qj = _0024al()._0024TFC();
	}

	public void _0024KU(int _1)
	{
		if (!_0024pj.m_skillsUsed.Contains(_1))
		{
			_0024pj.m_skillsUsed.Add(_1);
		}
	}
}
