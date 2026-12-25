using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufTurnBackTime(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4)
{
	private TurnBackTimeSkillInfoOld _0024Pj = new TurnBackTimeSkillInfoOld();

	private int _0024qj = -1;

	private BattleGrid _0024Qj;

	protected override void _0024FlC()
	{
		IBattleActorCompOwner battleActorCompOwner = _0024al();
		battleActorCompOwner._0024OtC()._0024Wed().ActionInitiatorIsTurnBackTime = true;
		battleActorCompOwner._0024ttC()._0024trC(_0024Pj);
		if (_0024qj <= 0)
		{
			_0024qj = _0024al().GetCurrHp();
		}
		else if (_0024qj > _0024al()._0024UGC())
		{
			_0024qj = _0024al()._0024UGC();
		}
		int num = _0024qj - _0024al().GetCurrHp();
		if (num > 0)
		{
			ActorBufTriggerHelper._0024fU(m_owner, m_owner, num);
		}
		else if (num < 0)
		{
			ActorBufTriggerHelper._0024EU(m_owner, -num, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, null, new DamageSourceInfo(DamageSourceType.Buff, _0024wK()));
		}
		if (_0024Qj == _0024al()._0024oGC())
		{
			return;
		}
		BattleGrid destGrid = null;
		GridUtility._0024ef(battleActorCompOwner._0024OtC()._0024ked(), _0024Qj._0024DH(), 1, (BattleGrid p1) =>
		{
			if (!_0024al()._0024NI(p1))
			{
				return false;
			}
			destGrid = p1;
			return true;
		});
		if (destGrid != null)
		{
			BattlePassiveMoveHelper._0024gdb(battleActorCompOwner._0024OtC(), _0024al(), destGrid, p4: false, p5: true);
		}
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		((IBattleActorCompOwner)_0024al())._0024ttC()._0024SrC(_0024Pj);
		_0024qj = _0024al().GetCurrHp();
		_0024Qj = _0024al()._0024pGC();
	}

	public void _0024mU(int p1)
	{
		if (!_0024Pj.m_skillsUsed.Contains(p1))
		{
			_0024Pj.m_skillsUsed.Add(p1);
		}
	}
}
