using System.Collections.Generic;
using GameLogic.Data;

namespace GameLogic;

public delegate void Signal_DailyDungeon_RefreshChildData(List<GameData_Dungeon> listBaseData, List<GameData_DungeonGeneral> listDungeonData);
