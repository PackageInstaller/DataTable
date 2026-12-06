using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;

namespace GameLogic;

public delegate void Signal_Task_InitPageData(TaskPageType taskPageType, List<TaskData> listTaskDatas);
