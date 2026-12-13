using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum WayPointEventFuncType
{
	[OriginalName("WayPointEventFuncType_Unknow")]
	WayPointEventFuncType_Unknow,
	[OriginalName("WayPointEventFuncType_Battle")]
	WayPointEventFuncType_Battle,
	[OriginalName("WayPointEventFuncType_Dialog")]
	WayPointEventFuncType_Dialog,
	[OriginalName("WayPointEventFuncType_Monster")]
	WayPointEventFuncType_Monster,
	[OriginalName("WayPointEventFuncType_DirectBattle")]
	WayPointEventFuncType_DirectBattle,
	[OriginalName("WayPointEventFuncType_TreasureBox")]
	WayPointEventFuncType_TreasureBox,
	[OriginalName("WayPointEventFuncType_Transfer")]
	WayPointEventFuncType_Transfer,
	[OriginalName("WayPointEventFuncType_TransferWayPoint")]
	WayPointEventFuncType_TransferWayPoint
}
