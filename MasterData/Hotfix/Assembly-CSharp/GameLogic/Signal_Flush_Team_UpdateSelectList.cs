using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic;

public delegate void Signal_Flush_Team_UpdateSelectList(List<Buddy> buddies, List<int> listLock, List<int> listUsed, bool show);
