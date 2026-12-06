using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule.DataCache;

namespace GameLogic;

public delegate void Signal_Mall_RefreshRechargePage(List<CSV_shopPay> rechargeList, List<int> firstPayList);
