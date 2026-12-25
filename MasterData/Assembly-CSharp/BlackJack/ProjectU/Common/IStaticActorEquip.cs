using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorEquip
{
	bool _0024DMd(CharacterEquipType p1, out int p2);

	bool _0024eMd(CharacterEquipType p1, out int p2);

	bool _0024EMd(InstanceBagItem p1, out int p2);

	void _0024fMd(InstanceBagItem p1);

	CharacterEquipInfo _0024FMd(CharacterEquipType p1);

	IEnumerable<CharacterEquipInfo> _0024gMd();

	InstanceBagItem _0024GMd(CharacterEquipType p1);

	Dictionary<CharacterEquipType, InstanceBagItem> _0024hMd();

	ConfigDataCharacterEquipEnhanceInfo _0024HMd(CharacterEquipType p1);

	ConfigDataCharacterEquipEnhanceInfo _0024iMd(int p1, CharacterEquipType p2);

	bool _0024IMd(CharacterEquipType p1);

	int _0024jMd(CharacterEquipType p1);

	int _0024JMd(CharacterEquipType p1, int p2);

	bool _0024kMd(CharacterEquipType p1, out int p2);

	void _0024KMd(CharacterEquipType p1);

	bool _0024lMd(int p1, out bool p2);

	bool _0024LMd(int p1, out bool p2, out ConfigDataJewelrySuitInfo p3, out List<int> p4, out bool p5);
}
