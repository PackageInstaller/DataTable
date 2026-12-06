using System.Collections.Generic;
using GameLogic.Helper;
using GameLogic.UI;

namespace GameLogic;

public delegate void Signal_Flush_DungeonResult_UpdateStatistics(UI_DungeonResult.PageLabel labelType, List<VecFloat2> listStatistics);
