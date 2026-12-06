using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic;

public delegate void Signal_Combat__DamageInfo(DCombater in_foot, DCombater in_ass, Vector3 hitPoint, HarmValue harm, bool fromBuff, bool continueBuff);
