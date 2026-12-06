using GameLogic.Data;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_EquipPromote_UpdateLvData(ProtoData_Item protoData, GameData_EquipLevel levelData, GameData_EquipAwake awakeData);
