using GameLogic.Data;
using GameLogic.GameModules.CombatModule;

namespace GameLogic;

public delegate void Signal_Flush_Combater_BossHpChange(DCombater hitter, GameData_Bullet data);
