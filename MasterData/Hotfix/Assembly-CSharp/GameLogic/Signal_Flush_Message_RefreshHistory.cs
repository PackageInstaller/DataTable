using System.Collections.Generic;
using GameLogic.Data;

namespace GameLogic;

public delegate void Signal_Flush_Message_RefreshHistory(Dictionary<int, List<GameData_CharacterSMS>> dictHistory);
