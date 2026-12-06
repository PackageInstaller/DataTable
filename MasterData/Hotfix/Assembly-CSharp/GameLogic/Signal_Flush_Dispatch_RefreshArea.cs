using System.Collections.Generic;
using GameLogic.Data;

namespace GameLogic;

public delegate void Signal_Flush_Dispatch_RefreshArea(List<GameData_DispatchArea> areas, List<bool> states);
