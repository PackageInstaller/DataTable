using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorEquipDataContainer
{
	CharacterEquipInfo _0024and(CharacterEquipType _1);

	InstanceBagItem _0024And(CharacterEquipType _1);

	IEnumerable<CharacterEquipInfo> _0024bnd();

	void _0024ZMd(CharacterEquipType _1, InstanceBagItem _1);

	void _0024IRC(CharacterEquipType _1, InstanceBagItem _1);

	void _0024jRC(CharacterEquipType _1);
}
