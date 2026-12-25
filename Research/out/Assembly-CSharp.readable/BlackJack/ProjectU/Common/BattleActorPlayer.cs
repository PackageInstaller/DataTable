using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorPlayer : BattleActorChar
{
	private bool _0024Ig;

	public BattleActorPlayer(ConfigDataCharacterInfo p1)
		: base(p1)
	{
	}

	public override void _0024CFC()
	{
		base._0024CFC();
		_0024DFC();
	}

	protected override IBattleActorCompBasicCtx _0024JFC()
	{
		return new BattleActorCompBasicCtx(this, m_sourceType, BattleActorType.Player, m_actorId);
	}

	protected override IBattleActorCompAI _0024OFC(string p1)
	{
		return new BattleActorCompAI4Player(this, p1);
	}

	protected override IBattleActorCompFaBaoEquip _0024eJC()
	{
		if (m_sourceType == BattleActorSourceType.Formation)
		{
			return new BattleActorCompFaBaoEquip(this);
		}
		return new BattleActorCompFaBaoEquipFake(this);
	}

	public override void _0024zjC()
	{
	}

	public override bool _0024EKC()
	{
		return _0024UI();
	}

	public override IEnumerable<BattleGrid> _0024fKC(Grid2D? p1 = null)
	{
		if (!_0024EKC())
		{
			return EnumerableEmptyRefs.EmptyGrids;
		}
		if (_0024BGC()._0024cYA())
		{
			return m_compMoveable._0024uqC(p1);
		}
		return m_compBufContainer._0024NrC();
	}

	public override bool _0024blC(FightCmdType p1, out int p2)
	{
		switch (p1)
		{
		case FightCmdType.Wait:
		case FightCmdType.CastSkill:
			p2 = 0;
			return true;
		case FightCmdType.CastFaBaoSkill:
			p2 = 1090;
			return false;
		default:
			p2 = 1110;
			return false;
		}
	}

	public bool _0024Nj()
	{
		return _0024Ig;
	}

	public void _0024oj(bool p1)
	{
		_0024Ig = p1;
	}

	public void _0024Oj(IEnumerable<BattleActorFaBao> p1)
	{
		int num = m_actorEnv._0024ovC(ControllerId.ControllerId_AttackPlayer0);
		if (num != 0)
		{
			m_compFaBaoEquip._0024jPC(num, p1);
			_0024MgC();
		}
	}
}
