using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerAppoint : IGamePlayerAppointBase
{
	void _0024Sod(int _1, int _1, List<int> _1, DateTime _1, int _1);

	void _0024tod();

	void _0024Tod(GameFunctionType _1, bool _1);

	void _0024uod(GameFunctionType _1);

	void _0024Uod(int _1);

	void _0024vod(int _1);

	void _0024Vod();

	void _0024wod(AppointCompleteInfo _1);

	AppointInfo _0024Wod();

	int _0024xod();

	int _0024Xod();

	List<GameFunctionType> _0024yod();

	GameFunctionType _0024Yod();
}
