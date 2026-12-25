using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleScoreInfoGetReqNetTask : GuildBattleInfoGetReqNetTask
{
	protected override bool StartNetWorking()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendGuildBattleInfoGetReq(GuildBattleEntityInfoType.Score);
		}
		return false;
	}
}
