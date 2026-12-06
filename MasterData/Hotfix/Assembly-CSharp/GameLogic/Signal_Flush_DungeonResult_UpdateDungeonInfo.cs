using GameLogic.Data;
using GameLogic.UI;

namespace GameLogic;

public delegate void Signal_Flush_DungeonResult_UpdateDungeonInfo(UI_DungeonResult.PageLabel labelType, GameData_Dungeon dungeonData, bool mainLine);
