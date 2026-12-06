using GameLogic.Data;
using GameLogic.GameModules.CombatModule;

namespace GameLogic;

public delegate void Signal_Combat__CheckInitBuff(DCombater dc, int id, GameData_Buff buff);
