using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerRedPoint : IGamePlayerRedPointBase
{
	bool _0024KUd(GameFunctionType _1, int _1 = 0);

	bool _0024lUd(GameFunctionType _1, int _1 = 0, int _1 = 0);

	bool _0024LUd(GameFunctionType _1);

	bool _0024NUd(GameFunctionType _1, int _1 = 0);

	void _0024mUd(GameFunctionType _1);

	void _0024oUd(GameFunctionType _1);

	void _0024OUd(GameFunctionType _1, int _1, int _1);

	bool _0024pUd(GameFunctionType _1, int _1);

	bool _0024PUd(GameFunctionType _1, int _1, out int _1);

	void _0024qUd(GameFunctionType _1);

	void _0024QUd(GameFunctionType _1, int _1, List<int> _1);

	bool _0024rUd(GameFunctionType _1, int _1);

	bool _0024RUd(GameFunctionType _1, int _1, out List<int> _1);

	bool _0024sUd(GameFunctionType _1, int _1, int _1);

	bool _0024SUd(GameFunctionType _1, int _1, int _1);

	RedPointPersistenceData _0024MUd();

	void _0024nUd(RedPointPersistenceData _1);
}
