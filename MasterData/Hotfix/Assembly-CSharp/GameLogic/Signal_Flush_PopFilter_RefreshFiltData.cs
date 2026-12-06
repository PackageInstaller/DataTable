using System.Collections.Generic;
using GameLogic.UI;

namespace GameLogic;

public delegate void Signal_Flush_PopFilter_RefreshFiltData(Dictionary<FiltType, List<int>> dictFiltType);
