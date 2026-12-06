using System.Collections.Generic;
using GameLogic.UI;

namespace GameLogic;

public delegate void Signal_Flush_DungeonResult_UpdateStarState(UI_DungeonResult.PageLabel labelType, List<int> state, bool showTitle);
