using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;

namespace GameLogic;

public delegate void Signal_Flush_Team_UpdateTeam(CompTeammateData[] arrCompData, List<int> listWeak, bool reach, bool weak, bool auto);
