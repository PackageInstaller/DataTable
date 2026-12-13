using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorEquip
{
	bool _0024BLd(CharacterEquipType _1, out int _1);

	bool _0024cLd(CharacterEquipType _1, out int _1);

	bool _0024CLd(InstanceBagItem _1, out int _1);

	void _0024dLd(InstanceBagItem _1);

	CharacterEquipInfo _0024DLd(CharacterEquipType _1);

	IEnumerable<CharacterEquipInfo> _0024eLd();

	InstanceBagItem _0024ELd(CharacterEquipType _1);

	Dictionary<CharacterEquipType, InstanceBagItem> _0024fLd();

	ConfigDataCharacterEquipEnhanceInfo _0024FLd(CharacterEquipType _1);

	ConfigDataCharacterEquipEnhanceInfo _0024gLd(int _1, CharacterEquipType _1);

	bool _0024GLd(CharacterEquipType _1);

	int _0024hLd(CharacterEquipType _1);

	int _0024HLd(CharacterEquipType _1, int _1);

	bool _0024iLd(CharacterEquipType _1, out int _1);

	void _0024ILd(CharacterEquipType _1);

	bool _0024jLd(int _1, out bool _1);

	bool _0024JLd(int _1, out bool _1, out ConfigDataJewelrySuitInfo _1, out List<int> _1, out bool _1);
}
