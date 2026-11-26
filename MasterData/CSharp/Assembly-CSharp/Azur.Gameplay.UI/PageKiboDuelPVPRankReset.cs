using Azur.Gameplay.Core;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageKiboDuelPVPRankReset")]
public class PageKiboDuelPVPRankReset : Page, IEscSystem, IUISystem
{
	protected const string BTN_CLOSE = "btn_close";

	protected const string IMG_RANK = "img_rank";

	protected const string TEXT_START = "text_start";

	protected const string TEXT_TIP = "text_tip";

	protected const string TEXT_RANK = "text_rank";

	protected const string ACTIVE_CONTINUE = "active_continue";

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LImageBinderWrap<string> m_imgRank;

	protected LTextMeshProUGUIBinderWrap<string> m_textStart;

	protected LTextMeshProUGUIBinderWrap<string> m_textTip;

	protected LTextMeshProUGUIBinderWrap<string> m_textRank;

	protected GameObjectBinderWrapBool m_activeContinue;

	private bool m_isAnimEnd;

	private TimerComponent m_TimerComponent;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_imgRank = new LImageBinderWrap<string>("img_rank", bind);
		m_textStart = new LTextMeshProUGUIBinderWrap<string>("text_start", bind);
		m_textTip = new LTextMeshProUGUIBinderWrap<string>("text_tip", bind);
		m_textRank = new LTextMeshProUGUIBinderWrap<string>("text_rank", bind);
		m_activeContinue = new GameObjectBinderWrapBool("active_continue", bind);
	}

	public override void Created()
	{
		m_TimerComponent = AddComponent<TimerComponent>();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_btnClose.Add = OnClick_Close;
		m_textStart.Value = TDWordsTable.Get("ui_kiboDuel_71");
		m_textTip.Value = TDWordsTable.Get("ui_kiboDuel_72");
		m_activeContinue.Value = false;
		m_isAnimEnd = false;
		m_textRank.Value = string.Empty;
		m_imgRank.Value = string.Empty;
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.KiboAreaRrankUpdate, OnRankInfoUpdated);
		RefreshRankView();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		RefreshContinueHint();
		m_TimerComponent.AddTimerOnce("anim_petpvprank_show", OnResetAnimationEnd, 3.207f);
	}

	public override void OnClose()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.KiboAreaRrankUpdate, OnRankInfoUpdated);
		m_btnClose.Remove = OnClick_Close;
		m_TimerComponent.ClearTimer();
		base.OnClose();
	}

	private void OnRankInfoUpdated(EKiboDuelArenaEvent e, VarList v)
	{
		RefreshRankView();
	}

	private void RefreshRankView()
	{
		KiboArenaRankInfo rankInfo = StoreManager.GetStore<KiboArenaStore>().GetRankInfo();
		if (rankInfo.isSeasonRankSynced)
		{
			TDKiboDuelCompetitionRank data = TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetData(rankInfo.rank);
			m_textRank.Value = data.name.value;
			m_imgRank.Value = data.icon[0];
		}
	}

	private void RefreshContinueHint()
	{
		m_activeContinue.Value = m_isAnimEnd && !InputManager.IsEnableGamePad;
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		RefreshContinueHint();
	}

	private void OnResetAnimationEnd(float time)
	{
		m_isAnimEnd = true;
		RefreshContinueHint();
	}

	private void OnClick_Close()
	{
		if (m_isAnimEnd)
		{
			UIManager.Close(name);
		}
	}

	public void OnEsc()
	{
		if (m_isAnimEnd)
		{
			UIManager.Close(name);
		}
	}
}
