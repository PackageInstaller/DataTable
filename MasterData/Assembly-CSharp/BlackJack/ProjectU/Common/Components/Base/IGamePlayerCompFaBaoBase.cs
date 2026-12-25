using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompFaBaoBase : IGamePlayerComp, IGamePlayerFaBaoBase, IGamePlayerFaBaoConditionBase
{
	event Action EventOnFaBaoCompInitEnd;

	FaBaoLinbaoHandBookInfo _0024JTD(int p1);

	void _0024OTD(List<int> p1, ref List<int> p2);

	bool _0024pTD(int p1, out int p2);

	bool _0024PTD(int p1, int p2);

	ConfigDataFaBaoCarry _0024qTD();

	void _0024kTD(int p1);

	void _0024QTD(int p1, int p2);

	void _0024rTD(int p1, int p2);

	void _0024KTD(int p1, int p2);

	void _0024lTD(int p1);

	void _0024LTD();

	void _0024mTD(int p1, int p2);

	void _0024MTD(int p1, int p2);

	void _0024nTD(int p1, int p2, int p3);

	void _0024NTD(int p1, int p2, int p3);

	void _0024kxd(int p1, int p2);

	void _0024oTD();
}
