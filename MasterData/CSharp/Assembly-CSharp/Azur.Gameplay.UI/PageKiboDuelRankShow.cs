using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("pageKiboDuelRankShow")]
public class PageKiboDuelRankShow : Page, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem
{
	protected const string LIST_RANK_SHOW = "list_rankShow";

	protected const string CONTENT = "Content";

	protected LListBinderModuleWrap<CellRankShow> m_listRankShow;

	protected RectTransformBinderWrapVector3 m_content;

	protected const string MODULE_COMMON_TIP_MEDIUM = "moduleCommonTipMedium";

	protected RectTransform m_moduleCommonTipMedium;

	private ModuleCommonTip moduleCommonTip;

	private int m_curRank;

	private TimerComponent m_TimerComponent;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonTipMedium = bind.GetComponent<RectTransform>("moduleCommonTipMedium");
		m_listRankShow = new LListBinderModuleWrap<CellRankShow>("list_rankShow", bind, this);
		m_content = new RectTransformBinderWrapVector3("Content", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listRankShow.Dispose();
	}

	public override void Created()
	{
		m_TimerComponent = AddComponent<TimerComponent>();
		moduleCommonTip = AddModule<ModuleCommonTip, GameObject>(this, m_moduleCommonTipMedium?.gameObject);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.KiboArenaRankActivityEnd, OnRankActivityEnd);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		KiboArenaRankInfo rankInfo = StoreManager.GetStore<KiboArenaStore>().GetRankInfo();
		if (rankInfo == null)
		{
			MJLog.LogError("奇波擂台排位赛 11862信息未同步", ELogModule.KiboArena);
		}
		m_curRank = rankInfo.rank;
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_kiboDuel_82");
		pageCommonTipParams.hideCancel = true;
		pageCommonTipParams.hideConfirm = true;
		moduleCommonTip.InitModule(pageCommonTipParams);
		m_listRankShow.SetOnAddAction(OnRefreshRankShowList);
		m_listRankShow.Count = TDKiboDuelCompetitionRankTable.GetCount();
		m_TimerComponent.AddTimerOnce(name, (float t) =>
		{
			m_content.Value = new Vector3(0f, (float)m_curRank * 51f, 0f);
		}, 0.1f);
	}

	public override void OnClose()
	{
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.KiboArenaRankActivityEnd, OnRankActivityEnd);
		m_TimerComponent.ClearTimer();
		base.OnClose();
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args)
	{
		switch (eventId)
		{
		case EModuleCommonTipEvent.ClickClose:
			OnClick_Close();
			break;
		case EModuleCommonTipEvent.ClickBg:
			OnClick_Close();
			break;
		case EModuleCommonTipEvent.ClickConfirm:
		case EModuleCommonTipEvent.ClickCancel:
			break;
		}
	}

	private void OnClick_Close()
	{
		UIManager.Close(name);
	}

	private void OnRefreshRankShowList(GameObject go, int index, bool isAnim, CellRankShow cell)
	{
		cell.Refresh(TDKiboDuelCompetitionRankTable.GetId(index), m_curRank);
	}

	private void OnRankActivityEnd(EKiboArenaSystemEvent e, VarList v)
	{
		WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_kiboDuel_74"));
		UIManager.BackToRoot();
	}
}
