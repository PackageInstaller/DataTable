using GameLogic.Data;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_EquipPromote_UpdateRankData(ProtoData_Item protoData, GameData_EquipLevelBreak awakeDataOri, GameData_EquipAwake awakeDataAft);
