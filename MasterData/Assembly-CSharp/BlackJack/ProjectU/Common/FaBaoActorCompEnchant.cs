using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActorCompEnchant : FaBaoActorCompBase, IFaBaoActorCompEnchant, ICommonActorComp, IFaBaoActorEnchant
{
	private readonly IFaBaoActorEnchantDataContainer _0024lXA;

	private IFaBaoActorCompBasic _0024LXA;

	private ICommonActorCompFaBao _0024mXA;

	public FaBaoActorCompEnchant(IFaBaoActorCompOwner _1, IFaBaoActorEnchantDataContainer _1)
		: base(_1)
	{
		_0024lXA = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024mXA = m_owner._0024tAC();
		_0024LXA = m_owner._0024Hld();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		return true;
	}

	public bool _0024DKd(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataFaBaoEnchantSlotInfo enchantSlotInfoById = _0024mXA._0024QjC().GetEnchantSlotInfoById(_1);
		if (enchantSlotInfoById == null)
		{
			_1 = 13028;
			return false;
		}
		if (_0024mXA._0024VjC() < enchantSlotInfoById.FaBaoLevel)
		{
			_1 = 13029;
			return false;
		}
		return true;
	}

	public int _0024eKd(int _1)
	{
		return _0024lXA._0024SKd(_1)?.CharacterId ?? 0;
	}

	public bool _0024EKd(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024DKd(_1, out _1))
		{
			return false;
		}
		FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = _0024lXA._0024SKd(_1);
		if (faBaoEnchantSlotInfo == null)
		{
			_1 = 13028;
			return false;
		}
		if (_1 == 0)
		{
			if (faBaoEnchantSlotInfo.CharacterId <= 0)
			{
				_1 = 13030;
				return false;
			}
		}
		else if (faBaoEnchantSlotInfo.CharacterId == _1)
		{
			_1 = 13031;
			return false;
		}
		return true;
	}

	public bool _0024fKd(int _1, int _1, out int _1)
	{
		_1 = 0;
		_0024lXA._0024tKd(_1, _1);
		return true;
	}

	public IEnumerable<int> _0024FKd()
	{
		List<int> list = new List<int>();
		foreach (ConfigDataFaBaoEnchantSlotInfo enchantSlotInfo in _0024mXA._0024QjC().EnchantSlotInfos)
		{
			int num = _0024eKd(enchantSlotInfo.ID);
			if (num > 0)
			{
				list.Add(num);
			}
		}
		return list;
	}

	public Dictionary<int, int> _0024gKd()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ConfigDataFaBaoEnchantSlotInfo enchantSlotInfo in _0024mXA._0024QjC().EnchantSlotInfos)
		{
			int value = _0024eKd(enchantSlotInfo.ID);
			dictionary.set_Item(enchantSlotInfo.ID, value);
		}
		return dictionary;
	}
}
