using System.Collections.Generic;
using Azur.Gameplay.Core.Net;

namespace Azur.Gameplay.Journey;

public interface IJourneyNetCommands
{
	void ReqJourneySetTrace(int journeyTaskId, bool isTrace, OnNetMsgCallback callback);

	void ReqJourneyReceivePointReward(OnNetMsgCallback callback);

	void ReqJourneyReceiveSpecialReward(IReadOnlyList<int> rewardIds, OnNetMsgCallback callback);

	void ReqJourneyTypeReward(int journeyType);

	void ReqJourneySpecialReward(List<int> param, OnNetMsgCallback callback);
}
