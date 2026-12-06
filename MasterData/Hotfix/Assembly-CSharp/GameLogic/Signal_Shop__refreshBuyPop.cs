using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;

namespace GameLogic;

public delegate void Signal_Shop__refreshBuyPop(CSV_shop shop, List<VecInt2> showItemList, int limit, int usedCount);
