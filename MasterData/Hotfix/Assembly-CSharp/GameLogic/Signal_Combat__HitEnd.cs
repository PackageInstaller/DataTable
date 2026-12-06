using GameLogic.Data;
using GameLogic.GameModules.CombatModule;

namespace GameLogic;

public delegate void Signal_Combat__HitEnd(DCombater combater, GameData_HitAction hit);
