using System;
using GameLogic.GameModules.MessageModule;

namespace GameLogic;

public delegate void Signal_UIPop_TipsCore_RefreshCoreData(CompWeaponData compData, Action leaveAction, TipsType type);
