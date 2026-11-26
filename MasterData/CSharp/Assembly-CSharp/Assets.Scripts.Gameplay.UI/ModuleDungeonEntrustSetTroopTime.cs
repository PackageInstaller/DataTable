using Assets.Scripts.Gameplay.UI.Page;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI;

namespace Assets.Scripts.Gameplay.UI;

[CSPage("ModuleDungeonEntrustSetTroopTime")]
public class ModuleDungeonEntrustSetTroopTime : UIModule
{
	protected const string TXT_PREPARATION = "txt_Preparation";

	protected const string GB_PREPARATION = "gb_Preparation";

	protected LTextMeshProUGUIBinderWrap<string> m_txtPreparation;

	protected GameObjectBinderWrapBool m_gbPreparation;

	private TeamMatchStore m_store;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtPreparation = new LTextMeshProUGUIBinderWrap<string>("txt_Preparation", bind);
		m_gbPreparation = new GameObjectBinderWrapBool("gb_Preparation", bind);
	}

	public override void Created()
	{
		m_store = StoreManager.GetStore<TeamMatchStore>();
	}

	public override void OnShow()
	{
		base.OnShow();
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.ReadyTimeUpdate, OnReadyTimeUpdate);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.SwitchTeamStep, OnSwitchTeamStep);
		OnReadyTimeUpdate(TeamMatchEvents.ReadyTimeUpdate, null);
	}

	public override void OnClose()
	{
		base.OnClose();
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.ReadyTimeUpdate, OnReadyTimeUpdate);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.SwitchTeamStep, OnSwitchTeamStep);
	}

	private void OnSwitchTeamStep(TeamMatchEvents eventEnum, VarList parms)
	{
		OnReadyTimeUpdate(TeamMatchEvents.ReadyTimeUpdate, null);
	}

	private void OnReadyTimeUpdate(TeamMatchEvents eventEnum, VarList parms)
	{
		if (m_store.Beh.CurBehType == ModuleBehType.Ready)
		{
			m_gbPreparation.Value = true;
			int readyTime = m_store.Beh.GetReadyTime();
			m_txtPreparation.Value = string.Format(TDWordsTable.Get("ui_multiple_team_prepare_time"), readyTime);
			if (readyTime <= 0)
			{
				CloseSelf();
			}
		}
		else
		{
			m_gbPreparation.Value = false;
		}
	}

	private void CloseSelf()
	{
		UIManager.Close<PageDungeonEntrustSetTroop>();
	}
}
