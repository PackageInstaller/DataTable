using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common.Components.Client;

public class FaBaoFormationSetupActor
{
	private List<PropertiesId> _0024Wbb = new List<PropertiesId>();

	private Dictionary<IFaBaoActor, ConfigDataFaBaoCarryInfo> _0024xbb = new Dictionary<IFaBaoActor, ConfigDataFaBaoCarryInfo>();

	private Dictionary<int, IFaBaoActor> _0024Xbb = new Dictionary<int, IFaBaoActor>();

	private ConfigDataFaBaoCarry _0024ybb;

	private ConfigDataFaBaoAttachEnergyInfo _0024Ybb;

	public FaBaoFormationSetupActor()
	{
		_0024kHB();
	}

	public bool _0024EHB(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.Zero;
		if (!_0024Wbb.Contains(_1))
		{
			return false;
		}
		foreach (KeyValuePair<IFaBaoActor, ConfigDataFaBaoCarryInfo> item in _0024xbb)
		{
			ConfigDataFaBaoCarryInfo value = item.Value;
			IFaBaoActor key = item.Key;
			Fix64 fix = Formula.Fix64_10000;
			if (value != null)
			{
				fix = new Fix64(value.SlotRatio);
				if (_0024Ybb != null && _0024Ybb.HaveRatioOfSlot())
				{
					fix += new Fix64(_0024Ybb.GetRatioOfSlotId(value.SlotId));
				}
				if (key._0024yjC() > 0)
				{
					fix += new Fix64(key._0024yjC());
				}
			}
			Fix64 fix2 = key._0024ubC(_1);
			if ((uint)(_1 - 441) > 1u)
			{
				fix2 *= fix / Formula.Fix64_10000;
			}
			_1 += fix2;
		}
		return true;
	}

	public bool _0024fHB(int _1, PropertiesId _1, bool _1, out Fix64 _1)
	{
		_1 = Fix64.Zero;
		if (!_0024Wbb.Contains(_1))
		{
			return false;
		}
		if (!_0024Xbb.TryGetValue(_1, out var value))
		{
			return false;
		}
		_1 = value._0024ubC(_1);
		if (!_1)
		{
			ConfigDataFaBaoCarryInfo configDataFaBaoCarryInfo = _0024xbb.get_Item(value);
			Fix64 fix = new Fix64(configDataFaBaoCarryInfo.SlotRatio);
			if (_0024Ybb != null && _0024Ybb.HaveRatioOfSlot())
			{
				fix += new Fix64(_0024Ybb.GetRatioOfSlotId(configDataFaBaoCarryInfo.SlotId));
			}
			if ((uint)(_1 - 441) > 1u)
			{
				_1 *= fix / Formula.Fix64_10000;
			}
		}
		return true;
	}

	public bool _0024FHB(int _1, PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.Zero;
		if (!_0024Wbb.Contains(_1))
		{
			return false;
		}
		if (!_0024Xbb.TryGetValue(_1, out var value))
		{
			return false;
		}
		_1 = value._0024ubC(_1);
		ConfigDataFaBaoCarryInfo configDataFaBaoCarryInfo = _0024xbb.get_Item(value);
		Fix64 fix = new Fix64(configDataFaBaoCarryInfo.SlotRatio);
		if (_0024Ybb != null && _0024Ybb.HaveRatioOfSlot())
		{
			fix += new Fix64(_0024Ybb.GetRatioOfSlotId(configDataFaBaoCarryInfo.SlotId));
		}
		if (value._0024yjC() > 0)
		{
			fix += new Fix64(value._0024yjC());
		}
		if ((uint)(_1 - 441) > 1u)
		{
			_1 *= fix / Formula.Fix64_10000;
		}
		return true;
	}

	public Fix64 _0024gHB(int _1, PropertiesId _1)
	{
		if (!_0024Xbb.TryGetValue(_1, out var value))
		{
			return Fix64.Zero;
		}
		ConfigDataFaBaoCarryInfo configDataFaBaoCarryInfo = _0024xbb.get_Item(value);
		Fix64 zero = Fix64.Zero;
		if (_0024Ybb != null && _0024Ybb.HaveRatioOfSlot())
		{
			zero += new Fix64(_0024Ybb.GetRatioOfSlotId(configDataFaBaoCarryInfo.SlotId));
		}
		if ((uint)(_1 - 441) > 1u)
		{
			zero /= Formula.Fix64_10000;
		}
		return zero;
	}

	public Fix64 _0024GHB()
	{
		Fix64  = Fix64.Zero;
		_0024EHB(PropertiesId.PropertiesId_FaBaoEnergyInit_F, out );
		if (_0024Ybb != null && _0024Ybb.RuleInfo != null)
		{
			return new Fix64(_0024Ybb.RuleInfo.FaBaoEnergyPoolInit) + ;
		}
		return new Fix64(ConfigDataLoader.Instance.GetConfigDataFaBaoEnergyPoolInitBase()) + ;
	}

	public Fix64 _0024hHB()
	{
		Fix64 fix = new Fix64(0);
		return (_0024Ybb == null || _0024Ybb.RuleInfo == null) ? new Fix64(ConfigDataLoader.Instance.GetConfigDataFaBaoEnergyPoolMax()) : new Fix64(_0024Ybb.RuleInfo.FaBaoEnergyPoolMax);
	}

	public int _0024HHB(int _1, bool _1 = true)
	{
		if (_0024ybb == null)
		{
			return 0;
		}
		ConfigDataFaBaoCarryInfo slotInfoOfCarry = _0024ybb.GetSlotInfoOfCarry(_1);
		if (slotInfoOfCarry == null)
		{
			return 0;
		}
		int num = slotInfoOfCarry.SlotRatio;
		if (_1 && _0024Ybb != null && _0024Ybb.HaveRatioOfSlot())
		{
			num += _0024Ybb.GetRatioOfSlotId(slotInfoOfCarry.SlotId);
		}
		return num;
	}

	public void _0024iHB(int _1)
	{
		_0024Ybb = null;
		if (_1 > 0)
		{
			_0024Ybb = ConfigDataLoader.Instance.GetConfigDataFaBaoAttachEnergyInfo(_1);
		}
	}

	public void _0024IHB(ConfigDataFaBaoCarry _1)
	{
		_0024ybb = _1;
	}

	public void _0024jHB()
	{
		_0024xbb.Clear();
		_0024Xbb.Clear();
	}

	public void _0024JHB(int _1, IFaBaoActor _1)
	{
		if (_0024ybb == null)
		{
			return;
		}
		ConfigDataFaBaoCarryInfo slotInfoOfCarry = _0024ybb.GetSlotInfoOfCarry(_1);
		if (slotInfoOfCarry != null)
		{
			if (_0024Xbb.TryGetValue(_1, out var value))
			{
				_0024xbb.Remove(value);
				_0024Xbb.Remove(_1);
			}
			if (_1 != null)
			{
				_0024xbb.Add(_1, slotInfoOfCarry);
				_0024Xbb.Add(_1, _1);
			}
		}
	}

	private void _0024kHB()
	{
		_0024Wbb.Add(PropertiesId.PropertiesId_HpMax_F);
		_0024Wbb.Add(PropertiesId.PropertiesId_Attack_F);
		_0024Wbb.Add(PropertiesId.PropertiesId_PhysicDefend_F);
		_0024Wbb.Add(PropertiesId.PropertiesId_Spirit_F);
		_0024Wbb.Add(PropertiesId.PropertiesId_MagicDefend_F);
		_0024Wbb.Add(PropertiesId.PropertiesId_CriticalRate_F);
		_0024Wbb.Add(PropertiesId.PropertiesId_FaBaoEnergyRestore_F);
		_0024Wbb.Add(PropertiesId.PropertiesId_FaBaoEnergyInit_F);
	}
}
