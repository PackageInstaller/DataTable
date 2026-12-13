using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorGodDemon
{
	bool _0024zDC();

	ConfigDataCharacterBaseGodDemonInfo _0024ZDC();

	bool _0024aeC(bool _1, int _1, out int _1);

	int _0024AeC(bool _1, int _1);

	int _0024beC(bool _1, int _1);

	bool _0024BeC(bool _1, out ActorSign _1);

	int _0024ceC(bool _1, List<int> _1 = null);

	int _0024CeC(bool _1, List<int> _1, ActorSign _1);

	bool _0024EeC(bool _1, int _1, int _1, int _1, out int _1);

	int _0024feC(bool _1, int _1, int _1, int _1);

	void _0024FeC(int _1);

	IEnumerable<int> _0024geC();

	int _0024GeC(int _1, int _1, out int _1);

	List<int> _0024deC(bool _1);

	List<int> _0024DeC(bool _1);

	void _0024eeC(bool _1, ActorSign? _1, int? _1);
}
