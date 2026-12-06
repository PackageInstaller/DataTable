using GameLogic.GameModules.CombatModule;

namespace GameLogic;

public delegate void Signal_Combat__ElementReaction(DCombater combater, int oldElementId, int newElementId, int elementReactionId);
