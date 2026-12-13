using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCustomizedCharacterBase
{
	bool _0024okD();

	bool _0024PkD(out int _1);

	IStaticActor _0024OkD(int _1);

	IEnumerable<IStaticActor> _0024pkD();

	bool _0024qkD(out int _1);

	bool _0024QkD(int _1, int _1, bool _1, out int _1);

	bool _0024rkD(int _1, int _1, bool _1, out int _1);

	bool _0024RkD(int _1, long _1, out int _1);

	bool _0024skD(int _1, CharacterEquipType _1, out int _1);

	bool _0024SkD(int _1, long _1, int _1, out int _1);

	bool _0024tkD(int _1, long _1, out int _1);
}
