using GameLogic.UI;

namespace GameLogic;

public delegate void Signal_Flush_DungeonResult_UpdateState(UI_DungeonResult.PageLabel labelType, bool canQuit, bool canNext, bool canRetry);
