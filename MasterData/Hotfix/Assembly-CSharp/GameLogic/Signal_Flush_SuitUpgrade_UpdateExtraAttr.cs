using System.Collections.Generic;
using GameLogic.Helper;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_SuitUpgrade_UpdateExtraAttr(List<VecInt2> listAttr, ProtoData_SuitEntry[] echoEntry, int rare);
