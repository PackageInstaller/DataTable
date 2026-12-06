using GameLogic.GameModules.MessageModule;

namespace GameLogic;

public delegate void Signal_Flush_SuitStorage_UpdateWearData(CompSuitData suitData, CompSuitGroupData groupData, bool wear, bool canOperate);
