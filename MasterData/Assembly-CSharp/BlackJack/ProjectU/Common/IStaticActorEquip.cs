using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorEquip
{
	bool _0024zGd(CharacterEquipType _1, out int _1);

	bool _0024ZGd(CharacterEquipType _1, out int _1);

	bool _0024ahd(InstanceBagItem _1, out int _1);

	void _0024Ahd(InstanceBagItem _1);

	CharacterEquipInfo _0024bhd(CharacterEquipType _1);

	IEnumerable<CharacterEquipInfo> _0024Bhd();

	InstanceBagItem _0024chd(CharacterEquipType _1);

	Dictionary<CharacterEquipType, InstanceBagItem> _0024Chd();

	ConfigDataCharacterEquipEnhanceInfo _0024dhd(CharacterEquipType _1);

	ConfigDataCharacterEquipEnhanceInfo _0024Dhd(int _1, CharacterEquipType _1);

	bool _0024ehd(CharacterEquipType _1);

	int _0024Ehd(CharacterEquipType _1);

	int _0024fhd(CharacterEquipType _1, int _1);

	bool _0024Fhd(CharacterEquipType _1, out int _1);

	void _0024ghd(CharacterEquipType _1);

	bool _0024Ghd(int _1, out bool _1);

	bool _0024hhd(int _1, out bool _1, out ConfigDataJewelrySuitInfo _1, out List<int> _1, out bool _1);
}
