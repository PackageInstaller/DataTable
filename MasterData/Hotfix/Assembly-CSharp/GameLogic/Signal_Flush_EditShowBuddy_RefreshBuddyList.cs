using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic;

public delegate void Signal_Flush_EditShowBuddy_RefreshBuddyList(List<Buddy> collection, int[] shows);
