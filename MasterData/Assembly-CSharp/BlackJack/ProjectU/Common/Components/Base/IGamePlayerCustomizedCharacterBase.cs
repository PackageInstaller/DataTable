using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCustomizedCharacterBase
{
	bool _0024gQD();

	bool _0024HQD(out int p1);

	IStaticActor _0024GQD(int p1);

	IEnumerable<IStaticActor> _0024hQD();

	bool _0024iQD(out int p1);

	bool _0024IQD(int p1, int p2, bool p3, out int p4);

	bool _0024jQD(int p1, int p2, bool p3, out int p4);

	bool _0024JQD(int p1, long p2, out int p3);

	bool _0024kQD(int p1, CharacterEquipType p2, out int p3);

	bool _0024KQD(int p1, long p2, int p3, out int p4);

	bool _0024lQD(int p1, long p2, out int p3);
}
