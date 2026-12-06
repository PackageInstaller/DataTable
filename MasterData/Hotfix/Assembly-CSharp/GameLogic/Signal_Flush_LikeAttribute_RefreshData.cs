using System.Collections.Generic;
using GameLogic.Helper;

namespace GameLogic;

public delegate void Signal_Flush_LikeAttribute_RefreshData(List<VecInt2> listNext, List<VecInt2> listAll, bool full);
