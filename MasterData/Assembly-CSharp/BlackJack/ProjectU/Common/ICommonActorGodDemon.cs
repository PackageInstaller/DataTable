using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorGodDemon
{
	bool _0024QjC();

	ConfigDataCharacterBaseGodDemonInfo _0024rjC();

	bool _0024RjC(bool p1, int p2, out int p3);

	int _0024sjC(bool p1, int p2);

	int _0024SjC(bool p1, int p2);

	bool _0024tjC(bool p1, out ActorSign p2);

	int _0024TjC(bool p1, List<int> p2 = null);

	int _0024ujC(bool p1, List<int> p2, ActorSign p3);

	bool _0024wjC(bool p1, int p2, int p3, int p4, out int p5);

	int _0024WjC(bool p1, int p2, int p3, int p4);

	void _0024xjC(int p1);

	IEnumerable<int> _0024XjC();

	int _0024yjC(int p1, int p2, out int p3);

	List<int> _0024UjC(bool p1);

	List<int> _0024vjC(bool p1);

	void _0024CIe(bool p1, ActorSign? p2, int? p3, Dictionary<ActorSign, int> p4 = null, int? p5 = null);
}
