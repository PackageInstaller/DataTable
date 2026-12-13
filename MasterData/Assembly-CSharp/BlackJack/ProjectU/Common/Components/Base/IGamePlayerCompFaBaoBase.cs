using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompFaBaoBase : IGamePlayerComp, IGamePlayerFaBaoBase, IGamePlayerFaBaoConditionBase
{
	event Action EventOnFaBaoCompInitEnd;

	FaBaoLinbaoHandBookInfo _0024RnD(int _1);

	void _0024WnD(List<int> _1, ref List<int> _1);

	bool _0024xnD(int _1, out int _1);

	bool _0024XnD(int _1, int _1);

	ConfigDataFaBaoCarry _0024ynD();

	void _0024snD(int _1);

	void _0024YnD(int _1, int _1);

	void _0024znD(int _1, int _1);

	void _0024SnD(int _1, int _1);

	void _0024tnD(int _1);

	void _0024TnD();

	void _0024unD(int _1, int _1);

	void _0024UnD(int _1, int _1);

	void _0024vnD(int _1, int _1, int _1);

	void _0024VnD(int _1, int _1, int _1);

	void _0024eRd(int _1, int _1);

	void _0024wnD();
}
