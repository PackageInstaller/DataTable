using System.Collections.Generic;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_Abyss_RefreshPanel(ProtoData_Abyss_season current, List<ProtoData_Abyss_groupPlayerInfo> playerInfos, int myRank);
