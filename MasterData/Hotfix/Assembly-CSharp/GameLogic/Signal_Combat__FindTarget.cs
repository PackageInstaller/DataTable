using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic;

public delegate void Signal_Combat__FindTarget(DCombater from, DCombater target, Collider body);
