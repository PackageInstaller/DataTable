using GameLogic.GameModules.CombatModule;

namespace GameLogic;

public delegate void Signal_Combat__ChargeShow(DCombater combater, int period, float duration, bool isLast);
