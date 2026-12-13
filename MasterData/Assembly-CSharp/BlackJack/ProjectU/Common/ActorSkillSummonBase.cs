using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorSkillSummonBase(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillNonNormalAttackBase(_1, _1)
{
	protected BattleGrid m_summonDestGrid;

	private List<BattleActorChar> _0024Ip = new List<BattleActorChar>();

	protected override void _0024WoC()
	{
		if (this is ActorSkillSummonDuplicatedCharacter)
		{
			base._0024WoC();
		}
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		m_summonDestGrid = null;
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		if (!base._0024JoC(_1))
		{
			return false;
		}
		if (this is ActorSkillSummonDuplicatedCharacter)
		{
			return true;
		}
		return _0024NpC(_1);
	}

	protected virtual bool _0024NpC(BattleGrid _1, int _1 = 0)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_0024opC(_1));
		MoveType moveType = configDataCharacterInfo.MoveType;
		if (!_1._0024FH(moveType))
		{
			return false;
		}
		if (configDataCharacterInfo.IsGiantism)
		{
			Grid2D grid2D = _1._0024dH();
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					if (i != 0 || j != 0)
					{
						Grid2D grid2D2 = new Grid2D(grid2D.X + i, grid2D.Y + j);
						BattleGrid battleGrid = m_env._0024JmC()._0024rad(grid2D2);
						if (battleGrid == null)
						{
							return false;
						}
						if (battleGrid._0024BH() == GridType.GridType_Invalid)
						{
							return false;
						}
					}
				}
			}
		}
		return true;
	}

	public override bool _0024FoC(out int _1, List<int> _1 = null)
	{
		if (!base._0024FoC(out _1, _1))
		{
			return false;
		}
		if (!m_env._0024JmC()._0024PAd(m_owner._0024KbC(), _0024ppC(), out _1))
		{
			return false;
		}
		switch (_0024lpC())
		{
		case 0:
		case 2:
			return true;
		case 1:
		{
			for (int num = _0024Ip.Count - 1; num >= 0; num--)
			{
				if (_0024Ip.get_Item(num) == null || (_0024Ip.get_Item(num)._0024QbC() && _0024Ip.get_Item(num)._0024sEC()))
				{
					_0024Ip.RemoveAt(num);
				}
			}
			if (_0024Ip.Count > 0)
			{
				_1 = 1033;
				return false;
			}
			break;
		}
		}
		return true;
	}

	protected override ActionProcessAttackBase _0024xOC()
	{
		if (_0024lpC() == 2)
		{
			for (int i = 0; i < _0024Ip.Count; i++)
			{
				if (_0024Ip.get_Item(i) != null && (!_0024Ip.get_Item(i)._0024QbC() || !_0024Ip.get_Item(i)._0024sEC()))
				{
					_0024Ip.get_Item(i)._0024SEC();
					_0024Ip.get_Item(i)._0024oab(_0024Ip.get_Item(i), true);
				}
			}
			_0024Ip.Clear();
		}
		return base._0024xOC();
	}

	protected BattleActorBase _0024jgA(BattleGrid _1, int _1 = 0, int _1 = 0, int _1 = 0)
	{
		Dictionary<PropertiesId, Fix64> _2 = null;
		PropertyUtil._0024rf(out _2, m_charOwner, _0024mpC(_1));
		int num = 0;
		num = ((_1 != 0) ? _1 : _0024opC(_1));
		int num2 = _0024MpC(_1);
		int num3 = 0;
		num3 = ((_1 == 0) ? ((num2 == (int)m_charOwner._0024kbC()) ? m_charOwner._0024JbC() : 0) : _1);
		int num4 = _0024OpC(_1);
		if (num4 == 0)
		{
			num4 = m_charOwner._0024fbC();
		}
		if (m_env._0024JmC()._0024bAd(num, num4, _0024LpC(_1), num2, num3, _1._0024dH().m_x, _1._0024dH().m_y, _2, out var _3, out var _, m_owner, _0024npC(_1)))
		{
			m_charOwner._0024nDC(_3 as BattleActorChar);
			_0024Ip.Add(_3 as BattleActorChar);
			return _3;
		}
		return null;
	}

	protected BattleActorBase _0024JgA(BattleGrid _1, CharInstanceInfo _1, int _1 = 0)
	{
		int num = 0;
		int num2 = _0024MpC();
		num = ((_1 == 0) ? ((num2 == (int)m_charOwner._0024kbC()) ? m_charOwner._0024JbC() : 0) : _1);
		if (m_env._0024JmC()._0024BAd(_1, _0024LpC(), num2, num, _1._0024dH().m_x, _1._0024dH().m_y, out var _2, out var _, m_owner, null, _0024npC()))
		{
			m_charOwner._0024nDC(_2 as BattleActorChar);
			_0024Ip.Add(_2 as BattleActorChar);
			return _2;
		}
		return null;
	}

	protected virtual int _0024opC(int _1 = 0)
	{
		return m_conf.FuncParams.get_Item(0);
	}

	protected virtual int _0024OpC(int _1 = 0)
	{
		return m_conf.FuncParams.get_Item(1);
	}

	protected virtual int _0024lpC(int _1 = 0)
	{
		return 0;
	}

	protected virtual int _0024LpC(int _1 = 0)
	{
		return 10000;
	}

	protected bool _0024kgA(int _1, out int _1)
	{
		if (m_conf.FuncParams.Count > _1)
		{
			if (m_conf.FuncParams.get_Item(_1) == 0)
			{
				_1 = m_owner.GetHpPercent();
				return true;
			}
			if (m_conf.FuncParams.get_Item(_1) > 0)
			{
				_1 = m_conf.FuncParams.get_Item(_1);
				return true;
			}
		}
		_1 = 10000;
		return false;
	}

	protected virtual int _0024mpC(int _1 = 0)
	{
		return 0;
	}

	protected virtual int _0024MpC(int _1 = 0)
	{
		return (int)m_owner._0024kbC();
	}

	protected virtual int _0024ppC()
	{
		return 1;
	}

	protected virtual bool _0024npC(int _1 = 0)
	{
		return false;
	}
}
