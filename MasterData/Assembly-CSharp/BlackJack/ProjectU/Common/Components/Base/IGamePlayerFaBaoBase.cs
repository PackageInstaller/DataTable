using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerFaBaoBase : IGamePlayerFaBaoConditionBase
{
	bool _0024fnD(out int _1);

	bool _0024FnD(out int _1);

	IEnumerable<IFaBaoActor> _0024gnD();

	IFaBaoActor _0024GnD(int _1);

	bool _0024hnD(int _1, out int _1);

	bool _0024HnD(int _1, int _1, out int _1);

	bool _0024inD(int _1, out int _1);

	bool _0024InD(int _1, int _1, out int _1);

	bool _0024jnD(int _1, int _1, out int _1);

	bool _0024JnD(int _1, int _1, int _1, out int _1);

	int _0024knD();

	bool _0024KnD(int _1);

	bool _0024lnD(int _1, int _1, int _1, out int _1);

	IFaBaoActor _0024MnD(int _1);

	Dictionary<int, IFaBaoActor> _0024nnD();

	IEnumerable<FaBaoLinbaoHandBookInfo> _0024LnD();

	IEnumerable<FaBaoLinbaoHandBookInfo> _0024mnD(FaBaoLinbaoType _1);

	bool _0024NnD(int _1);

	int _0024onD(int _1);

	bool _0024OnD(int _1);

	IEnumerable<FaBaoModeLimitOpenInfo> _0024pnD();

	bool _0024PnD(int _1, out int _1);

	bool _0024qnD(Dictionary<int, int> _1, out int _1);
}
