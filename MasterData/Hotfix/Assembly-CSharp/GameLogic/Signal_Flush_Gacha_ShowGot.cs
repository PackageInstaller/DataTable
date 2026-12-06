using System.Collections.Generic;
using App.GameLogic.Controller;

namespace GameLogic;

public delegate void Signal_Flush_Gacha_ShowGot(List<GachaCardInfo> gachaCardInfos, int poolId, int coinId, int count);
