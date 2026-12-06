using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic;

public delegate void Signal_Flush_Suit_UpdateAttr(CompSuitData[] arrSuitData, Buddy buddy, AnimDir dir);
