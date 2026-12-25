using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorCompEquip : ICommonActorComp, ICommonActorEquip
{
	IEnumerable<CharacterEquipInstanceInfo> _0024ooC();

	void _0024OoC(CharacterEquipType p1);

	void _0024poC(CharacterEquipType p1, InstanceBagItem p2);

	void _0024PoC(CharacterEquipType p1);

	bool _0024qoC(InstanceBagItem p1, out int p2);

	void _0024QoC(CharacterEquipType p1, int p2);

	bool _0024roC(CharacterEquipType p1, InstanceBagItem p2);

	void _0024RoC(CharacterEquipType p1);

	int _0024soC();

	Dictionary<CharacterEquipType, InstanceBagItem> _0024SoC();

	InstanceBagItem _0024toC(CharacterEquipType p1);

	void _0024ToC(CharacterEquipType p1, InstanceBagItem p2);

	void _0024uoC(Action p1);

	void _0024UoC(Action<CharacterEquipType, int> p1);

	void _0024voC(Action<CharacterEquipType> p1);
}
