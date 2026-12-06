using System.Collections.Generic;
using GameLogic.UI;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_DungeonResult_UpdateReward(UI_DungeonResult.PageLabel labelType, List<ProtoData_Item> listFirst, List<ProtoData_Item> listCommon, List<ProtoData_Item> listEffect, List<ProtoData_Item> listExtra, List<ProtoData_Item> listStar);
