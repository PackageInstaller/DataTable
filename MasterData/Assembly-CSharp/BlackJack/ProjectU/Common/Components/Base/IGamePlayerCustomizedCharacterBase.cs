using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCustomizedCharacterBase
{
	bool _0024ePD();

	bool _0024FPD(out int _1);

	IStaticActor _0024EPD(int _1);

	IEnumerable<IStaticActor> _0024fPD();

	bool _0024gPD(out int _1);

	bool _0024GPD(int _1, int _1, bool _1, out int _1);

	bool _0024hPD(int _1, int _1, bool _1, out int _1);

	bool _0024HPD(int _1, long _1, out int _1);

	bool _0024iPD(int _1, CharacterEquipType _1, out int _1);

	bool _0024IPD(int _1, long _1, int _1, out int _1);

	bool _0024jPD(int _1, long _1, out int _1);
}
