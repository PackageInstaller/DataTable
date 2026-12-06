using System;
using GameLogic.GameModules.MessageModule;

namespace GameLogic;

public delegate void Signal_UIPop_TipsSuit_RefreshCompSuitData(CompSuitData compData, Action leaveAction, TipsType type);
