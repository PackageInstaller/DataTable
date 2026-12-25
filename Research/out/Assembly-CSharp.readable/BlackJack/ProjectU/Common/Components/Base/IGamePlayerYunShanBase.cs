using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerYunShanBase
{
	bool _0024zGe(int p1);

	bool _0024FGD(int p1, int p2);

	bool _0024ZGe(int p1, out int p2);

	IEnumerable<IStaticActor> _0024ahe(int p1);

	bool _0024Ahe(int p1, out int p2);

	bool _0024bhe(int p1, YunShanEventBattleParam p2, out int p3);

	void _0024Bhe(int p1, out int p2, out int p3);

	bool _0024che(int p1, int p2, ushort p3, int p4, out int p5);

	bool _0024Che(int p1, int p2, ushort p3, out int p4);

	bool _0024dhe(int p1, int p2, bool p3, int p4, out int p5);

	bool _0024Dhe(int p1, int p2, bool p3, int p4, out int p5);

	bool _0024ehe(int p1, out int p2);

	bool _0024Ehe(int p1, out int p2);

	bool _0024fhe(int p1, int p2);

	bool _0024Fhe(int p1, RefineDemonFireLevel p2);

	List<int> _0024ghe(int p1);

	int _0024Ghe(int p1);

	ConfigDataRefineDemonOrderDispatchInfo _0024hhe(int p1);

	bool _0024Hhe(int p1, out int p2);
}
