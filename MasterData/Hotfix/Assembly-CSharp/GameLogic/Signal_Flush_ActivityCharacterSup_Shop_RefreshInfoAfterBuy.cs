using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule.DataCache;
using HttpProto;

namespace GameLogic;

public delegate void Signal_Flush_ActivityCharacterSup_Shop_RefreshInfoAfterBuy(List<CSV_shop> listShop, Dictionary<int, ProtoData_history> distHistory);
