using GameLogic.Data;
using GameLogic.GameModules.MessageModule;

namespace GameLogic;

public delegate void Signal_Flush_ActivityConsume_Task_RefreshTaskInfo(GameData_TaskActivity taskActivity, CommonActivityData activity);
