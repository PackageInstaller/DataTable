using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompDelegateMissionBase : IGamePlayerComp, IGamePlayerDelegateMissionBase
{
	event Action<int> EventOnAddNewUnlockDelegateMission;

	bool _0024DrD(ConfigDataDelegateMissionInfo p1);

	void _0024XQD(int p1);

	IEnumerable<int> _0024ZQD();

	void _0024arD(int p1);

	bool _0024ArD(int p1);

	bool _0024brD(int p1, bool p2 = false);

	bool _0024OrD(int p1, out int p2);

	bool _0024prD(int p1, out int p2);

	bool _0024PrD(int p1, out int p2);

	void _0024qrD();

	void _0024QrD();

	bool _0024rrD(int p1, out int p2);

	void _0024RrD(int p1);
}
