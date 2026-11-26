using Azur.Gameplay;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;

namespace Assets.Scripts.Gameplay.UI;

[CSPage("PageDungeonEntrustSetTroop")]
public class PageDungeonEntrustSetTroop : Azur.Gameplay.UI.Page, IEscSystem, IUISystem
{
	private PageDungeonEntrustSetTroopCloseParam param;

	public override void BindComponent()
	{
		base.BindComponent();
	}

	public override void Created()
	{
		param = options as PageDungeonEntrustSetTroopCloseParam;
	}

	public void OnEsc()
	{
		UIManager.Close<PageDungeonEntrustSetTroop>();
	}

	public override void OnClose()
	{
		base.OnClose();
		param.CloseCall();
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.CloseTroopView);
	}
}
