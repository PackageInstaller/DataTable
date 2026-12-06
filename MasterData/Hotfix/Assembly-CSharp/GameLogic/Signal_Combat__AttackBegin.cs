using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;

namespace GameLogic;

public delegate void Signal_Combat__AttackBegin(DCombater combater, SkillAction action, bool withTarget, ActionData ad);
