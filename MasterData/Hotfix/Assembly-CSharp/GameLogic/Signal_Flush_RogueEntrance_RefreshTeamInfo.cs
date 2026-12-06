using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;

namespace GameLogic;

public delegate void Signal_Flush_RogueEntrance_RefreshTeamInfo(List<CompTeammateData> listCompTeam, CompTeammateData assist, bool reach, bool adapted);
