using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic;

public delegate void Signal_Flush_DungeonResult_UpdateBuddyLikeExp(UI_DungeonResult.PageLabel labelType, List<Buddy> listBuddy, List<(int, int)> likeRes);
