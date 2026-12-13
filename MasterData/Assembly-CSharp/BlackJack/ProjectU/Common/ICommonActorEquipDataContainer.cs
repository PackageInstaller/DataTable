using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorEquipDataContainer
{
	void _0024ERC(CharacterEquipType _1);

	int _0024fRC(CharacterEquipType _1);

	int _0024FRC();

	InstanceBagItem _0024gRC(CharacterEquipType _1);

	void _0024GRC(CharacterEquipType _1, InstanceBagItem _1);

	CharacterEquipInstanceInfo _0024hRC(CharacterEquipType _1);

	List<CharacterEquipInstanceInfo> _0024HRC();

	Dictionary<CharacterEquipType, InstanceBagItem> _0024iRC();

	void _0024IRC(CharacterEquipType _1, InstanceBagItem _1);

	void _0024jRC(CharacterEquipType _1);

	bool _0024JRC(CharacterEquipType _1, InstanceBagItem _1);
}
