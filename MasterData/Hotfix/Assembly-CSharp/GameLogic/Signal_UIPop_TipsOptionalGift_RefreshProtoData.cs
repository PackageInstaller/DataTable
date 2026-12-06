using System;
using GameLogic.GameModules.MessageModule;
using HttpProto;

namespace GameLogic;

public delegate void Signal_UIPop_TipsOptionalGift_RefreshProtoData(ProtoData_Item protoData, Action leaveAction, TipsType type);
