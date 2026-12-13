using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerRedPoint : IGamePlayerRedPointBase
{
	bool _0024Uzd(GameFunctionType _1, int _1 = 0);

	bool _0024vzd(GameFunctionType _1, int _1 = 0, int _1 = 0);

	bool _0024Vzd(GameFunctionType _1);

	bool _0024Xzd(GameFunctionType _1, int _1 = 0);

	void _0024wzd(GameFunctionType _1);

	void _0024yzd(GameFunctionType _1);

	void _0024Yzd(GameFunctionType _1, int _1, int _1);

	bool _0024zzd(GameFunctionType _1, int _1);

	bool _0024Zzd(GameFunctionType _1, int _1, out int _1);

	void _0024aZd(GameFunctionType _1);

	void _0024AZd(GameFunctionType _1, int _1, List<int> _1);

	bool _0024bZd(GameFunctionType _1, int _1);

	bool _0024BZd(GameFunctionType _1, int _1, out List<int> _1);

	bool _0024cZd(GameFunctionType _1, int _1, int _1);

	bool _0024CZd(GameFunctionType _1, int _1, int _1);

	RedPointPersistenceData _0024Wzd();

	void _0024xzd(RedPointPersistenceData _1);
}
