using System;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_AbyssOpen_RefreshPanel(ProtoData_NewAbyss_SeasonReward info, Action closeAction);
