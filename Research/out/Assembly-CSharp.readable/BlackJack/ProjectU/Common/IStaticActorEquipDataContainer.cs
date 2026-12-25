using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorEquipDataContainer
{
	CharacterEquipInfo _0024cod(CharacterEquipType p1);

	InstanceBagItem _0024Cod(CharacterEquipType p1);

	IEnumerable<CharacterEquipInfo> _0024dod();

	void _0024Bod(CharacterEquipType p1, InstanceBagItem p2);

	void _0024hSC(CharacterEquipType p1, InstanceBagItem p2);

	void _0024HSC(CharacterEquipType p1);
}
