using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class CellDungeonEntrustEntranceRogue : CellDungeonEntrustEntrance
{
	protected override void SetExtraInfo()
	{
		progressIcon = "UI/Icon/Currency/tex_icon_currency_advanceareaexp";
		progressVal = $"{AzurWorld.rogueMgr.rogueGlobalData.currencyNow}/{AzurWorld.rogueMgr.rogueGlobalData.currencyMax}";
		endTime = AzurWorld.rogueMgr.rogueGlobalData.rogueChallengeData.rotateEndTime;
	}

	protected override void Enter()
	{
		UIManager.Open<PageRogueEntry>();
	}
}
