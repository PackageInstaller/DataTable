using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalWithOtherCharacterV2(ConfigDataSkillInfo p1, ISkillEnv p2) : ActorSkillNonNormalWithOtherCharacter(p1, p2)
{
	private Grid2D _0024Fp = Grid2D.Null;

	private readonly Dictionary<BattleActorChar, Grid2D> _0024gp = new Dictionary<BattleActorChar, Grid2D>();

	private bool _0024a
	{
		get
		{
			if (m_conf.PositiveMove == PositveMoveType.PositveMoveType_TeleportToFar)
			{
				return _0024uCA();
			}
			return false;
		}
	}

	public override Dictionary<BattleActorChar, BattleGrid> _0024dUC(BattleGrid p1)
	{
		if (PreferMode != 0)
		{
			return base._0024dUC(p1);
		}
		if (p1 == null || m_owner._0024iGC() || m_charOwner._0024kkC())
		{
			return new Dictionary<BattleActorChar, BattleGrid>();
		}
		BattleGrid battleGrid = _0024XFA(p1);
		if (battleGrid == null)
		{
			return new Dictionary<BattleActorChar, BattleGrid>();
		}
		Grid2D grid2D = Grid2D._0024KFb(p1._0024DH(), m_owner._0024GGC());
		grid2D = new Grid2D(Math.Sign(grid2D.X), Math.Sign(grid2D.Y));
		List<BattleActorChar> list = (from battleActorChar in _0024agA(grid2D)
			where battleActorChar != null && battleActorChar != m_owner && !battleActorChar._0024iGC() && !battleActorChar._0024kkC() && battleActorChar._0024oGC() != null
			select battleActorChar).Distinct().ToList();
		if (battleGrid == m_owner._0024oGC() && !_0024a)
		{
			return list.ToDictionary((BattleActorChar result) => result, (BattleActorChar battleActorChar) => battleActorChar._0024oGC());
		}
		Dictionary<BattleActorChar, Grid2D> p2 = list.ToDictionary((BattleActorChar result) => result, (BattleActorChar battleActorChar) => Grid2D._0024KFb(battleActorChar._0024GGC(), m_owner._0024GGC()));
		return _0024njB(list, p2, m_owner._0024GGC(), p1, battleGrid);
	}

	protected override void _0024tTC()
	{
		base._0024tTC();
		_0024Fp = m_owner._0024GGC();
		_0024gp.Clear();
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			_0024gp.set_Item(item, Grid2D._0024KFb(item._0024GGC(), _0024Fp));
		}
	}

	protected override void _0024DUC()
	{
		if (PreferMode != 0)
		{
			base._0024DUC();
		}
		else
		{
			if (Grid2D._0024hFb(m_owner._0024GGC(), _0024Fp) && !_0024a)
			{
				return;
			}
			List<BattleActorChar> list = new List<BattleActorChar>();
			foreach (BattleActorChar item in m_targetsPassiveMove)
			{
				if (item != m_owner && !item._0024iGC() && !item._0024kkC() && item._0024oGC() != null && _0024gp.ContainsKey(item) && !list.Contains(item))
				{
					list.Add(item);
				}
			}
			Dictionary<BattleActorChar, BattleGrid> p = _0024njB(list, _0024gp, _0024Fp, m_skillPipeSelectGrid);
			ActorSkillHelper._0024MFA(this, list, p, IsHideTarget);
		}
	}

	private Dictionary<BattleActorChar, BattleGrid> _0024njB(List<BattleActorChar> p1, IDictionary<BattleActorChar, Grid2D> p2, Grid2D p3, BattleGrid p4, BattleGrid p5 = null)
	{
		Grid2D p6 = p5?._0024DH() ?? m_owner._0024GGC();
		if (_0024a)
		{
			Grid2D grid2D = Grid2D._0024KFb(p4._0024DH(), p3);
			p6 = Grid2D._0024kFb(p3, new Grid2D(Math.Sign(grid2D.X) * _0024mCA(), Math.Sign(grid2D.Y) * _0024mCA()));
		}
		Dictionary<BattleActorChar, Grid2D> dictionary = new Dictionary<BattleActorChar, Grid2D>();
		foreach (BattleActorChar item in p1)
		{
			dictionary.set_Item(item, Grid2D._0024kFb(p6, p2.get_Item(item)));
		}
		return ActorSkillHelper._0024KFA(_0024wdA(), p1, dictionary, m_charOwner, p5);
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		_0024gp.Clear();
		_0024Fp = Grid2D.Null;
	}
}
