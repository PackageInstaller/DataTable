using Azur.Gameplay.Core;

namespace Azur.Gameplay.PlayerModule;

public delegate void PlayerInternalEvent(long playerId, EPlayerInternalEvent prop, VarList vars);
