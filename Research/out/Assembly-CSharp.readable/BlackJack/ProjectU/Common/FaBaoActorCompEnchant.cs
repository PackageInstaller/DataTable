using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActorCompEnchant : FaBaoActorCompBase, IFaBaoActorCompEnchant, ICommonActorComp, IFaBaoActorEnchant
{
	private readonly IFaBaoActorEnchantDataContainer _0024ZZA;

	private IFaBaoActorCompBasic _0024aab;

	private ICommonActorCompFaBao _0024Aab;

	public FaBaoActorCompEnchant(IFaBaoActorCompOwner p1, IFaBaoActorEnchantDataContainer p2)
		: base(p1)
	{
		_0024ZZA = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024Aab = m_owner._0024KgC();
		_0024aab = m_owner._0024MQd();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		return true;
	}

	public bool _0024Iqd(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataFaBaoEnchantSlotInfo enchantSlotInfoById = _0024Aab._0024LOC().GetEnchantSlotInfoById(p1);
		if (enchantSlotInfoById == null)
		{
			p2 = 13028;
			return false;
		}
		if (_0024Aab._0024QOC() < enchantSlotInfoById.FaBaoLevel)
		{
			p2 = 13029;
			return false;
		}
		return true;
	}

	public int _0024jqd(int p1)
	{
		return _0024ZZA._0024Xqd(p1)?.CharacterId ?? 0;
	}

	public bool _0024Jqd(int p1, int p2, out int p3)
	{
		p3 = 0;
		if (!_0024Iqd(p1, out p3))
		{
			return false;
		}
		FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = _0024ZZA._0024Xqd(p1);
		if (faBaoEnchantSlotInfo == null)
		{
			p3 = 13028;
			return false;
		}
		if (p2 == 0)
		{
			if (faBaoEnchantSlotInfo.CharacterId <= 0)
			{
				p3 = 13030;
				return false;
			}
		}
		else if (faBaoEnchantSlotInfo.CharacterId == p2)
		{
			p3 = 13031;
			return false;
		}
		return true;
	}

	public bool _0024kqd(int p1, int p2, out int p3)
	{
		p3 = 0;
		_0024ZZA._0024yqd(p1, p2);
		return true;
	}

	public IEnumerable<int> _0024Kqd()
	{
		List<int> list = new List<int>();
		foreach (ConfigDataFaBaoEnchantSlotInfo enchantSlotInfo in _0024Aab._0024LOC().EnchantSlotInfos)
		{
			int num = _0024jqd(enchantSlotInfo.ID);
			if (num > 0)
			{
				list.Add(num);
			}
		}
		return list;
	}

	public Dictionary<int, int> _0024lqd()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ConfigDataFaBaoEnchantSlotInfo enchantSlotInfo in _0024Aab._0024LOC().EnchantSlotInfos)
		{
			int value = _0024jqd(enchantSlotInfo.ID);
			dictionary.set_Item(enchantSlotInfo.ID, value);
		}
		return dictionary;
	}
}
