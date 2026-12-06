using System.Collections.Generic;
using GameLogic.Data;

namespace GameLogic;

public delegate void Signal_Flush_Gacha_InitHistoryData(GameData_GachaDetail gachaDetail, List<GachaHistory> list);
