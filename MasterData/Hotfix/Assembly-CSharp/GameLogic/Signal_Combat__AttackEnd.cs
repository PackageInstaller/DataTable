using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;

namespace GameLogic;

public delegate void Signal_Combat__AttackEnd(DCombater combater, SkillAction action);
