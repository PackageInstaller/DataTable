using System.Collections.Generic;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_ChooseServer(List<ProtoData_ServerStatus> serverList, int current, int latest);
