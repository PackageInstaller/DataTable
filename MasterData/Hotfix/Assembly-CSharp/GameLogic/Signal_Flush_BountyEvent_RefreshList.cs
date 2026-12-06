using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_BountyEvent_RefreshList(ProtoData_BountyEvent[] bountyEvents, int dailyTimes, int suitTimes, int animPos);
