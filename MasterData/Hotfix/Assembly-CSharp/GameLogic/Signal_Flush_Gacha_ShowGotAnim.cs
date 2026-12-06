using System;
using System.Collections.Generic;
using App.GameLogic.Controller;

namespace GameLogic;

public delegate void Signal_Flush_Gacha_ShowGotAnim(List<GachaCardInfo> gachaCardInfos, int coinId, int count, Action action);
