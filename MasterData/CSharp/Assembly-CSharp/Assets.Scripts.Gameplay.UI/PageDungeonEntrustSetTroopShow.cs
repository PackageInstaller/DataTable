using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Scripts.Gameplay.UI;

[CSPage("PageDungeonEntrustSetTroopShow")]
public class PageDungeonEntrustSetTroopShow : Azur.Gameplay.UI.Page, IEscSystem, IUISystem
{
	protected const string GB_TROOP = "gb_Troop";

	protected const string BTN_CLOSE = "btn_close";

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	private DungeonEntrustSetTroopShow setTroop;

	private TeamMatchStore m_store;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
	}

	public override void Created()
	{
		m_store = StoreManager.GetStore<TeamMatchStore>();
		GameObject go = bind.Get<RectTransform>("gb_Troop").gameObject;
		setTroop = AddComponent<TableComponent<DungeonEntrustSetTroopShow>>().Spawn(go);
		uint controlHero = m_store.Beh.GetRoleInfo(m_store.Beh.MyPlayerId).data.group.controlHero;
		HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero((int)controlHero);
		setTroop.OpenTeamMatchTime();
		setTroop.EditMode(null, null, null, -1, hero.guid, hideDetailBtn: true);
		setTroop.OnEditorPageStateChanged = OnEditorPageOpen;
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.SaveTrooped, OnSaveTrooped);
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public void OnEditorPageOpen(bool open)
	{
		if (!open)
		{
			OnClickBg();
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.SaveTrooped, OnSaveTrooped);
		UIManager.Close<PageDungeonEntrustSetTroop>();
	}

	private void OnSaveTrooped(TeamMatchEvents eve, VarList para)
	{
		setTroop.OnSaveClick();
		OnClickBg();
	}

	private void OnClickBg()
	{
		UIManager.Close(name);
	}

	public void OnEsc()
	{
		OnClickBg();
	}
}
