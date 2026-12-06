using System.Collections.Generic;
using GameLogic.UI;

namespace GameLogic;

public delegate void Signal_Flush_Friend_UpdateFriendSort(int page, List<SortType> listSort, List<string> listText, SortOrder order, int idx);
