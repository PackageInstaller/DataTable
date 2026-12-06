using System.Collections.Generic;
using GameLogic.Helper;

namespace GameLogic;

public delegate void Signal_Flush_TipMergeResult_RefreshExtraAttr(List<VecInt2> oldAttrs, List<VecInt2> newAttrs);
