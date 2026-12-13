using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common.Components.Client;

public class FaBaoFormationSetupActor
{
	private List<PropertiesId> _0024sdb = new List<PropertiesId>();

	private Dictionary<IFaBaoActor, ConfigDataFaBaoCarryInfo> _0024Sdb = new Dictionary<IFaBaoActor, ConfigDataFaBaoCarryInfo>();

	private Dictionary<int, IFaBaoActor> _0024tdb = new Dictionary<int, IFaBaoActor>();

	private ConfigDataFaBaoCarry _0024Tdb;

	private ConfigDataFaBaoAttachEnergyInfo _0024udb;

	public FaBaoFormationSetupActor()
	{
		_0024ViB();
	}

	public bool _0024qiB(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.Zero;
		if (!_0024sdb.Contains(_1))
		{
			return false;
		}
		foreach (KeyValuePair<IFaBaoActor, ConfigDataFaBaoCarryInfo> item in _0024Sdb)
		{
			ConfigDataFaBaoCarryInfo value = item.Value;
			IFaBaoActor key = item.Key;
			Fix64 fix = Formula.Fix64_10000;
			if (value != null)
			{
				fix = new Fix64(value.SlotRatio);
				if (_0024udb != null && _0024udb.HaveRatioOfSlot())
				{
					fix += new Fix64(_0024udb.GetRatioOfSlotId(value.SlotId));
				}
				if (key._0024UNC() > 0)
				{
					fix += new Fix64(key._0024UNC());
				}
			}
			Fix64 fix2 = key._0024qFC(_1);
			if ((uint)(_1 - 441) > 1u)
			{
				fix2 *= fix / Formula.Fix64_10000;
			}
			_1 += fix2;
		}
		return true;
	}

	public bool _0024QiB(int _1, PropertiesId _1, bool _1, out Fix64 _1)
	{
		_1 = Fix64.Zero;
		if (!_0024sdb.Contains(_1))
		{
			return false;
		}
		if (!_0024tdb.TryGetValue(_1, out var value))
		{
			return false;
		}
		_1 = value._0024qFC(_1);
		if (!_1)
		{
			ConfigDataFaBaoCarryInfo configDataFaBaoCarryInfo = _0024Sdb.get_Item(value);
			Fix64 fix = new Fix64(configDataFaBaoCarryInfo.SlotRatio);
			if (_0024udb != null && _0024udb.HaveRatioOfSlot())
			{
				fix += new Fix64(_0024udb.GetRatioOfSlotId(configDataFaBaoCarryInfo.SlotId));
			}
			if ((uint)(_1 - 441) > 1u)
			{
				_1 *= fix / Formula.Fix64_10000;
			}
		}
		return true;
	}

	public bool _0024riB(int _1, PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.Zero;
		if (!_0024sdb.Contains(_1))
		{
			return false;
		}
		if (!_0024tdb.TryGetValue(_1, out var value))
		{
			return false;
		}
		_1 = value._0024qFC(_1);
		ConfigDataFaBaoCarryInfo configDataFaBaoCarryInfo = _0024Sdb.get_Item(value);
		Fix64 fix = new Fix64(configDataFaBaoCarryInfo.SlotRatio);
		if (_0024udb != null && _0024udb.HaveRatioOfSlot())
		{
			fix += new Fix64(_0024udb.GetRatioOfSlotId(configDataFaBaoCarryInfo.SlotId));
		}
		if (value._0024UNC() > 0)
		{
			fix += new Fix64(value._0024UNC());
		}
		if ((uint)(_1 - 441) > 1u)
		{
			_1 *= fix / Formula.Fix64_10000;
		}
		return true;
	}

	public Fix64 _0024RiB(int _1, PropertiesId _1)
	{
		if (!_0024tdb.TryGetValue(_1, out var value))
		{
			return Fix64.Zero;
		}
		ConfigDataFaBaoCarryInfo configDataFaBaoCarryInfo = _0024Sdb.get_Item(value);
		Fix64 zero = Fix64.Zero;
		if (_0024udb != null && _0024udb.HaveRatioOfSlot())
		{
			zero += new Fix64(_0024udb.GetRatioOfSlotId(configDataFaBaoCarryInfo.SlotId));
		}
		if ((uint)(_1 - 441) > 1u)
		{
			zero /= Formula.Fix64_10000;
		}
		return zero;
	}

	public Fix64 _0024siB()
	{
		Fix64  = Fix64.Zero;
		_0024qiB(PropertiesId.PropertiesId_FaBaoEnergyInit_F, out );
		if (_0024udb != null && _0024udb.RuleInfo != null)
		{
			return new Fix64(_0024udb.RuleInfo.FaBaoEnergyPoolInit) + ;
		}
		return new Fix64(ConfigDataLoader.Instance.GetConfigDataFaBaoEnergyPoolInitBase()) + ;
	}

	public Fix64 _0024SiB()
	{
		Fix64 fix = new Fix64(0);
		return (_0024udb == null || _0024udb.RuleInfo == null) ? new Fix64(ConfigDataLoader.Instance.GetConfigDataFaBaoEnergyPoolMax()) : new Fix64(_0024udb.RuleInfo.FaBaoEnergyPoolMax);
	}

	public int _0024tiB(int _1, bool _1 = true)
	{
		if (_0024Tdb == null)
		{
			return 0;
		}
		ConfigDataFaBaoCarryInfo slotInfoOfCarry = _0024Tdb.GetSlotInfoOfCarry(_1);
		if (slotInfoOfCarry == null)
		{
			return 0;
		}
		int num = slotInfoOfCarry.SlotRatio;
		if (_1 && _0024udb != null && _0024udb.HaveRatioOfSlot())
		{
			num += _0024udb.GetRatioOfSlotId(slotInfoOfCarry.SlotId);
		}
		return num;
	}

	public void _0024TiB(int _1)
	{
		_0024udb = null;
		if (_1 > 0)
		{
			_0024udb = ConfigDataLoader.Instance.GetConfigDataFaBaoAttachEnergyInfo(_1);
		}
	}

	public void _0024uiB(ConfigDataFaBaoCarry _1)
	{
		_0024Tdb = _1;
	}

	public void _0024UiB()
	{
		_0024Sdb.Clear();
		_0024tdb.Clear();
	}

	public void _0024viB(int _1, IFaBaoActor _1)
	{
		if (_0024Tdb == null)
		{
			return;
		}
		ConfigDataFaBaoCarryInfo slotInfoOfCarry = _0024Tdb.GetSlotInfoOfCarry(_1);
		if (slotInfoOfCarry != null)
		{
			if (_0024tdb.TryGetValue(_1, out var value))
			{
				_0024Sdb.Remove(value);
				_0024tdb.Remove(_1);
			}
			if (_1 != null)
			{
				_0024Sdb.Add(_1, slotInfoOfCarry);
				_0024tdb.Add(_1, _1);
			}
		}
	}

	private void _0024ViB()
	{
		_0024sdb.Add(PropertiesId.PropertiesId_HpMax_F);
		_0024sdb.Add(PropertiesId.PropertiesId_Attack_F);
		_0024sdb.Add(PropertiesId.PropertiesId_PhysicDefend_F);
		_0024sdb.Add(PropertiesId.PropertiesId_Spirit_F);
		_0024sdb.Add(PropertiesId.PropertiesId_MagicDefend_F);
		_0024sdb.Add(PropertiesId.PropertiesId_CriticalRate_F);
		_0024sdb.Add(PropertiesId.PropertiesId_FaBaoEnergyRestore_F);
		_0024sdb.Add(PropertiesId.PropertiesId_FaBaoEnergyInit_F);
	}
}
