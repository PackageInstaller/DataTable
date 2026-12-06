using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic;

public delegate void Signal_Flush_Archive_RefreshFile(Buddy buddy, List<CompArchiveReward> listReward);
