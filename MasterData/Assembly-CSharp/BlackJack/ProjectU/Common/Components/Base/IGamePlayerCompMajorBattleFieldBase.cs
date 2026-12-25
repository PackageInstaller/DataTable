using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompMajorBattleFieldBase : IGamePlayerComp, IGamePlayerMajorBattleFieldBase
{
	bool _0024Sie(int p1, out int p2);

	bool _0024QOE(int p1, bool p2, out int p3);

	bool _0024rOE(int p1, int p2, int p3, out int p4);

	bool _0024tie(int p1, int p2, bool p3, out int p4);

	bool _0024Tie(int p1, int p2, out int p3);

	bool _0024uie(int p1, int p2, int p3, out int p4);

	long _0024Qie(int p1, int p2);

	List<int> _0024rie(int p1, int p2);

	bool _0024Uie(int p1, int p2, out int p3);

	bool _0024vie(int p1, int p2, int p3, bool p4, out int p5);

	bool _0024Vie(int p1, int p2, int p3, out int p4);

	bool _0024wie(int p1, int p2, bool p3, out int p4);

	bool _0024Wie(int p1, int p2, int p3, out int p4);

	IEnumerable<IStaticActor> _0024Rie(int p1, int p2);

	IStaticActor _0024sie(int p1, int p2, int p3);
}
