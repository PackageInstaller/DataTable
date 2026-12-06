using System.Collections.Generic;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_Friend_RefreshFriendSearchPanel(List<ProtoData_Friend__brief> friendList, bool isSearch);
