using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorEquipDataContainer
{
	CharacterEquipInfo _0024xid(CharacterEquipType _1);

	InstanceBagItem _0024Xid(CharacterEquipType _1);

	IEnumerable<CharacterEquipInfo> _0024yid();

	void _0024Wid(CharacterEquipType _1, InstanceBagItem _1);

	void _0024LnC(CharacterEquipType _1, InstanceBagItem _1);

	void _0024mnC(CharacterEquipType _1);
}
