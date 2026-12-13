using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.BattlePower;

public class CommonActorCompBattlePower : CommonActorCompBase, ICommonActorCompBattlePower, ICommonActorBattlePower, ICommonActorComp
{
	private IActorCompPropertiesCalc _0024yTb;

	private ICommonActorCompSkill _0024YTb;

	private ICommonActorCompWeapon _0024zTb;

	private ICommonActorCompEquip _0024ZTb;

	private ICommonActorCompBasic _0024aub;

	private ICommonActorCompDivineWeapon _0024Aub;

	private readonly ICommonActorBattlePowerDataContainer _0024bub;

	[CompilerGenerated]
	private Action<int> _0024Bub;

	public event Action<int> EventOnBattlePowerChanged
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Bub;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Bub, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Bub;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Bub, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public CommonActorCompBattlePower(ICommonActorCompOwner _1, ICommonActorBattlePowerDataContainer _1)
		: base(_1)
	{
		_0024bub = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024yTb = m_owner._0024QGd();
		_0024YTb = m_owner._0024TGd();
		_0024zTb = m_owner._0024sGd();
		_0024ZTb = m_owner._0024RGd();
		_0024aub = m_owner._0024SGd();
		_0024Aub = m_owner._0024gfC();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024aub._0024xMC(() =>
		{
			int num = _0024bxc();
			if (_0024bub._0024CRC() != num)
			{
				_0024bub._0024dRC(num);
				if (_0024Bub != null)
				{
					_0024Bub(_0024aub._0024MIC());
				}
			}
		});
		_0024aub._0024yMC(() =>
		{
			int num = _0024bxc();
			if (_0024bub._0024CRC() != num)
			{
				_0024bub._0024dRC(num);
				if (_0024Bub != null)
				{
					_0024Bub(_0024aub._0024MIC());
				}
			}
		});
		m_owner._0024TGd()._0024ZoC(delegate
		{
			_0024Axc();
		});
		m_owner._0024TGd()._0024aOC(delegate
		{
			_0024Axc();
		});
		m_owner._0024TGd()._0024AOC(delegate
		{
			_0024Axc();
		});
		m_owner._0024TGd()._0024bOC(delegate
		{
			_0024Axc();
		});
		m_owner._0024sGd()._0024cNC(() =>
		{
			int num = _0024bxc();
			if (_0024bub._0024CRC() != num)
			{
				_0024bub._0024dRC(num);
				if (_0024Bub != null)
				{
					_0024Bub(_0024aub._0024MIC());
				}
			}
		});
		_0024ZTb._0024VnC(() =>
		{
			int num = _0024bxc();
			if (_0024bub._0024CRC() != num)
			{
				_0024bub._0024dRC(num);
				if (_0024Bub != null)
				{
					_0024Bub(_0024aub._0024MIC());
				}
			}
		});
		_0024ZTb._0024wnC(delegate
		{
			_0024Axc();
		});
		_0024ZTb._0024WnC(delegate
		{
			_0024Axc();
		});
		m_owner._0024DfC()._0024INC(delegate
		{
			_0024Axc();
		});
		m_owner._0024DfC()._0024jNC(delegate
		{
			_0024Axc();
		});
		m_owner._0024DfC()._0024JNC(delegate
		{
			_0024Axc();
		});
		m_owner._0024ffC()._0024goC(() =>
		{
			int num = _0024bxc();
			if (_0024bub._0024CRC() != num)
			{
				_0024bub._0024dRC(num);
				if (_0024Bub != null)
				{
					_0024Bub(_0024aub._0024MIC());
				}
			}
		});
		m_owner._0024EfC()._0024SoC(() =>
		{
			int num = _0024bxc();
			if (_0024bub._0024CRC() != num)
			{
				_0024bub._0024dRC(num);
				if (_0024Bub != null)
				{
					_0024Bub(_0024aub._0024MIC());
				}
			}
		});
		m_owner._0024EfC()._0024toC(() =>
		{
			int num = _0024bxc();
			if (_0024bub._0024CRC() != num)
			{
				_0024bub._0024dRC(num);
				if (_0024Bub != null)
				{
					_0024Bub(_0024aub._0024MIC());
				}
			}
		});
		_0024Aub._0024DoC(() =>
		{
			int num = _0024bxc();
			if (_0024bub._0024CRC() != num)
			{
				_0024bub._0024dRC(num);
				if (_0024Bub != null)
				{
					_0024Bub(_0024aub._0024MIC());
				}
			}
		});
		_0024Aub._0024eoC(() =>
		{
			int num = _0024bxc();
			if (_0024bub._0024CRC() != num)
			{
				_0024bub._0024dRC(num);
				if (_0024Bub != null)
				{
					_0024Bub(_0024aub._0024MIC());
				}
			}
		});
		m_owner._0024ofC()._0024FOC(() =>
		{
			int num = _0024bxc();
			if (_0024bub._0024CRC() != num)
			{
				_0024bub._0024dRC(num);
				if (_0024Bub != null)
				{
					_0024Bub(_0024aub._0024MIC());
				}
			}
		});
		return true;
	}

	public void _0024bnE()
	{
		int num = _0024bxc();
		_0024bub._0024dRC(num);
	}

	private void _0024Axc()
	{
		int num = _0024bxc();
		if (_0024bub._0024CRC() != num)
		{
			_0024bub._0024dRC(num);
			if (_0024Bub != null)
			{
				_0024Bub(_0024aub._0024MIC());
			}
		}
	}

	public int _0024dJC()
	{
		return _0024bub._0024CRC();
	}

	public void _0024DJC()
	{
		_0024bxc(_1: true);
	}

	private int _0024bxc(bool _1 = false)
	{
		int num = 1;
		int num2 = 2;
		Fix64 zero = Fix64.Zero;
		Fix64 zero2 = Fix64.Zero;
		_1 = false;
		if (_1)
		{
			DebugUtility._0024qdb("CalcBattlePower begin, char:{0}", m_owner._0024SGd()._0024zMC().ID);
		}
		foreach (KeyValuePair<int, ConfigDataBattlePowerCoefficientInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBattlePowerCoefficientInfo())
		{
			if (item.Value.Divide == 0)
			{
				continue;
			}
			Fix64 fix = _0024yTb._0024qFC(item.Value.Property);
			Fix64 fix2 = new Fix64(item.Value.Plus);
			Fix64 fix3 = new Fix64(item.Value.Multiply);
			Fix64 fix4 = new Fix64(item.Value.Divide);
			Fix64 fix5 = (fix + fix2) * fix3 / fix4;
			if (item.Value.Type == num)
			{
				zero += fix5;
				if (_1)
				{
					DebugUtility._0024qdb("id:{0}, value:{1}, power:{2}, white:{3}", item.Value.Property, fix, fix5, zero);
				}
			}
			else if (item.Value.Type == num2)
			{
				zero2 += fix5;
				if (_1)
				{
					DebugUtility._0024qdb("id:{0}, value:{1}, power:{2}, green:{3}", item.Value.Property, fix, fix5, zero2);
				}
			}
		}
		int num3 = _0024zTb._0024ZnC();
		int num4 = _0024Bxc();
		int num5 = _0024ZTb._0024TnC();
		int num6 = _0024Aub._0024doC();
		zero2 += new Fix64(num3 + num4 + num5 + num6) / new Fix64(10000);
		if (_1)
		{
			DebugUtility._0024qdb("weapon:{0}, skill:{1}, equip:{2}, divineWeapon:{3}, final green:{4}", num3, num4, num5, num6, zero2);
		}
		int num7 = (int)(long)(zero * (Fix64.One + zero2));
		Fix64 fix6 = Fix64.Zero;
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = _0024aub._0024zMC();
		if (configDataCharacterBaseInfo != null)
		{
			fix6 = new Fix64(configDataCharacterBaseInfo.BattlePowerRatio) / new Fix64(1000);
		}
		int num8 = (int)(long)(new Fix64(num7) * fix6);
		if (_1)
		{
			DebugUtility._0024qdb("originBattlePower:{0}, battlePowerRatio:{1}, result:{2}", num7, fix6, num8);
			DebugUtility._0024qdb("CalcBattlePower end, char:{0}", m_owner._0024SGd()._0024zMC().ID);
		}
		return num8;
	}

	private int _0024Bxc()
	{
		int num = 0;
		int num2 = _0024aub._0024MIC();
		foreach (int item in _0024YTb._0024khC())
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item);
			if (configDataSkillInfo == null)
			{
				DebugUtility._0024rdb("charId:{0}已装备主动技能id:{1}在主动技能表中找不到", num2, item);
			}
			else
			{
				num += configDataSkillInfo.BattlePower;
			}
		}
		foreach (int item2 in _0024YTb._0024NhC())
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item2);
			if (configDataPassiveSkillInfo == null)
			{
				DebugUtility._0024rdb("charId:{0}已装备被动技能id:{1}在被动技能表中找不到", num2, item2);
			}
			else
			{
				num += configDataPassiveSkillInfo.BattlePower;
			}
		}
		int num3 = _0024aub._0024vMC();
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(num3);
		if (configDataPassiveSkillInfo2 != null)
		{
			num += configDataPassiveSkillInfo2.BattlePower;
		}
		return num;
	}
}
