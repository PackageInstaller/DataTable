using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompEquipFake : CommonActorCompBase, ICommonActorCompEquip, ICommonActorComp, ICommonActorEquip
{
	public int _0024pnC(CharacterEquipType _1)
	{
		return 1;
	}

	public IEnumerable<CharacterEquipInstanceInfo> _0024PnC()
	{
		return EnumerableEmptyRefs.EmptyEquips;
	}

	public void _0024qnC(CharacterEquipType _1)
	{
	}

	public void _0024QnC(CharacterEquipType _1, InstanceBagItem _1)
	{
	}

	public void _0024rnC(CharacterEquipType _1)
	{
	}

	public bool _0024RnC(InstanceBagItem _1, out int _1)
	{
		_1 = int.MinValue;
		return false;
	}

	public void _0024snC(CharacterEquipType _1, int _1)
	{
	}

	public void _0024tnC(CharacterEquipType _1)
	{
	}

	public bool _0024SnC(CharacterEquipType _1, InstanceBagItem _1)
	{
		return false;
	}

	public int _0024TnC()
	{
		return 0;
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024unC()
	{
		return new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
	}

	public InstanceBagItem _0024UnC(CharacterEquipType _1)
	{
		return null;
	}

	public void _0024vnC(CharacterEquipType _1, InstanceBagItem _1)
	{
	}

	public void _0024VnC(Action _1)
	{
	}

	public void _0024wnC(Action<CharacterEquipType, int> _1)
	{
	}

	public void _0024WnC(Action<CharacterEquipType> _1)
	{
	}

	public CommonActorCompEquipFake(ICommonActorCompOwner _1)
		: base(_1)
	{
	}
}
