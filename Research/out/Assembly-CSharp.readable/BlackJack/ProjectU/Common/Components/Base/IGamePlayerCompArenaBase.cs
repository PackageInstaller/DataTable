using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompArenaBase : IGamePlayerComp, IGamePlayerArenaBase
{
	void _0024NHD();

	void _0024rHD(int p1, GameFunctionType p2);

	void _0024RHD(int p1, GameFunctionType p2);

	bool _0024QHD();

	void _0024UHD(ushort p1);

	void _0024YHD(int p1);

	bool _0024ZHD(int p1, int p2, out int p3);

	void _0024aiD(int p1);

	int _0024AiD();

	int _0024biD();

	bool _0024KHD();

	DateTime _0024FHD(int p1, bool p2, int p3);
}
