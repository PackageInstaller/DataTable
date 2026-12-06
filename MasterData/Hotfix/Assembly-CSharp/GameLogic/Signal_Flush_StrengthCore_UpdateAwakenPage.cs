using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_StrengthCore_UpdateAwakenPage(List<ProtoData_Item> selectList, CompWeaponData compWeapon);
