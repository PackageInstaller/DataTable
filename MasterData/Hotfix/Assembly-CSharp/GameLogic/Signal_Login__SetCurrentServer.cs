using System.Collections.Generic;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Login__SetCurrentServer(List<ProtoData_ServerStatus> listSS, ProtoData_ServerStatus current);
