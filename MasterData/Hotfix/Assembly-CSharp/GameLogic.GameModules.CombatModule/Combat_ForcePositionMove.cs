using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public delegate void Combat_ForcePositionMove(Vector3 destPos, float changeSeconds, Vector3? destRotation = null);
