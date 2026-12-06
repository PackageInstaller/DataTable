using System;
using System.Collections.Generic;
using GameLogic.Helper;

namespace GameLogic;

public delegate void Signal_Flush_ExchangeItem_RefreshUI(List<VecInt2> costList, VecInt2 exchangeItem, string limitStr, Action sureAction);
