using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityAttackInstructionInfo : GuildBattleEntityInfoBase
{
	public Dictionary<ulong, int> Instructions = new Dictionary<ulong, int>();
}
