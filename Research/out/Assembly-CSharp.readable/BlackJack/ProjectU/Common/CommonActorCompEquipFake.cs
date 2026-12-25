using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompEquipFake : CommonActorCompBase, ICommonActorCompEquip, ICommonActorComp, ICommonActorEquip
{
	public int _0024NoC(CharacterEquipType p1)
	{
		return 1;
	}

	public IEnumerable<CharacterEquipInstanceInfo> _0024ooC()
	{
		return EnumerableEmptyRefs.EmptyEquips;
	}

	public void _0024OoC(CharacterEquipType p1)
	{
	}

	public void _0024poC(CharacterEquipType p1, InstanceBagItem p2)
	{
	}

	public void _0024PoC(CharacterEquipType p1)
	{
	}

	public bool _0024qoC(InstanceBagItem p1, out int p2)
	{
		p2 = int.MinValue;
		return false;
	}

	public void _0024QoC(CharacterEquipType p1, int p2)
	{
	}

	public void _0024RoC(CharacterEquipType p1)
	{
	}

	public bool _0024roC(CharacterEquipType p1, InstanceBagItem p2)
	{
		return false;
	}

	public int _0024soC()
	{
		return 0;
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024SoC()
	{
		return new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
	}

	public InstanceBagItem _0024toC(CharacterEquipType p1)
	{
		return null;
	}

	public void _0024ToC(CharacterEquipType p1, InstanceBagItem p2)
	{
	}

	public void _0024uoC(Action p1)
	{
	}

	public void _0024UoC(Action<CharacterEquipType, int> p1)
	{
	}

	public void _0024voC(Action<CharacterEquipType> p1)
	{
	}

	public CommonActorCompEquipFake(ICommonActorCompOwner p1)
		: base(p1)
	{
	}
}
