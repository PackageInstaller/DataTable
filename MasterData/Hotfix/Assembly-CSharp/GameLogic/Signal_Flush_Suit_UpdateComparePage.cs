using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;

namespace GameLogic;

public delegate void Signal_Flush_Suit_UpdateComparePage(CompSuitData compDataOwn, CompSuitData compDataSelect, CompSuitGroupData compGroupOwn, CompSuitGroupData compGroupSelect, List<VecInt2> attrOwn, List<VecInt2> attrSelect);
