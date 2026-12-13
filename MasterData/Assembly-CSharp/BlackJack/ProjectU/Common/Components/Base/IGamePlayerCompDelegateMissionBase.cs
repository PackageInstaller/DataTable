using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompDelegateMissionBase : IGamePlayerComp, IGamePlayerDelegateMissionBase
{
	event Action<int> EventOnAddNewUnlockDelegateMission;

	bool _0024BqD(ConfigDataDelegateMissionInfo _1);

	void _0024VPD(int _1);

	IEnumerable<int> _0024XPD();

	void _0024yPD(int _1);

	bool _0024YPD(int _1);

	bool _0024zPD(int _1, bool _1 = false);

	bool _0024MqD(int _1, out int _1);

	bool _0024nqD(int _1, out int _1);

	bool _0024NqD(int _1, out int _1);

	void _0024oqD();

	void _0024OqD();

	bool _0024pqD(int _1, out int _1);

	void _0024PqD(int _1);
}
