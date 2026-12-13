using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerDelegateMission : IGamePlayerDelegateMissionBase
{
	IEnumerable<int> _0024rQd(DistrictType _1);

	void _0024RQd(PendingDelegateMissionInfo _1);

	void _0024sQd(ProcessingDelegateMissionInfo _1);

	void _0024SQd(WaitCooperateDelegateMissionInfo _1);

	void _0024tQd(int _1);

	void _0024TQd(int _1);

	void _0024PQd(int _1, DateTime _1);

	void _0024qQd(ProcessingDelegateMissionInfo _1);

	void _0024QQd(int _1, bool _1);
}
