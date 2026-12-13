using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TeamInviteListTabItemGuildUIController : TeamInviteListTabItemUIController
{
	public override void UpdateView()
	{
		isLocked = !GameStaticVar.gamePlayer._0024YSD();
	}

	protected override void OnClickLocked()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TeamInviteTabNoGuild);
	}
}
