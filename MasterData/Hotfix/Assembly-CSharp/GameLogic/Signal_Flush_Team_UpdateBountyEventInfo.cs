using GameLogic.Data;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_Team_UpdateBountyEventInfo(GameData_Dungeon dungeonData, ProtoData_BountyEvent protoData, bool limited);
