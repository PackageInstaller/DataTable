using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorSkillNonNormalWithOtherCharacterBase(ConfigDataSkillInfo p1, ISkillEnv p2) : ActorSkillNonNormalAttackBase(p1, p2)
{
	protected readonly List<BattleActorChar> m_targetsPassiveMove = new List<BattleActorChar>();

	protected override void _0024QTC()
	{
		base._0024QTC();
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			m_processSkillHead.m_targetActorIdsPositiveMove.Add(item._0024wgC());
		}
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		if (!base._0024fTC(p1))
		{
			return false;
		}
		if (m_conf.PositiveMove == PositveMoveType.PositveMoveType_TeleportToSelectGrid && !p1._0024FH((BattleActorChar)m_owner))
		{
			return false;
		}
		return true;
	}

	public override bool _0024bTC(out int p1, List<int> p2 = null)
	{
		if (!base._0024bTC(out p1, p2))
		{
			return false;
		}
		if (m_conf.PositiveMove == PositveMoveType.PositveMoveType_None)
		{
			return true;
		}
		return !m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportPostive);
	}

	protected override void _0024wTC(bool p1)
	{
		ActorSkillHelper._0024iFA(this, m_targetsPassiveMove, p1);
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		m_targetsPassiveMove.Clear();
	}

	public override Dictionary<BattleActorChar, BattleGrid> _0024LTC(BattleGrid p1)
	{
		Dictionary<BattleActorChar, BattleGrid> dictionary = _0024dUC(p1);
		BattleGrid battleGrid = _0024XFA(p1);
		if (battleGrid != null && m_conf.PositiveMove != PositveMoveType.PositveMoveType_None)
		{
			dictionary.set_Item(m_charOwner, battleGrid);
		}
		return dictionary;
	}

	public abstract Dictionary<BattleActorChar, BattleGrid> _0024dUC(BattleGrid p1);

	protected BattleGrid _0024XFA(BattleGrid p1)
	{
		if (p1 == null || m_owner._0024iGC() || m_charOwner._0024kkC())
		{
			return null;
		}
		switch (m_conf.PositiveMove)
		{
		case PositveMoveType.PositveMoveType_None:
			return m_owner._0024oGC();
		case PositveMoveType.PositveMoveType_TeleportToSelectGrid:
			if (!p1._0024FH(m_charOwner))
			{
				return null;
			}
			return p1;
		case PositveMoveType.PositveMoveType_TeleportToFar:
		case PositveMoveType.PositveMoveType_TeleportToFarWithSelect:
		{
			if (!_0024uCA())
			{
				return m_owner._0024oGC();
			}
			List<BattleGrid> p2 = (from battleGridInfo4Attack in _0024gTC(p1)
				select battleGridInfo4Attack.m_battleGrid).ToList();
			List<BattleGrid> p3 = (from battleActorChar in base._0024muC(m_owner._0024oGC(), p1)
				where battleActorChar != null
				select battleActorChar._0024oGC()).ToList();
			bool flag = m_conf.PositiveMove == PositveMoveType.PositveMoveType_TeleportToFarWithSelect;
			return BattlePassiveMoveHelper._0024cDb(m_env._0024ERC(), m_charOwner, this, p1, p2, !flag && m_conf.PassiveMove != PassiveMoveType.PassiveMoveType_PushByVerticalDirectionVersion2, flag ? Grid2D._0024gFb(m_owner._0024GGC(), p1._0024DH()) : (-1), p3) ?? m_owner._0024oGC();
		}
		default:
			return null;
		}
	}
}
