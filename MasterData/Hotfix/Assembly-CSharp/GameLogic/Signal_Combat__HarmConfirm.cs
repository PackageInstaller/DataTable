using GameLogic.Data;
using GameLogic.GameModules.CombatModule;

namespace GameLogic;

public delegate void Signal_Combat__HarmConfirm(GameData_Bullet bulletData, DCombater in_foot, DCombater in_ass, DCombatBulletSkill in_bullet);
