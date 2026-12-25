using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerAppoint : IGamePlayerAppointBase
{
	void _0024YTd(int p1, int p2, List<int> p3, DateTime p4, int p5);

	void _0024zTd();

	void _0024ZTd(GameFunctionType p1, bool p2);

	void _0024aud(GameFunctionType p1);

	void _0024Aud(int p1);

	void _0024bud(int p1);

	void _0024Bud();

	void _0024cud(AppointCompleteInfo p1);

	AppointInfo _0024Cud();

	int _0024dud();

	int _0024Dud();

	List<GameFunctionType> _0024eud();

	GameFunctionType _0024Eud();
}
