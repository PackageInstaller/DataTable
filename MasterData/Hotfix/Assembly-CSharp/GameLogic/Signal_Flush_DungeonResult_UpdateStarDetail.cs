using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;

namespace GameLogic;

public delegate void Signal_Flush_DungeonResult_UpdateStarDetail(UI_DungeonResult.PageLabel labelType, List<GameData_DungeonStar> stars, List<VecInt2> wantedDifficultyReward);
