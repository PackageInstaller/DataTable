using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerAppointBase
{
	bool _0024ThD(int p1, int p2, List<int> p3, out int p4);

	bool _0024uhD(out int p1);

	bool _0024UhD(GameFunctionType p1, bool p2, out int p3);

	bool _0024vhD(GameFunctionType p1, out int p2);

	bool _0024VhD(int p1, out int p2);

	bool _0024whD(int p1, out int p2);

	GameFunctionType _0024WhD(GameFunctionType p1);

	int _0024xhD(GameFunctionType p1);

	int _0024XhD(GameFunctionType p1);

	int _0024yhD(int p1);
}
