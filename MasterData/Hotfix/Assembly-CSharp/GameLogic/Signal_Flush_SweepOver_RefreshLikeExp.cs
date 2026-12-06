using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic;

public delegate void Signal_Flush_SweepOver_RefreshLikeExp(List<Buddy> listBuddy, List<(int, int)> likeRes);
