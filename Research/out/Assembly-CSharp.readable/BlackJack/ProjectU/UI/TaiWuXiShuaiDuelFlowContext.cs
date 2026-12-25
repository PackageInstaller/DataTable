using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiDuelFlowContext
{
	public int EntryId;

	public int MapId;

	public int MasterNodeId;

	public List<long> SelectedCricketUids;

	public TaiWuXiShuaiBattleCalcResult BattleCalcResult;

	public bool IsFirstPass;

	public List<BagItem> Rewards;
}
