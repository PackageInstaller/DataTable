using System.Collections.Generic;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_AbyssMap_RefreshMap(int seasonId, List<ProtoData_NewAbyss_StageRecord> areaInfoList);
