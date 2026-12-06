using System.Collections.Generic;
using GameLogic.Data;

namespace GameLogic;

public delegate void Signal_Flush_ActivityGacha_RefreshPool(int index, List<(GameData_ActivityGachaItem, int)> listItem);
