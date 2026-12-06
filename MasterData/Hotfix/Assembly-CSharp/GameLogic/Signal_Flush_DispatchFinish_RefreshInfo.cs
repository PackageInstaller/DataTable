using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_DispatchFinish_RefreshInfo(CompDispatch data, List<Buddy> team, List<ProtoData_Item> rewards);
