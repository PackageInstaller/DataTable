using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerOldWorldClassicBase
{
	bool _0024RDe();

	bool _0024sDe();

	void _0024SDe(out List<ItemInfo> p1, out int p2, out int p3);

	bool _0024tDe(GameFunctionType p1, out int p2);

	bool _0024TDe(out int p1);
}
