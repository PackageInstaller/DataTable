using System.Collections.Generic;
using GameLogic.Data;

namespace GameLogic;

public delegate void Signal_Flush_ActivityRecharge_RefreshState(List<GameData_ActivityShopPayExt> listStage, List<int> listState, int prog);
