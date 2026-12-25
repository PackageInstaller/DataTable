using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common.Components.Client;

public class FaBaoFormationSetupActor
{
	private List<PropertiesId> _0024PDb = new List<PropertiesId>();

	private Dictionary<IFaBaoActor, ConfigDataFaBaoCarryInfo> _0024qDb = new Dictionary<IFaBaoActor, ConfigDataFaBaoCarryInfo>();

	private Dictionary<int, IFaBaoActor> _0024QDb = new Dictionary<int, IFaBaoActor>();

	private ConfigDataFaBaoCarry _0024rDb;

	private ConfigDataFaBaoAttachEnergyInfo _0024RDb;

	public FaBaoFormationSetupActor()
	{
		_0024ejB();
	}

	public bool _0024YIB(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.Zero;
		if (!_0024PDb.Contains(p1))
		{
			return false;
		}
		foreach (KeyValuePair<IFaBaoActor, ConfigDataFaBaoCarryInfo> item in _0024qDb)
		{
			ConfigDataFaBaoCarryInfo value = item.Value;
			IFaBaoActor key = item.Key;
			Fix64 fix = Formula.Fix64_10000;
			if (value != null)
			{
				fix = new Fix64(value.SlotRatio);
				if (_0024RDb != null && _0024RDb.HaveRatioOfSlot())
				{
					fix += new Fix64(_0024RDb.GetRatioOfSlotId(value.SlotId));
				}
				if (key._0024tOC() > 0)
				{
					fix += new Fix64(key._0024tOC());
				}
			}
			Fix64 fix2 = key._0024LGC(p1);
			if ((uint)(p1 - 441) > 1u)
			{
				fix2 *= fix / Formula.Fix64_10000;
			}
			p2 += fix2;
		}
		return true;
	}

	public bool _0024zIB(int p1, PropertiesId p2, bool p3, out Fix64 p4)
	{
		p4 = Fix64.Zero;
		if (!_0024PDb.Contains(p2))
		{
			return false;
		}
		if (!_0024QDb.TryGetValue(p1, out var value))
		{
			return false;
		}
		p4 = value._0024LGC(p2);
		if (!p3)
		{
			ConfigDataFaBaoCarryInfo configDataFaBaoCarryInfo = _0024qDb.get_Item(value);
			Fix64 fix = new Fix64(configDataFaBaoCarryInfo.SlotRatio);
			if (_0024RDb != null && _0024RDb.HaveRatioOfSlot())
			{
				fix += new Fix64(_0024RDb.GetRatioOfSlotId(configDataFaBaoCarryInfo.SlotId));
			}
			if ((uint)(p2 - 441) > 1u)
			{
				p4 *= fix / Formula.Fix64_10000;
			}
		}
		return true;
	}

	public bool _0024ZIB(int p1, PropertiesId p2, out Fix64 p3)
	{
		p3 = Fix64.Zero;
		if (!_0024PDb.Contains(p2))
		{
			return false;
		}
		if (!_0024QDb.TryGetValue(p1, out var value))
		{
			return false;
		}
		p3 = value._0024LGC(p2);
		ConfigDataFaBaoCarryInfo configDataFaBaoCarryInfo = _0024qDb.get_Item(value);
		Fix64 fix = new Fix64(configDataFaBaoCarryInfo.SlotRatio);
		if (_0024RDb != null && _0024RDb.HaveRatioOfSlot())
		{
			fix += new Fix64(_0024RDb.GetRatioOfSlotId(configDataFaBaoCarryInfo.SlotId));
		}
		if (value._0024tOC() > 0)
		{
			fix += new Fix64(value._0024tOC());
		}
		if ((uint)(p2 - 441) > 1u)
		{
			p3 *= fix / Formula.Fix64_10000;
		}
		return true;
	}

	public Fix64 _0024ajB(int p1, PropertiesId p2)
	{
		if (!_0024QDb.TryGetValue(p1, out var value))
		{
			return Fix64.Zero;
		}
		ConfigDataFaBaoCarryInfo configDataFaBaoCarryInfo = _0024qDb.get_Item(value);
		Fix64 zero = Fix64.Zero;
		if (_0024RDb != null && _0024RDb.HaveRatioOfSlot())
		{
			zero += new Fix64(_0024RDb.GetRatioOfSlotId(configDataFaBaoCarryInfo.SlotId));
		}
		if ((uint)(p2 - 441) > 1u)
		{
			zero /= Formula.Fix64_10000;
		}
		return zero;
	}

	public Fix64 _0024AjB()
	{
		Fix64 p = Fix64.Zero;
		_0024YIB(PropertiesId.PropertiesId_FaBaoEnergyInit_F, out p);
		if (_0024RDb != null && _0024RDb.RuleInfo != null)
		{
			return new Fix64(_0024RDb.RuleInfo.FaBaoEnergyPoolInit) + p;
		}
		return new Fix64(ConfigDataLoader.Instance.GetConfigDataFaBaoEnergyPoolInitBase()) + p;
	}

	public Fix64 _0024bjB()
	{
		Fix64 fix = new Fix64(0);
		return (_0024RDb == null || _0024RDb.RuleInfo == null) ? new Fix64(ConfigDataLoader.Instance.GetConfigDataFaBaoEnergyPoolMax()) : new Fix64(_0024RDb.RuleInfo.FaBaoEnergyPoolMax);
	}

	public int _0024BjB(int p1, bool p2 = true)
	{
		if (_0024rDb == null)
		{
			return 0;
		}
		ConfigDataFaBaoCarryInfo slotInfoOfCarry = _0024rDb.GetSlotInfoOfCarry(p1);
		if (slotInfoOfCarry == null)
		{
			return 0;
		}
		int num = slotInfoOfCarry.SlotRatio;
		if (p2 && _0024RDb != null && _0024RDb.HaveRatioOfSlot())
		{
			num += _0024RDb.GetRatioOfSlotId(slotInfoOfCarry.SlotId);
		}
		return num;
	}

	public void _0024cjB(int p1)
	{
		_0024RDb = null;
		if (p1 > 0)
		{
			_0024RDb = ConfigDataLoader.Instance.GetConfigDataFaBaoAttachEnergyInfo(p1);
		}
	}

	public void _0024CjB(ConfigDataFaBaoCarry p1)
	{
		_0024rDb = p1;
	}

	public void _0024djB()
	{
		_0024qDb.Clear();
		_0024QDb.Clear();
	}

	public void _0024DjB(int p1, IFaBaoActor p2)
	{
		if (_0024rDb == null)
		{
			return;
		}
		ConfigDataFaBaoCarryInfo slotInfoOfCarry = _0024rDb.GetSlotInfoOfCarry(p1);
		if (slotInfoOfCarry != null)
		{
			if (_0024QDb.TryGetValue(p1, out var value))
			{
				_0024qDb.Remove(value);
				_0024QDb.Remove(p1);
			}
			if (p2 != null)
			{
				_0024qDb.Add(p2, slotInfoOfCarry);
				_0024QDb.Add(p1, p2);
			}
		}
	}

	private void _0024ejB()
	{
		_0024PDb.Add(PropertiesId.PropertiesId_HpMax_F);
		_0024PDb.Add(PropertiesId.PropertiesId_Attack_F);
		_0024PDb.Add(PropertiesId.PropertiesId_PhysicDefend_F);
		_0024PDb.Add(PropertiesId.PropertiesId_Spirit_F);
		_0024PDb.Add(PropertiesId.PropertiesId_MagicDefend_F);
		_0024PDb.Add(PropertiesId.PropertiesId_CriticalRate_F);
		_0024PDb.Add(PropertiesId.PropertiesId_FaBaoEnergyRestore_F);
		_0024PDb.Add(PropertiesId.PropertiesId_FaBaoEnergyInit_F);
	}
}
