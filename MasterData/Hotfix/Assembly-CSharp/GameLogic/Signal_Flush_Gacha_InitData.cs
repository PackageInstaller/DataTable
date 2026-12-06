using System.Collections.Generic;
using GameLogic.Data;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_Gacha_InitData(List<GameData_GachaDetail> gachaDetails, List<ProtoData_Gacha__getPool> poolDatas);
