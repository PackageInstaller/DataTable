using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerDelegateMission : IGamePlayerDelegateMissionBase
{
	IEnumerable<int> _0024xwd(DistrictType p1);

	void _0024Xwd(PendingDelegateMissionInfo p1);

	void _0024ywd(ProcessingDelegateMissionInfo p1);

	void _0024Ywd(WaitCooperateDelegateMissionInfo p1);

	void _0024zwd(int p1);

	void _0024Zwd(int p1);

	void _0024Vwd(int p1, DateTime p2);

	void _0024wwd(ProcessingDelegateMissionInfo p1);

	void _0024Wwd(int p1, bool p2);
}
