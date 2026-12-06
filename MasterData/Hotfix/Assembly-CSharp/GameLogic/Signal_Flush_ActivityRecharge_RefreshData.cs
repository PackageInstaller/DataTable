using System.Collections.Generic;
using GameLogic.Data;

namespace GameLogic;

public delegate void Signal_Flush_ActivityRecharge_RefreshData(List<GameData_ActivityShopPayExt> listStage, int prog, int currentPage);
