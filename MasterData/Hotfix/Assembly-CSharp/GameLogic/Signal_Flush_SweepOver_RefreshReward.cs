using System.Collections.Generic;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_SweepOver_RefreshReward(List<ProtoData_Item> listFirstItem, List<ProtoData_Item> listCommonItem, List<ProtoData_Item> listEffectItem, List<ProtoData_Item> listExtraItem, List<ProtoData_Item> listStarItem);
