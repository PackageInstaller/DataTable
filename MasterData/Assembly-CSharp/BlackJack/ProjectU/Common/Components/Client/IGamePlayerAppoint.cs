using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerAppoint : IGamePlayerAppointBase
{
	void _0024WSd(int _1, int _1, List<int> _1, DateTime _1, int _1);

	void _0024xSd();

	void _0024XSd(GameFunctionType _1, bool _1);

	void _0024ySd(GameFunctionType _1);

	void _0024YSd(int _1);

	void _0024zSd(int _1);

	void _0024ZSd();

	void _0024atd(AppointCompleteInfo _1);

	AppointInfo _0024Atd();

	int _0024btd();

	int _0024Btd();

	List<GameFunctionType> _0024ctd();

	GameFunctionType _0024Ctd();
}
