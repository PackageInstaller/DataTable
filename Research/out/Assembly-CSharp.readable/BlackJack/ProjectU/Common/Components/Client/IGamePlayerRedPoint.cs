using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerRedPoint : IGamePlayerRedPointBase
{
	bool _0024WaD(GameFunctionType p1, int p2 = 0);

	bool _0024xaD(GameFunctionType p1, int p2 = 0, int p3 = 0);

	bool _0024XaD(GameFunctionType p1);

	bool _0024ZaD(GameFunctionType p1, int p2 = 0);

	void _0024yaD(GameFunctionType p1);

	void _0024aAD(GameFunctionType p1);

	void _0024AAD(GameFunctionType p1, int p2, int p3);

	bool _0024bAD(GameFunctionType p1, int p2);

	bool _0024BAD(GameFunctionType p1, int p2, out int p3);

	void _0024cAD(GameFunctionType p1);

	void _0024CAD(GameFunctionType p1, int p2, List<int> p3);

	bool _0024dAD(GameFunctionType p1, int p2);

	bool _0024DAD(GameFunctionType p1, int p2, out List<int> p3);

	bool _0024eAD(GameFunctionType p1, int p2, int p3);

	bool _0024EAD(GameFunctionType p1, int p2, int p3);

	RedPointPersistenceData _0024YaD();

	void _0024zaD(RedPointPersistenceData p1);
}
