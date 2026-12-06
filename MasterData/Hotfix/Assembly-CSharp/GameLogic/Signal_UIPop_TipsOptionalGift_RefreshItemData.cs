using System;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;

namespace GameLogic;

public delegate void Signal_UIPop_TipsOptionalGift_RefreshItemData(GameData_Item itemData, Action leaveAction, TipsType type);
