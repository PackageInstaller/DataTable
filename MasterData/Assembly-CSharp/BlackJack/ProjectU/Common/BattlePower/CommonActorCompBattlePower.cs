using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.BattlePower;

public class CommonActorCompBattlePower : CommonActorCompBase, ICommonActorCompBattlePower, ICommonActorBattlePower, ICommonActorComp
{
	private IActorCompPropertiesCalc _0024Uub;

	private ICommonActorCompSkill _0024vub;

	private ICommonActorCompWeapon _0024Vub;

	private ICommonActorCompEquip _0024wub;

	private ICommonActorCompBasic _0024Wub;

	private ICommonActorCompDivineWeapon _0024xub;

	private readonly ICommonActorBattlePowerDataContainer _0024Xub;

	[CompilerGenerated]
	private Action<int> _0024yub;

	public event Action<int> EventOnBattlePowerChanged
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024yub;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024yub, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024yub;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024yub, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public CommonActorCompBattlePower(ICommonActorCompOwner p1, ICommonActorBattlePowerDataContainer p2)
		: base(p1)
	{
		_0024Xub = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024Uub = m_owner._0024SHd();
		_0024vub = m_owner._0024VHd();
		_0024Vub = m_owner._0024uHd();
		_0024wub = m_owner._0024THd();
		_0024Wub = m_owner._0024UHd();
		_0024xub = m_owner._0024BgC();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024Wub._0024VNC(() =>
		{
			int num = _0024wXc();
			if (_0024Xub._0024bSC() != num)
			{
				_0024Xub._0024BSC(num);
				if (_0024yub != null)
				{
					_0024yub(_0024Wub._0024IJC());
				}
			}
		});
		_0024Wub._0024WNC(() =>
		{
			int num = _0024wXc();
			if (_0024Xub._0024bSC() != num)
			{
				_0024Xub._0024BSC(num);
				if (_0024yub != null)
				{
					_0024yub(_0024Wub._0024IJC());
				}
			}
		});
		m_owner._0024VHd()._0024ypC((int p1) =>
		{
			_0024VXc();
		});
		m_owner._0024VHd()._0024YpC((int p1) =>
		{
			_0024VXc();
		});
		m_owner._0024VHd()._0024zpC((int p1) =>
		{
			_0024VXc();
		});
		m_owner._0024VHd()._0024ZpC((int p1) =>
		{
			_0024VXc();
		});
		m_owner._0024uHd()._0024AOC(() =>
		{
			int num = _0024wXc();
			if (_0024Xub._0024bSC() != num)
			{
				_0024Xub._0024BSC(num);
				if (_0024yub != null)
				{
					_0024yub(_0024Wub._0024IJC());
				}
			}
		});
		_0024wub._0024uoC(() =>
		{
			int num = _0024wXc();
			if (_0024Xub._0024bSC() != num)
			{
				_0024Xub._0024BSC(num);
				if (_0024yub != null)
				{
					_0024yub(_0024Wub._0024IJC());
				}
			}
		});
		_0024wub._0024UoC((CharacterEquipType p1, int p2) =>
		{
			_0024VXc();
		});
		_0024wub._0024voC((CharacterEquipType p1) =>
		{
			_0024VXc();
		});
		m_owner._0024zFC()._0024hOC((int p1) =>
		{
			_0024VXc();
		});
		m_owner._0024zFC()._0024HOC((int p1) =>
		{
			_0024VXc();
		});
		m_owner._0024zFC()._0024iOC((int p1) =>
		{
			_0024VXc();
		});
		m_owner._0024AgC()._0024EpC(() =>
		{
			int num = _0024wXc();
			if (_0024Xub._0024bSC() != num)
			{
				_0024Xub._0024BSC(num);
				if (_0024yub != null)
				{
					_0024yub(_0024Wub._0024IJC());
				}
			}
		});
		m_owner._0024agC()._0024rpC(() =>
		{
			int num = _0024wXc();
			if (_0024Xub._0024bSC() != num)
			{
				_0024Xub._0024BSC(num);
				if (_0024yub != null)
				{
					_0024yub(_0024Wub._0024IJC());
				}
			}
		});
		m_owner._0024agC()._0024RpC(() =>
		{
			int num = _0024wXc();
			if (_0024Xub._0024bSC() != num)
			{
				_0024Xub._0024BSC(num);
				if (_0024yub != null)
				{
					_0024yub(_0024Wub._0024IJC());
				}
			}
		});
		_0024xub._0024cpC(() =>
		{
			int num = _0024wXc();
			if (_0024Xub._0024bSC() != num)
			{
				_0024Xub._0024BSC(num);
				if (_0024yub != null)
				{
					_0024yub(_0024Wub._0024IJC());
				}
			}
		});
		_0024xub._0024CpC(() =>
		{
			int num = _0024wXc();
			if (_0024Xub._0024bSC() != num)
			{
				_0024Xub._0024BSC(num);
				if (_0024yub != null)
				{
					_0024yub(_0024Wub._0024IJC());
				}
			}
		});
		m_owner._0024JgC()._0024ePC(() =>
		{
			int num = _0024wXc();
			if (_0024Xub._0024bSC() != num)
			{
				_0024Xub._0024BSC(num);
				if (_0024yub != null)
				{
					_0024yub(_0024Wub._0024IJC());
				}
			}
		});
		return true;
	}

	public void _0024SoE()
	{
		int p = _0024wXc();
		_0024Xub._0024BSC(p);
	}

	private void _0024VXc()
	{
		int num = _0024wXc();
		if (_0024Xub._0024bSC() != num)
		{
			_0024Xub._0024BSC(num);
			if (_0024yub != null)
			{
				_0024yub(_0024Wub._0024IJC());
			}
		}
	}

	public int _0024AKC()
	{
		return _0024Xub._0024bSC();
	}

	public void _0024bKC()
	{
		_0024wXc(p1: true);
	}

	private int _0024wXc(bool p1 = false)
	{
		int num = 1;
		int num2 = 2;
		Fix64 zero = Fix64.Zero;
		Fix64 zero2 = Fix64.Zero;
		p1 = false;
		if (p1)
		{
			DebugUtility._0024VDb("CalcBattlePower begin, char:{0}", m_owner._0024UHd()._0024XNC().ID);
		}
		foreach (KeyValuePair<int, ConfigDataBattlePowerCoefficientInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBattlePowerCoefficientInfo())
		{
			if (item.Value.Divide == 0)
			{
				continue;
			}
			Fix64 fix = _0024Uub._0024LGC(item.Value.Property);
			Fix64 fix2 = new Fix64(item.Value.Plus);
			Fix64 fix3 = new Fix64(item.Value.Multiply);
			Fix64 fix4 = new Fix64(item.Value.Divide);
			Fix64 fix5 = (fix + fix2) * fix3 / fix4;
			if (item.Value.Type == num)
			{
				zero += fix5;
				if (p1)
				{
					DebugUtility._0024VDb("id:{0}, value:{1}, power:{2}, white:{3}", item.Value.Property, fix, fix5, zero);
				}
			}
			else if (item.Value.Type == num2)
			{
				zero2 += fix5;
				if (p1)
				{
					DebugUtility._0024VDb("id:{0}, value:{1}, power:{2}, green:{3}", item.Value.Property, fix, fix5, zero2);
				}
			}
		}
		int num3 = _0024Vub._0024yoC();
		int num4 = _0024WXc();
		int num5 = _0024wub._0024soC();
		int num6 = _0024xub._0024BpC();
		zero2 += new Fix64(num3 + num4 + num5 + num6) / new Fix64(10000);
		if (p1)
		{
			DebugUtility._0024VDb("weapon:{0}, skill:{1}, equip:{2}, divineWeapon:{3}, final green:{4}", num3, num4, num5, num6, zero2);
		}
		int num7 = (int)(long)(zero * (Fix64.One + zero2));
		Fix64 fix6 = Fix64.Zero;
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = _0024Wub._0024XNC();
		if (configDataCharacterBaseInfo != null)
		{
			fix6 = new Fix64(configDataCharacterBaseInfo.BattlePowerRatio) / new Fix64(1000);
		}
		int num8 = (int)(long)(new Fix64(num7) * fix6);
		if (p1)
		{
			DebugUtility._0024VDb("originBattlePower:{0}, battlePowerRatio:{1}, result:{2}", num7, fix6, num8);
			DebugUtility._0024VDb("CalcBattlePower end, char:{0}", m_owner._0024UHd()._0024XNC().ID);
		}
		return num8;
	}

	private int _0024WXc()
	{
		int num = 0;
		int num2 = _0024Wub._0024IJC();
		foreach (int item in _0024vub._0024giC())
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item);
			if (configDataSkillInfo == null)
			{
				DebugUtility._0024WDb("charId:{0}已装备主动技能id:{1}在主动技能表中找不到", num2, item);
			}
			else
			{
				num += configDataSkillInfo.BattlePower;
			}
		}
		foreach (int item2 in _0024vub._0024JiC())
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item2);
			if (configDataPassiveSkillInfo == null)
			{
				DebugUtility._0024WDb("charId:{0}已装备被动技能id:{1}在被动技能表中找不到", num2, item2);
			}
			else
			{
				num += configDataPassiveSkillInfo.BattlePower;
			}
		}
		int p = _0024Wub._0024TNC();
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p);
		if (configDataPassiveSkillInfo2 != null)
		{
			num += configDataPassiveSkillInfo2.BattlePower;
		}
		return num;
	}
}
