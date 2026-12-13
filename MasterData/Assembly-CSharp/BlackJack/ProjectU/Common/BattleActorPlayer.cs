using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorPlayer : BattleActorChar
{
	private bool _0024Ig;

	public BattleActorPlayer(ConfigDataCharacterInfo _1)
		: base(_1)
	{
	}

	public override void _0024LaC()
	{
		base._0024LaC();
		_0024MaC();
	}

	protected override IBattleActorCompBasicCtx _0024SaC()
	{
		return new BattleActorCompBasicCtx(this, m_sourceType, BattleActorType.Player, m_actorId);
	}

	protected override IBattleActorCompAI _0024XaC(string _1)
	{
		return new BattleActorCompAI4Player(this, _1);
	}

	protected override IBattleActorCompFaBaoEquip _0024MeC()
	{
		if (m_sourceType == BattleActorSourceType.Formation)
		{
			return new BattleActorCompFaBaoEquip(this);
		}
		return new BattleActorCompFaBaoEquipFake(this);
	}

	public override void _0024HeC()
	{
	}

	public override bool _0024KfC()
	{
		return _0024UI();
	}

	public override IEnumerable<BattleGrid> _0024lfC(Grid2D? _1 = null)
	{
		if (!_0024KfC())
		{
			return EnumerableEmptyRefs.EmptyGrids;
		}
		if (_0024kbC()._0024GyA())
		{
			return m_compMoveable._0024zKC(_1);
		}
		return m_compBufContainer._0024SLC();
	}

	public override bool _0024hFC(FightCmdType _1, out int _1)
	{
		switch (_1)
		{
		case FightCmdType.Wait:
		case FightCmdType.CastSkill:
			_1 = 0;
			return true;
		case FightCmdType.CastFaBaoSkill:
			_1 = 1090;
			return false;
		default:
			_1 = 1110;
			return false;
		}
	}

	public bool _0024Nj()
	{
		return _0024Ig;
	}

	public void _0024oj(bool _1)
	{
		_0024Ig = _1;
	}

	public void _0024Oj(IEnumerable<BattleActorFaBao> _1)
	{
		int num = m_actorEnv._0024qPC(ControllerId.ControllerId_AttackPlayer0);
		if (num != 0)
		{
			m_compFaBaoEquip._0024okC(num, _1);
			_0024vAC();
		}
	}
}
