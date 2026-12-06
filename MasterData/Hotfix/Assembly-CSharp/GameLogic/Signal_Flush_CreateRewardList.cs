using System.Collections.Generic;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_CreateRewardList(List<ProtoData_Item> listCommonItem, List<ProtoData_Item> listFirstItem, List<ProtoData_Item> listExtraItem, bool isMerge);
