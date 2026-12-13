using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompEquipFake : CommonActorCompBase, ICommonActorCompEquip, ICommonActorComp, ICommonActorEquip
{
	public int _0024SIC(CharacterEquipType _1)
	{
		return 1;
	}

	public IEnumerable<CharacterEquipInstanceInfo> _0024tIC()
	{
		return EnumerableEmptyRefs.EmptyEquips;
	}

	public void _0024TIC(CharacterEquipType _1)
	{
	}

	public void _0024uIC(CharacterEquipType _1, InstanceBagItem _1)
	{
	}

	public void _0024UIC(CharacterEquipType _1)
	{
	}

	public bool _0024vIC(InstanceBagItem _1, out int _1)
	{
		_1 = int.MinValue;
		return false;
	}

	public void _0024VIC(CharacterEquipType _1, int _1)
	{
	}

	public void _0024WIC(CharacterEquipType _1)
	{
	}

	public bool _0024wIC(CharacterEquipType _1, InstanceBagItem _1)
	{
		return false;
	}

	public int _0024xIC()
	{
		return 0;
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024XIC()
	{
		return new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
	}

	public InstanceBagItem _0024yIC(CharacterEquipType _1)
	{
		return null;
	}

	public void _0024YIC(CharacterEquipType _1, InstanceBagItem _1)
	{
	}

	public void _0024zIC(Action _1)
	{
	}

	public void _0024ZIC(Action<CharacterEquipType, int> _1)
	{
	}

	public void _0024ajC(Action<CharacterEquipType> _1)
	{
	}

	public CommonActorCompEquipFake(ICommonActorCompOwner _1)
		: base(_1)
	{
	}
}
