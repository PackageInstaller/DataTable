using GameLogic.GameModules.CombatModule;

namespace GameLogic;

public delegate void Signal_Combat_ApplyCharGroupList_request(string charAlias, int numLimit, bool isStackMode, DCombater combater);
