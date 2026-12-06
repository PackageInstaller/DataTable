using GameLogic.GameModules.PlayerModule;

namespace GameLogic;

public delegate void Signal_Flush_CombatRank_Switch(EnumCombatRank ori, EnumCombatRank aft, string desc, bool max);
