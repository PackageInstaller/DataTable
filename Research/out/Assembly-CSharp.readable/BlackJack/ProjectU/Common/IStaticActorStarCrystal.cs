using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorStarCrystal
{
	bool _0024vnd(int p1, out int p2);

	bool _0024Vnd(int p1, out int p2, out int p3);

	bool _0024wnd(int p1, int p2, out int p3);

	bool _0024Wnd(int p1, out int p2);

	bool _0024xnd(int p1, out int p2, out int p3);

	CharacterStarCrystalInfo _0024Xnd();

	bool _0024ynd(int p1, int p2, out int p3);

	int _0024Ynd(int p1);

	bool _0024znd(int p1, int p2, out int p3);

	int _0024Znd(int p1);

	Dictionary<PropertiesId, int> _0024aNd();

	bool _0024ANd(int p1, int p2, out int p3);

	void _0024bNd(int p1);

	bool _0024BNd(int p1, CharacterStarCrystalCondenseLog p2, out int p3);

	CharacterStarCrystalCondenseLog _0024cNd(int p1);
}
