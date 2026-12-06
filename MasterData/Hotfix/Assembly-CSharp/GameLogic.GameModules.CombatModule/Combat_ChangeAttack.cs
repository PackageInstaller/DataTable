using GameLogic.GameModules.CharacterModule;

namespace GameLogic.GameModules.CombatModule;

public delegate void Combat_ChangeAttack(ActionData in_data, SkillAction skillAction, int priorityOffset);
