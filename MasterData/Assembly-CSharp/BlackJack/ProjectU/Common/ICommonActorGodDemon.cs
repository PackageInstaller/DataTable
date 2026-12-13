using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorGodDemon
{
	bool _0024UiC();

	ConfigDataCharacterBaseGodDemonInfo _0024viC();

	bool _0024ViC(bool _1, int _1, out int _1);

	int _0024wiC(bool _1, int _1);

	int _0024WiC(bool _1, int _1);

	bool _0024xiC(bool _1, out ActorSign _1);

	int _0024XiC(bool _1, List<int> _1 = null);

	int _0024yiC(bool _1, List<int> _1, ActorSign _1);

	bool _0024aIC(bool _1, int _1, int _1, int _1, out int _1);

	int _0024AIC(bool _1, int _1, int _1, int _1);

	void _0024bIC(int _1);

	IEnumerable<int> _0024BIC();

	int _0024cIC(int _1, int _1, out int _1);

	List<int> _0024YiC(bool _1);

	List<int> _0024ziC(bool _1);

	void _0024ZiC(bool _1, ActorSign? _1, int? _1);
}
