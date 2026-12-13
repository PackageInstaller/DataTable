using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.BattlePower;

public class CommonActorCompBattlePower : CommonActorCompBase, ICommonActorCompBattlePower, ICommonActorBattlePower, ICommonActorComp
{
	private IActorCompPropertiesCalc _0024brb;

	private ICommonActorCompSkill _0024Brb;

	private ICommonActorCompWeapon _0024crb;

	private ICommonActorCompEquip _0024Crb;

	private ICommonActorCompBasic _0024drb;

	private ICommonActorCompDivineWeapon _0024Drb;

	private readonly ICommonActorBattlePowerDataContainer _0024erb;

	[CompilerGenerated]
	private Action<int> _0024Erb;

	public event Action<int> EventOnBattlePowerChanged
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Erb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Erb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Erb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Erb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public CommonActorCompBattlePower(ICommonActorCompOwner _1, ICommonActorBattlePowerDataContainer _1)
		: base(_1)
	{
		_0024erb = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024brb = m_owner._0024Ocd();
		_0024Brb = m_owner._0024Rcd();
		_0024crb = m_owner._0024qcd();
		_0024Crb = m_owner._0024Pcd();
		_0024drb = m_owner._0024Qcd();
		_0024Drb = m_owner._0024kAC();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024drb._0024AIC(() =>
		{
			int num = _0024fSc();
			if (_0024erb._0024FnC() != num)
			{
				_0024erb._0024gnC(num);
				if (_0024Erb != null)
				{
					_0024Erb(_0024drb._0024QeC());
				}
			}
		});
		_0024drb._0024BIC(() =>
		{
			int num = _0024fSc();
			if (_0024erb._0024FnC() != num)
			{
				_0024erb._0024gnC(num);
				if (_0024Erb != null)
				{
					_0024Erb(_0024drb._0024QeC());
				}
			}
		});
		m_owner._0024Rcd()._0024dkC(delegate
		{
			_0024ESc();
		});
		m_owner._0024Rcd()._0024DkC(delegate
		{
			_0024ESc();
		});
		m_owner._0024Rcd()._0024ekC(delegate
		{
			_0024ESc();
		});
		m_owner._0024Rcd()._0024EkC(delegate
		{
			_0024ESc();
		});
		m_owner._0024qcd()._0024FjC(() =>
		{
			int num = _0024fSc();
			if (_0024erb._0024FnC() != num)
			{
				_0024erb._0024gnC(num);
				if (_0024Erb != null)
				{
					_0024Erb(_0024drb._0024QeC());
				}
			}
		});
		_0024Crb._0024zIC(() =>
		{
			int num = _0024fSc();
			if (_0024erb._0024FnC() != num)
			{
				_0024erb._0024gnC(num);
				if (_0024Erb != null)
				{
					_0024Erb(_0024drb._0024QeC());
				}
			}
		});
		_0024Crb._0024ZIC(delegate
		{
			_0024ESc();
		});
		_0024Crb._0024ajC(delegate
		{
			_0024ESc();
		});
		m_owner._0024HAC()._0024mjC(delegate
		{
			_0024ESc();
		});
		m_owner._0024HAC()._0024MjC(delegate
		{
			_0024ESc();
		});
		m_owner._0024HAC()._0024njC(delegate
		{
			_0024ESc();
		});
		m_owner._0024jAC()._0024JJC(() =>
		{
			int num = _0024fSc();
			if (_0024erb._0024FnC() != num)
			{
				_0024erb._0024gnC(num);
				if (_0024Erb != null)
				{
					_0024Erb(_0024drb._0024QeC());
				}
			}
		});
		m_owner._0024IAC()._0024wJC(() =>
		{
			int num = _0024fSc();
			if (_0024erb._0024FnC() != num)
			{
				_0024erb._0024gnC(num);
				if (_0024Erb != null)
				{
					_0024Erb(_0024drb._0024QeC());
				}
			}
		});
		m_owner._0024IAC()._0024WJC(() =>
		{
			int num = _0024fSc();
			if (_0024erb._0024FnC() != num)
			{
				_0024erb._0024gnC(num);
				if (_0024Erb != null)
				{
					_0024Erb(_0024drb._0024QeC());
				}
			}
		});
		_0024Drb._0024hJC(() =>
		{
			int num = _0024fSc();
			if (_0024erb._0024FnC() != num)
			{
				_0024erb._0024gnC(num);
				if (_0024Erb != null)
				{
					_0024Erb(_0024drb._0024QeC());
				}
			}
		});
		_0024Drb._0024HJC(() =>
		{
			int num = _0024fSc();
			if (_0024erb._0024FnC() != num)
			{
				_0024erb._0024gnC(num);
				if (_0024Erb != null)
				{
					_0024Erb(_0024drb._0024QeC());
				}
			}
		});
		m_owner._0024sAC()._0024jkC(() =>
		{
			int num = _0024fSc();
			if (_0024erb._0024FnC() != num)
			{
				_0024erb._0024gnC(num);
				if (_0024Erb != null)
				{
					_0024Erb(_0024drb._0024QeC());
				}
			}
		});
		return true;
	}

	public void _0024KFE()
	{
		int num = _0024fSc();
		_0024erb._0024gnC(num);
	}

	private void _0024ESc()
	{
		int num = _0024fSc();
		if (_0024erb._0024FnC() != num)
		{
			_0024erb._0024gnC(num);
			if (_0024Erb != null)
			{
				_0024Erb(_0024drb._0024QeC());
			}
		}
	}

	public int _0024GfC()
	{
		return _0024erb._0024FnC();
	}

	public void _0024hfC()
	{
		_0024fSc(_1: true);
	}

	private int _0024fSc(bool _1 = false)
	{
		int num = 1;
		int num2 = 2;
		Fix64 zero = Fix64.Zero;
		Fix64 zero2 = Fix64.Zero;
		_1 = false;
		if (_1)
		{
			DebugUtility._0024Odb("CalcBattlePower begin, char:{0}", m_owner._0024Qcd()._0024CIC().ID);
		}
		foreach (KeyValuePair<int, ConfigDataBattlePowerCoefficientInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBattlePowerCoefficientInfo())
		{
			if (item.Value.Divide == 0)
			{
				continue;
			}
			Fix64 fix = _0024brb._0024ubC(item.Value.Property);
			Fix64 fix2 = new Fix64(item.Value.Plus);
			Fix64 fix3 = new Fix64(item.Value.Multiply);
			Fix64 fix4 = new Fix64(item.Value.Divide);
			Fix64 fix5 = (fix + fix2) * fix3 / fix4;
			if (item.Value.Type == num)
			{
				zero += fix5;
				if (_1)
				{
					DebugUtility._0024Odb("id:{0}, value:{1}, power:{2}, white:{3}", item.Value.Property, fix, fix5, zero);
				}
			}
			else if (item.Value.Type == num2)
			{
				zero2 += fix5;
				if (_1)
				{
					DebugUtility._0024Odb("id:{0}, value:{1}, power:{2}, green:{3}", item.Value.Property, fix, fix5, zero2);
				}
			}
		}
		int num3 = _0024crb._0024djC();
		int num4 = _0024FSc();
		int num5 = _0024Crb._0024xIC();
		int num6 = _0024Drb._0024GJC();
		zero2 += new Fix64(num3 + num4 + num5 + num6) / new Fix64(10000);
		if (_1)
		{
			DebugUtility._0024Odb("weapon:{0}, skill:{1}, equip:{2}, divineWeapon:{3}, final green:{4}", num3, num4, num5, num6, zero2);
		}
		int num7 = (int)(long)(zero * (Fix64.One + zero2));
		Fix64 fix6 = Fix64.Zero;
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = _0024drb._0024CIC();
		if (configDataCharacterBaseInfo != null)
		{
			fix6 = new Fix64(configDataCharacterBaseInfo.BattlePowerRatio) / new Fix64(1000);
		}
		int num8 = (int)(long)(new Fix64(num7) * fix6);
		if (_1)
		{
			DebugUtility._0024Odb("originBattlePower:{0}, battlePowerRatio:{1}, result:{2}", num7, fix6, num8);
			DebugUtility._0024Odb("CalcBattlePower end, char:{0}", m_owner._0024Qcd()._0024CIC().ID);
		}
		return num8;
	}

	private int _0024FSc()
	{
		int num = 0;
		int num2 = _0024drb._0024QeC();
		foreach (int item in _0024Brb._0024OCC())
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item);
			if (configDataSkillInfo == null)
			{
				DebugUtility._0024Pdb("charId:{0}已装备主动技能id:{1}在主动技能表中找不到", num2, item);
			}
			else
			{
				num += configDataSkillInfo.BattlePower;
			}
		}
		foreach (int item2 in _0024Brb._0024sCC())
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item2);
			if (configDataPassiveSkillInfo == null)
			{
				DebugUtility._0024Pdb("charId:{0}已装备被动技能id:{1}在被动技能表中找不到", num2, item2);
			}
			else
			{
				num += configDataPassiveSkillInfo.BattlePower;
			}
		}
		int num3 = _0024drb._0024YiC();
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(num3);
		if (configDataPassiveSkillInfo2 != null)
		{
			num += configDataPassiveSkillInfo2.BattlePower;
		}
		return num;
	}
}
