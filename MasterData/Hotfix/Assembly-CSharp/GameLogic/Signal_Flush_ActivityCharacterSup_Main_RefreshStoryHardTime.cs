using System.Collections.Generic;
using GameLogic.Data;

namespace GameLogic;

public delegate void Signal_Flush_ActivityCharacterSup_Main_RefreshStoryHardTime(long start, long end, List<GameData_Dungeon> preDungeons);
