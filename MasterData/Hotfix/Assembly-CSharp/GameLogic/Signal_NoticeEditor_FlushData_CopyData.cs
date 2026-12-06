using System.Collections.Generic;
using HttpProto;

namespace GameLogic;

public delegate void Signal_NoticeEditor_FlushData_CopyData(ProtoData_NoticeData copy, List<ProtoData_NoticeItemData> listItem);
