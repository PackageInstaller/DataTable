using System.Collections.Generic;
using GameLogic.Data;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_AbyssGroupInfo_RefreshPanel(List<ProtoData_Abyss_groupPlayerInfo> playerDataList, GameData_AbyssRank abyssRank);
