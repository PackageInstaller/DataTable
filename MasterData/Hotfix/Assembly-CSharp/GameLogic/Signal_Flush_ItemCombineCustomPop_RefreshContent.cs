using System.Collections.Generic;
using GameLogic.Data;

namespace GameLogic;

public delegate void Signal_Flush_ItemCombineCustomPop_RefreshContent(GameData_Item itemData, int count, List<int> listEntry);
