using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorSkillSummonBase(ConfigDataSkillInfo p1, ISkillEnv p2) : ActorSkillNonNormalAttackBase(p1, p2)
{
	protected BattleGrid m_summonDestGrid;

	private List<BattleActorChar> _0024np = new List<BattleActorChar>();

	protected override void _0024tTC()
	{
		if (this is ActorSkillSummonDuplicatedCharacter)
		{
			base._0024tTC();
		}
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		m_summonDestGrid = null;
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		if (!base._0024fTC(p1))
		{
			return false;
		}
		if (this is ActorSkillSummonDuplicatedCharacter)
		{
			return true;
		}
		return _0024KUC(p1);
	}

	protected virtual bool _0024KUC(BattleGrid p1, int p2 = 0)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_0024lUC(p2));
		MoveType moveType = configDataCharacterInfo.MoveType;
		if (!p1._0024gH(moveType))
		{
			return false;
		}
		if (configDataCharacterInfo.IsGiantism)
		{
			Grid2D grid2D = p1._0024DH();
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					if (i != 0 || j != 0)
					{
						Grid2D p3 = new Grid2D(grid2D.X + i, grid2D.Y + j);
						BattleGrid battleGrid = m_env._0024ERC()._0024vFd(p3);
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

	public override bool _0024bTC(out int p1, List<int> p2 = null)
	{
		if (!base._0024bTC(out p1, p2))
		{
			return false;
		}
		if (!m_env._0024ERC()._0024Tgd(m_owner._0024cGC(), _0024mUC(), out p1))
		{
			return false;
		}
		switch (_0024iUC())
		{
		case 0:
		case 2:
			return true;
		case 1:
		{
			for (int num = _0024np.Count - 1; num >= 0; num--)
			{
				if (_0024np.get_Item(num) == null || (_0024np.get_Item(num)._0024iGC() && _0024np.get_Item(num)._0024kkC()))
				{
					_0024np.RemoveAt(num);
				}
			}
			if (_0024np.Count > 0)
			{
				p1 = 1033;
				return false;
			}
			break;
		}
		}
		return true;
	}

	protected override ActionProcessAttackBase _0024TuC()
	{
		if (_0024iUC() == 2)
		{
			for (int i = 0; i < _0024np.Count; i++)
			{
				if (_0024np.get_Item(i) != null && (!_0024np.get_Item(i)._0024iGC() || !_0024np.get_Item(i)._0024kkC()))
				{
					_0024np.get_Item(i)._0024KkC();
					_0024np.get_Item(i)._0024uAb(_0024np.get_Item(i), p3: true);
				}
			}
			_0024np.Clear();
		}
		return base._0024TuC();
	}

	protected BattleActorBase _0024UgA(BattleGrid p1, int p2 = 0, int p3 = 0, int p4 = 0)
	{
		Dictionary<PropertiesId, Fix64> p5 = null;
		PropertyUtil._0024Rf(out p5, m_charOwner, _0024jUC(p4));
		int num = 0;
		num = ((p2 != 0) ? p2 : _0024lUC(p4));
		int num2 = _0024JUC(p4);
		int num3 = 0;
		num3 = ((p3 == 0) ? ((num2 == (int)m_charOwner._0024BGC()) ? m_charOwner._0024bGC() : 0) : p3);
		int num4 = _0024LUC(p4);
		if (num4 == 0)
		{
			num4 = m_charOwner._0024WgC();
		}
		if (m_env._0024ERC()._0024fgd(num, num4, _0024IUC(p4), num2, num3, p1._0024DH().m_x, p1._0024DH().m_y, p5, out var p6, out var _, m_owner, _0024kUC(p4)))
		{
			m_charOwner._0024EjC(p6 as BattleActorChar);
			_0024np.Add(p6 as BattleActorChar);
			return p6;
		}
		return null;
	}

	protected BattleActorBase _0024vgA(BattleGrid p1, CharInstanceInfo p2, int p3 = 0)
	{
		int num = 0;
		int num2 = _0024JUC();
		num = ((p3 == 0) ? ((num2 == (int)m_charOwner._0024BGC()) ? m_charOwner._0024bGC() : 0) : p3);
		if (m_env._0024ERC()._0024Fgd(p2, _0024IUC(), num2, num, p1._0024DH().m_x, p1._0024DH().m_y, out var p4, out var _, m_owner, null, _0024kUC()))
		{
			m_charOwner._0024EjC(p4 as BattleActorChar);
			_0024np.Add(p4 as BattleActorChar);
			return p4;
		}
		return null;
	}

	protected virtual int _0024lUC(int p1 = 0)
	{
		return m_conf.FuncParams.get_Item(0);
	}

	protected virtual int _0024LUC(int p1 = 0)
	{
		return m_conf.FuncParams.get_Item(1);
	}

	protected virtual int _0024iUC(int p1 = 0)
	{
		return 0;
	}

	protected virtual int _0024IUC(int p1 = 0)
	{
		return 10000;
	}

	protected bool _0024VgA(int p1, out int p2)
	{
		if (m_conf.FuncParams.Count > p1)
		{
			if (m_conf.FuncParams.get_Item(p1) == 0)
			{
				p2 = m_owner.GetHpPercent();
				return true;
			}
			if (m_conf.FuncParams.get_Item(p1) > 0)
			{
				p2 = m_conf.FuncParams.get_Item(p1);
				return true;
			}
		}
		p2 = 10000;
		return false;
	}

	protected virtual int _0024jUC(int p1 = 0)
	{
		return 0;
	}

	protected virtual int _0024JUC(int p1 = 0)
	{
		return (int)m_owner._0024BGC();
	}

	protected virtual int _0024mUC()
	{
		return 1;
	}

	protected virtual bool _0024kUC(int p1 = 0)
	{
		return false;
	}
}
