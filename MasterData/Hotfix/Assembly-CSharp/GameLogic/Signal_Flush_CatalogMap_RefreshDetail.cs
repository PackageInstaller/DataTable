using System.Collections.Generic;
using GameLogic.Data;

namespace GameLogic;

public delegate void Signal_Flush_CatalogMap_RefreshDetail(GameData_CatalogMap mapData, Dictionary<string, List<(int, string, string)>> dictContext);
