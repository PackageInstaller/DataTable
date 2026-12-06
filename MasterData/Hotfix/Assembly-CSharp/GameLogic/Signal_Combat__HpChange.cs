using GameLogic.GameModules.CombatModule;

namespace GameLogic;

public delegate void Signal_Combat__HpChange(DCombater in_combater, long in_oldHp, long in_newHp, int damageType);
