using GameLogic.Data;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_RefreshGachaPool(GameData_GachaDetail gachaDetail, ProtoData_Gacha__getPool poolInfo);
