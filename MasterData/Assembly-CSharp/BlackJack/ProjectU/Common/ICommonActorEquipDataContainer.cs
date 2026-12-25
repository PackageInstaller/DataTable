using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorEquipDataContainer
{
	void _0024dSC(CharacterEquipType p1);

	int _0024DSC(CharacterEquipType p1);

	int _0024eSC();

	InstanceBagItem _0024ESC(CharacterEquipType p1);

	void _0024fSC(CharacterEquipType p1, InstanceBagItem p2);

	CharacterEquipInstanceInfo _0024FSC(CharacterEquipType p1);

	List<CharacterEquipInstanceInfo> _0024gSC();

	Dictionary<CharacterEquipType, InstanceBagItem> _0024GSC();

	void _0024hSC(CharacterEquipType p1, InstanceBagItem p2);

	void _0024HSC(CharacterEquipType p1);

	bool _0024iSC(CharacterEquipType p1, InstanceBagItem p2);
}
