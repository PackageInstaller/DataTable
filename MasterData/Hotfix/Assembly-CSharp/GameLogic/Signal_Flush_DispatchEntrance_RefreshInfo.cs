using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;

namespace GameLogic;

public delegate void Signal_Flush_DispatchEntrance_RefreshInfo(CompDispatch data, List<GameData_DispatchCondition> listCond);
