using GameLogic.Data;
using GameLogic.GameModules.CombatModule;

namespace GameLogic;

public delegate void Signal_Combat__HitBegin(DCombater combater, GameData_HitAction hit);
