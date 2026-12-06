using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;

namespace GameLogic;

public delegate void Signal_Flush_ActivityCharacterSup_Task_RefreshDailyInfo(List<GameData_ActivityTaskScore> listTaskScore, CommonActivityData activity);
