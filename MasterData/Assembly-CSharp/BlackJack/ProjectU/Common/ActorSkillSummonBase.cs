using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorSkillSummonBase(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillNonNormalAttackBase(_1, _1)
{
	protected BattleGrid m_summonDestGrid;

	private List<BattleActorChar> _0024dp = new List<BattleActorChar>();

	protected override void _0024tSC()
	{
		if (this is ActorSkillSummonDuplicatedCharacter)
		{
			base._0024tSC();
		}
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		m_summonDestGrid = null;
	}

	protected override bool _0024GSC(BattleGrid _1)
	{
		if (!base._0024GSC(_1))
		{
			return false;
		}
		if (this is ActorSkillSummonDuplicatedCharacter)
		{
			return true;
		}
		return _0024kTC(_1);
	}

	protected virtual bool _0024kTC(BattleGrid _1, int _1 = 0)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_0024KTC(_1));
		MoveType moveType = configDataCharacterInfo.MoveType;
		if (!_1._0024gH(moveType))
		{
			return false;
		}
		if (configDataCharacterInfo.IsGiantism)
		{
			Grid2D grid2D = _1._0024DH();
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					if (i != 0 || j != 0)
					{
						Grid2D grid2D2 = new Grid2D(grid2D.X + i, grid2D.Y + j);
						BattleGrid battleGrid = m_env._0024gQC()._0024tEd(grid2D2);
						if (battleGrid == null)
						{
							return false;
						}
						if (battleGrid._0024cH() == GridType.GridType_Invalid)
						{
							return false;
						}
					}
				}
			}
		}
		return true;
	}

	public override bool _0024CSC(out int _1, List<int> _1 = null)
	{
		if (!base._0024CSC(out _1, _1))
		{
			return false;
		}
		if (!m_env._0024gQC()._0024Rfd(m_owner._0024GFC(), _0024LTC(), out _1))
		{
			return false;
		}
		switch (_0024HTC())
		{
		case 0:
		case 2:
			return true;
		case 1:
		{
			for (int num = _0024dp.Count - 1; num >= 0; num--)
			{
				if (_0024dp.get_Item(num) == null || (_0024dp.get_Item(num)._0024MFC() && _0024dp.get_Item(num)._0024ojC()))
				{
					_0024dp.RemoveAt(num);
				}
			}
			if (_0024dp.Count > 0)
			{
				_1 = 1033;
				return false;
			}
			break;
		}
		}
		return true;
	}

	protected override ActionProcessAttackBase _0024TtC()
	{
		if (_0024HTC() == 2)
		{
			for (int i = 0; i < _0024dp.Count; i++)
			{
				if (_0024dp.get_Item(i) != null && (!_0024dp.get_Item(i)._0024MFC() || !_0024dp.get_Item(i)._0024ojC()))
				{
					_0024dp.get_Item(i)._0024OjC();
					_0024dp.get_Item(i)._0024Pab(_0024dp.get_Item(i), true);
				}
			}
			_0024dp.Clear();
		}
		return base._0024TtC();
	}

	protected BattleActorBase _0024ggA(BattleGrid _1, int _1 = 0, int _1 = 0, int _1 = 0)
	{
		Dictionary<PropertiesId, Fix64> _2 = null;
		PropertyUtil._0024Rf(out _2, m_charOwner, _0024ITC(_1));
		int num = 0;
		num = ((_1 != 0) ? _1 : _0024KTC(_1));
		int num2 = _0024jTC(_1);
		int num3 = 0;
		num3 = ((_1 == 0) ? ((num2 == (int)m_charOwner._0024gFC()) ? m_charOwner._0024FFC() : 0) : _1);
		int num4 = _0024lTC(_1);
		if (num4 == 0)
		{
			num4 = m_charOwner._0024bFC();
		}
		if (m_env._0024gQC()._0024dfd(num, num4, _0024iTC(_1), num2, num3, _1._0024DH().m_x, _1._0024DH().m_y, _2, out var _3, out var _, m_owner, _0024JTC(_1)))
		{
			m_charOwner._0024IiC(_3 as BattleActorChar);
			_0024dp.Add(_3 as BattleActorChar);
			return _3;
		}
		return null;
	}

	protected BattleActorBase _0024GgA(BattleGrid _1, CharInstanceInfo _1, int _1 = 0)
	{
		int num = 0;
		int num2 = _0024jTC();
		num = ((_1 == 0) ? ((num2 == (int)m_charOwner._0024gFC()) ? m_charOwner._0024FFC() : 0) : _1);
		if (m_env._0024gQC()._0024Dfd(_1, _0024iTC(), num2, num, _1._0024DH().m_x, _1._0024DH().m_y, out var _2, out var _, m_owner, null, _0024JTC()))
		{
			m_charOwner._0024IiC(_2 as BattleActorChar);
			_0024dp.Add(_2 as BattleActorChar);
			return _2;
		}
		return null;
	}

	protected virtual int _0024KTC(int _1 = 0)
	{
		return m_conf.FuncParams.get_Item(0);
	}

	protected virtual int _0024lTC(int _1 = 0)
	{
		return m_conf.FuncParams.get_Item(1);
	}

	protected virtual int _0024HTC(int _1 = 0)
	{
		return 0;
	}

	protected virtual int _0024iTC(int _1 = 0)
	{
		return 10000;
	}

	protected bool _0024hgA(int _1, out int _1)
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

	protected virtual int _0024ITC(int _1 = 0)
	{
		return 0;
	}

	protected virtual int _0024jTC(int _1 = 0)
	{
		return (int)m_owner._0024gFC();
	}

	protected virtual int _0024LTC()
	{
		return 1;
	}

	protected virtual bool _0024JTC(int _1 = 0)
	{
		return false;
	}
}
