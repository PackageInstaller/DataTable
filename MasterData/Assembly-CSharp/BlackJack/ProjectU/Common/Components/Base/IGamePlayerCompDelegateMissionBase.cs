using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompDelegateMissionBase : IGamePlayerComp, IGamePlayerDelegateMissionBase
{
	event Action<int> EventOnAddNewUnlockDelegateMission;

	bool _0024LKD(ConfigDataDelegateMissionInfo _1);

	void _0024FKD(int _1);

	IEnumerable<int> _0024HKD();

	void _0024iKD(int _1);

	bool _0024IKD(int _1);

	bool _0024jKD(int _1, bool _1 = false);

	bool _0024WKD(int _1, out int _1);

	bool _0024xKD(int _1, out int _1);

	bool _0024XKD(int _1, out int _1);

	void _0024yKD();

	void _0024YKD();

	bool _0024zKD(int _1, out int _1);

	void _0024ZKD(int _1);
}
