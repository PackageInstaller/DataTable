using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class BotGameBattleResultRow
{
	public CharSimplestInfo CharInfo { get; set; }

	public BotGameBattleDisplayCharInfo DisplayInfo { get; set; }

	public int OriginalIndex { get; set; }

	public int DamageRank { get; set; }
}
