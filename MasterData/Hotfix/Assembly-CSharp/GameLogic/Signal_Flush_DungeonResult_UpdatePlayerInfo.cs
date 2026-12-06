using GameLogic.Data;
using GameLogic.UI;

namespace GameLogic;

public delegate void Signal_Flush_DungeonResult_UpdatePlayerInfo(UI_DungeonResult.PageLabel page, GameData_Portrait portraitData, GameData_Portrait boxData);
