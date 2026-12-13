using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorStarCrystal
{
	bool _0024tmd(int _1, out int _1);

	bool _0024Tmd(int _1, out int _1, out int _1);

	bool _0024umd(int _1, int _1, out int _1);

	bool _0024Umd(int _1, out int _1);

	bool _0024vmd(int _1, out int _1, out int _1);

	CharacterStarCrystalInfo _0024Vmd();

	bool _0024wmd(int _1, int _1, out int _1);

	int _0024Wmd(int _1);

	bool _0024xmd(int _1, int _1, out int _1);

	int _0024Xmd(int _1);

	Dictionary<PropertiesId, int> _0024ymd();

	bool _0024Ymd(int _1, int _1, out int _1);

	void _0024zmd(int _1);

	bool _0024Zmd(int _1, CharacterStarCrystalCondenseLog _1, out int _1);

	CharacterStarCrystalCondenseLog _0024aMd(int _1);
}
