using System.Collections.Generic;

namespace Azur.Gameplay.FunctionJump;

public readonly struct BlockedReason(int funcId, EBlockedType type, IReadOnlyCollection<int> blockers)
{
	public readonly int FuncId = funcId;

	public readonly EBlockedType Type = type;

	public readonly IReadOnlyCollection<int> Blockers = blockers;
}
