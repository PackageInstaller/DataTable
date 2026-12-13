using System.Collections.Generic;
using BlackJack.ProjectU.Common;

public class BaoQingTianCourtBattleResult
{
	public List<BagItem> Rewards = new List<BagItem>();

	public int ErrCode { get; set; }

	public bool IsWin { get; set; }
}
