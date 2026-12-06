using System.Collections.Generic;

namespace GameLogic;

public delegate void Signal_Flush_DamageStatistics_RefreshData(List<(Character, long)> listStatistics);
