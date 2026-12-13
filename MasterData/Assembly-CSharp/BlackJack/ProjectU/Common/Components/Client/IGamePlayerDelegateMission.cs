using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerDelegateMission : IGamePlayerDelegateMissionBase
{
	IEnumerable<int> _0024vvd(DistrictType _1);

	void _0024Vvd(PendingDelegateMissionInfo _1);

	void _0024wvd(ProcessingDelegateMissionInfo _1);

	void _0024Wvd(WaitCooperateDelegateMissionInfo _1);

	void _0024xvd(int _1);

	void _0024Xvd(int _1);

	void _0024Tvd(int _1, DateTime _1);

	void _0024uvd(ProcessingDelegateMissionInfo _1);

	void _0024Uvd(int _1, bool _1);
}
