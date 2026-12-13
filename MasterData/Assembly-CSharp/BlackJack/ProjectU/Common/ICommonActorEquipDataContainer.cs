using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorEquipDataContainer
{
	void _0024HnC(CharacterEquipType _1);

	int _0024inC(CharacterEquipType _1);

	int _0024InC();

	InstanceBagItem _0024jnC(CharacterEquipType _1);

	void _0024JnC(CharacterEquipType _1, InstanceBagItem _1);

	CharacterEquipInstanceInfo _0024knC(CharacterEquipType _1);

	List<CharacterEquipInstanceInfo> _0024KnC();

	Dictionary<CharacterEquipType, InstanceBagItem> _0024lnC();

	void _0024LnC(CharacterEquipType _1, InstanceBagItem _1);

	void _0024mnC(CharacterEquipType _1);

	bool _0024MnC(CharacterEquipType _1, InstanceBagItem _1);
}
