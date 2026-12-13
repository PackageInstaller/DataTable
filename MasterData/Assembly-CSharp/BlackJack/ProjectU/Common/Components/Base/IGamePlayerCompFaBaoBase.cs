using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompFaBaoBase : IGamePlayerComp, IGamePlayerFaBaoBase, IGamePlayerFaBaoConditionBase
{
	event Action EventOnFaBaoCompInitEnd;

	FaBaoLinbaoHandBookInfo _0024HSD(int _1);

	void _0024MSD(List<int> _1, ref List<int> _1);

	bool _0024nSD(int _1, out int _1);

	bool _0024NSD(int _1, int _1);

	ConfigDataFaBaoCarry _0024oSD();

	void _0024iSD(int _1);

	void _0024OSD(int _1, int _1);

	void _0024pSD(int _1, int _1);

	void _0024ISD(int _1, int _1);

	void _0024jSD(int _1);

	void _0024JSD();

	void _0024kSD(int _1, int _1);

	void _0024KSD(int _1, int _1);

	void _0024lSD(int _1, int _1, int _1);

	void _0024LSD(int _1, int _1, int _1);

	void _0024iwd(int _1, int _1);

	void _0024mSD();
}
