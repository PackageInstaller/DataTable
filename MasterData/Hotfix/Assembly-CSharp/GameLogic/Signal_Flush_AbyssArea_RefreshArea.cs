using System.Collections.Generic;
using GameLogic.Data;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_AbyssArea_RefreshArea(int rank, GameData_AbyssRank abyssRank, List<GameData_AbyssStage> abyssStages, List<ProtoData_NewAbyss_StageRecord> areaInfoList, int chapterId);
