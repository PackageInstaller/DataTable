using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompArenaBase : IGamePlayerComp, IGamePlayerArenaBase
{
	void _0024LGD();

	void _0024pGD(int _1, GameFunctionType _1);

	void _0024PGD(int _1, GameFunctionType _1);

	bool _0024OGD();

	void _0024SGD(ushort _1);

	void _0024WGD(int _1);

	bool _0024XGD(int _1, int _1, out int _1);

	void _0024yGD(int _1);

	int _0024YGD();

	int _0024zGD();

	bool _0024IGD();

	DateTime _0024DGD(int _1, bool _1, int _1);
}
