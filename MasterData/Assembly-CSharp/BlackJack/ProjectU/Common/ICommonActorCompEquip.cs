using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorCompEquip : ICommonActorComp, ICommonActorEquip
{
	IEnumerable<CharacterEquipInstanceInfo> _0024PnC();

	void _0024qnC(CharacterEquipType _1);

	void _0024QnC(CharacterEquipType _1, InstanceBagItem _1);

	void _0024rnC(CharacterEquipType _1);

	bool _0024RnC(InstanceBagItem _1, out int _1);

	void _0024snC(CharacterEquipType _1, int _1);

	bool _0024SnC(CharacterEquipType _1, InstanceBagItem _1);

	void _0024tnC(CharacterEquipType _1);

	int _0024TnC();

	Dictionary<CharacterEquipType, InstanceBagItem> _0024unC();

	InstanceBagItem _0024UnC(CharacterEquipType _1);

	void _0024vnC(CharacterEquipType _1, InstanceBagItem _1);

	void _0024VnC(Action _1);

	void _0024wnC(Action<CharacterEquipType, int> _1);

	void _0024WnC(Action<CharacterEquipType> _1);
}
