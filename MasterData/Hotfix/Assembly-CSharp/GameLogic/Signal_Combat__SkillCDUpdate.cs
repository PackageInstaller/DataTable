using GameLogic.GameModules.CombatModule;

namespace GameLogic;

public delegate void Signal_Combat__SkillCDUpdate(DCombater in_combater, int id, float total, float current);
