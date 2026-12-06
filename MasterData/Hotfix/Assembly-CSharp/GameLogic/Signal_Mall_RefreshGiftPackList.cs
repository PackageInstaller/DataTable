using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule.DataCache;

namespace GameLogic;

public delegate void Signal_Mall_RefreshGiftPackList(int shopId, List<CSV_shop> listItem, Dictionary<int, int> dictBoughtCount);
