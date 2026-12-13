using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorCompEquip : ICommonActorComp, ICommonActorEquip
{
	IEnumerable<CharacterEquipInstanceInfo> _0024tIC();

	void _0024TIC(CharacterEquipType _1);

	void _0024uIC(CharacterEquipType _1, InstanceBagItem _1);

	void _0024UIC(CharacterEquipType _1);

	bool _0024vIC(InstanceBagItem _1, out int _1);

	void _0024VIC(CharacterEquipType _1, int _1);

	bool _0024wIC(CharacterEquipType _1, InstanceBagItem _1);

	void _0024WIC(CharacterEquipType _1);

	int _0024xIC();

	Dictionary<CharacterEquipType, InstanceBagItem> _0024XIC();

	InstanceBagItem _0024yIC(CharacterEquipType _1);

	void _0024YIC(CharacterEquipType _1, InstanceBagItem _1);

	void _0024zIC(Action _1);

	void _0024ZIC(Action<CharacterEquipType, int> _1);

	void _0024ajC(Action<CharacterEquipType> _1);
}
