using System.Collections.Generic;
using GameLogic.UI;

namespace GameLogic;

public delegate void Signal_Flush_SuitStorage_UpdateSuitSorter(List<SortType> listSort, List<string> listText, SortOrder order, int idx);
