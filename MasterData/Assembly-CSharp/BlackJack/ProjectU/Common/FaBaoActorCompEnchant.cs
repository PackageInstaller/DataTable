using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActorCompEnchant : FaBaoActorCompBase, IFaBaoActorCompEnchant, ICommonActorComp, IFaBaoActorEnchant
{
	private readonly IFaBaoActorEnchantDataContainer _0024cZA;

	private IFaBaoActorCompBasic _0024CZA;

	private ICommonActorCompFaBao _0024dZA;

	public FaBaoActorCompEnchant(IFaBaoActorCompOwner _1, IFaBaoActorEnchantDataContainer _1)
		: base(_1)
	{
		_0024cZA = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024dZA = m_owner._0024pfC();
		_0024CZA = m_owner._0024KPd();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		return true;
	}

	public bool _0024Gpd(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataFaBaoEnchantSlotInfo enchantSlotInfoById = _0024dZA._0024nNC().GetEnchantSlotInfoById(_1);
		if (enchantSlotInfoById == null)
		{
			_1 = 13028;
			return false;
		}
		if (_0024dZA._0024sNC() < enchantSlotInfoById.FaBaoLevel)
		{
			_1 = 13029;
			return false;
		}
		return true;
	}

	public int _0024hpd(int _1)
	{
		return _0024cZA._0024Vpd(_1)?.CharacterId ?? 0;
	}

	public bool _0024Hpd(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024Gpd(_1, out _1))
		{
			return false;
		}
		FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = _0024cZA._0024Vpd(_1);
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

	public bool _0024ipd(int _1, int _1, out int _1)
	{
		_1 = 0;
		_0024cZA._0024wpd(_1, _1);
		return true;
	}

	public IEnumerable<int> _0024Ipd()
	{
		List<int> list = new List<int>();
		foreach (ConfigDataFaBaoEnchantSlotInfo enchantSlotInfo in _0024dZA._0024nNC().EnchantSlotInfos)
		{
			int num = _0024hpd(enchantSlotInfo.ID);
			if (num > 0)
			{
				list.Add(num);
			}
		}
		return list;
	}

	public Dictionary<int, int> _0024jpd()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ConfigDataFaBaoEnchantSlotInfo enchantSlotInfo in _0024dZA._0024nNC().EnchantSlotInfos)
		{
			int value = _0024hpd(enchantSlotInfo.ID);
			dictionary.set_Item(enchantSlotInfo.ID, value);
		}
		return dictionary;
	}
}
