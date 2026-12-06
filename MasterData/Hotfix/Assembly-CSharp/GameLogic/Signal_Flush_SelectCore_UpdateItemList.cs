using System.Collections.Generic;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_SelectCore_UpdateItemList(List<ProtoData_Item> itemList, List<ProtoData_Item> selectList);
