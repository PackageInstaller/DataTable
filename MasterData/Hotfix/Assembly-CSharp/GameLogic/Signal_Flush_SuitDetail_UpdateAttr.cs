using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic;

public delegate void Signal_Flush_SuitDetail_UpdateAttr(CompSuitData[] arrSuitData, Buddy buddy, List<CompSuitGroupData> arrSuitGroupData);
