using System.Collections.Generic;
using GameLogic.Data;

namespace GameLogic;

public delegate void Signal_Flush_CircuitActivity_RefreshChapter(List<GameData_Circuit> circuits, List<int> states);
