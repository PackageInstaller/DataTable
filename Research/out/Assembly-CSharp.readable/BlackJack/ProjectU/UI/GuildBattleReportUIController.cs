using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleReportUIController : UIControllerBase
{
	private List<GuildBattleReportInfo> m_reportLst;

	private List<GuildBattleSeasonRecord> m_rankLst;

	private List<GuildBattleStageRecordInfo> m_stageRecordLst;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./BattleReminderButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_remindBtn;

	[AutoBind("./Detail/InactivateToggleGroup/BattleReplayButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reportBtn;

	[AutoBind("./Detail/InactivateToggleGroup/MemberReportButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_stageBtn;

	[AutoBind("./Detail/InactivateToggleGroup/PastRankButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankBtn;

	[AutoBind("./Detail/ToggleGroup/BattleReplayButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_reportActive;

	[AutoBind("./Detail/ToggleGroup/MemberReportButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_stageActive;

	[AutoBind("./Detail/ToggleGroup/PastRankButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankActive;

	[AutoBind("./Detail/TitleGroup/ReplayReportTitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_reportTitle;

	[AutoBind("./Detail/TitleGroup/IntegralRankTitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_stageTitle;

	[AutoBind("./Detail/TitleGroup/AttactTargetTitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankTitle;

	[AutoBind("./Detail/ContentGroup/BattleReplay", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_battleReplayPool;

	[AutoBind("./Detail/ContentGroup/BattleReplay", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_battleReplayVertical;

	[AutoBind("./Detail/ContentGroup/MemberReport", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_stagePool;

	[AutoBind("./Detail/ContentGroup/MemberReport", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_stageVertical;

	[AutoBind("./Detail/ContentGroup/PastRank", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_pastRankPool;

	[AutoBind("./Detail/ContentGroup/PastRank", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_pastRankVertical;

	[AutoBind("./Detail/NoneGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_noneTxt;

	public event Action<GuildBattleReportInfo> EventOnReplayBtnClick;

	public event Action<ENReportToggleType> EventOnToggleBtnClick;

	public event Action<string> EventOnPlayerItemBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<GuildBattleReportBattleItemController>(m_battleReplayPool.poolInfo[0].prefab);
		GameObjectUtility.AddControllerToGameObject<GuildBattleStageItemController>(m_stagePool.poolInfo[0].prefab);
		GameObjectUtility.AddControllerToGameObject<GuildBattleReportPastItemController>(m_pastRankPool.poolInfo[0].prefab);
		m_battleReplayPool.CreatePools();
		m_stagePool.CreatePools();
		m_pastRankPool.CreatePools();
		m_battleReplayPool.EventOnPoolObjectCreated += OnReplayPoolObjectCreated;
		m_stagePool.EventOnPoolObjectCreated += OnMemeberPoolObjectCreated;
		m_pastRankPool.EventOnPoolObjectCreated += OnPastPoolObjectCreated;
		SetButtonClickListener("m_reportBtn", OnReportBtnClick);
		SetButtonClickListener("m_stageBtn", OnStageBtnClick);
		SetButtonClickListener("m_rankBtn", OnRankBtnClick);
	}

	public UIProcess GetShowUIProcess()
	{
		bool flag = GuildUIUtil.IsMeChairOrVice();
		m_remindBtn.SetActiveSafely(p2: false);
		if (!flag)
		{
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, "Show", p3: false, p4: true));
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, "Show", p3: false, p4: true), new UIPlayingEffectInfo(m_remindBtn.GetComponent<CommonUIStateController>(), "Show", p3: false, p4: true));
	}

	public void UpdateReplayView(List<GuildBattleReportInfo> p1)
	{
		m_reportLst = p1;
		int num = p1?.Count ?? 0;
		UpdateToggleActiveObject(ENReportToggleType.Report, num);
		m_battleReplayVertical.totalCount = num;
		m_battleReplayVertical.RefillCells();
	}

	public void UpdateRankView(List<GuildBattleSeasonRecord> p1)
	{
		m_rankLst = p1;
		int num = p1?.Count ?? 0;
		UpdateToggleActiveObject(ENReportToggleType.Rank, num);
		m_pastRankVertical.totalCount = num;
		m_pastRankVertical.RefillCells();
	}

	public void UpdateStageView(List<GuildBattleStageRecordInfo> p1)
	{
		m_stageRecordLst = p1;
		int num = p1?.Count ?? 0;
		UpdateToggleActiveObject(ENReportToggleType.Stage, num);
		m_stageVertical.totalCount = num;
		m_stageVertical.RefillCells();
	}

	private void ShowNone(ENReportToggleType p1)
	{
		m_noneTxt.transform.parent.SetActiveSafely(p2: true);
		string text = string.Empty;
		switch (p1)
		{
		case ENReportToggleType.Rank:
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleReportRankNone);
			break;
		case ENReportToggleType.Report:
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleReportNone);
			break;
		case ENReportToggleType.Stage:
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleReportStage);
			break;
		}
		m_noneTxt.text = text;
	}

	private void OnReplayPoolObjectCreated(string p1, GameObject p2)
	{
		GuildBattleReportBattleItemController component = p2.GetComponent<GuildBattleReportBattleItemController>();
		component.Init();
		component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnReplayItemNeedFill));
	}

	private void OnReplayItemNeedFill(UIControllerBase p1)
	{
		int num = ((m_reportLst != null) ? m_reportLst.Count : 0);
		GuildBattleReportBattleItemController guildBattleReportBattleItemController = p1 as GuildBattleReportBattleItemController;
		if (num > guildBattleReportBattleItemController.ItemIndex)
		{
			int index = num - guildBattleReportBattleItemController.ItemIndex - 1;
			guildBattleReportBattleItemController.UpdateView(m_reportLst.get_Item(index), OnBattleReplayBtnClick, OnPlayerItemBtnClick);
		}
	}

	private void OnMemeberPoolObjectCreated(string p1, GameObject p2)
	{
		GuildBattleStageItemController component = p2.GetComponent<GuildBattleStageItemController>();
		component.Init();
		component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnMemberItemNeedFill));
	}

	private void OnMemberItemNeedFill(UIControllerBase p1)
	{
		int num = ((m_stageRecordLst != null) ? m_stageRecordLst.Count : 0);
		GuildBattleStageItemController guildBattleStageItemController = p1 as GuildBattleStageItemController;
		if (num > guildBattleStageItemController.ItemIndex)
		{
			guildBattleStageItemController.UpdateView(m_stageRecordLst.get_Item(guildBattleStageItemController.ItemIndex), OnPlayerItemBtnClick);
		}
	}

	private void OnPastPoolObjectCreated(string p1, GameObject p2)
	{
		GuildBattleReportPastItemController component = p2.GetComponent<GuildBattleReportPastItemController>();
		component.Init();
		component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnPastItemNeedFill));
	}

	private void OnPastItemNeedFill(UIControllerBase p1)
	{
		int num = ((m_rankLst != null) ? m_rankLst.Count : 0);
		GuildBattleReportPastItemController guildBattleReportPastItemController = p1 as GuildBattleReportPastItemController;
		if (num > guildBattleReportPastItemController.ItemIndex)
		{
			guildBattleReportPastItemController.UpdateView(m_rankLst.get_Item(guildBattleReportPastItemController.ItemIndex), OnPlayerItemBtnClick);
		}
	}

	private void OnBattleReplayBtnClick(GuildBattleReportInfo p1)
	{
		if (EventOnReplayBtnClick != null)
		{
			EventOnReplayBtnClick(p1);
		}
	}

	private void OnPlayerItemBtnClick(string p1)
	{
		if (EventOnPlayerItemBtnClick != null)
		{
			EventOnPlayerItemBtnClick(p1);
		}
	}

	private void OnReportBtnClick(UIControllerBase p1)
	{
		if (EventOnToggleBtnClick != null)
		{
			EventOnToggleBtnClick(ENReportToggleType.Report);
		}
	}

	private void OnStageBtnClick(UIControllerBase p1)
	{
		if (EventOnToggleBtnClick != null)
		{
			EventOnToggleBtnClick(ENReportToggleType.Stage);
		}
	}

	private void OnRankBtnClick(UIControllerBase p1)
	{
		if (EventOnToggleBtnClick != null)
		{
			EventOnToggleBtnClick(ENReportToggleType.Rank);
		}
	}

	private void UpdateToggleActiveObject(ENReportToggleType p1, int p2)
	{
		m_reportActive.SetActiveSafely(p1 == ENReportToggleType.Report);
		m_reportTitle.SetActiveSafely(p1 == ENReportToggleType.Report);
		m_battleReplayPool.SetActiveSafely(p1 == ENReportToggleType.Report);
		m_rankActive.SetActiveSafely(p1 == ENReportToggleType.Rank);
		m_rankTitle.SetActiveSafely(p1 == ENReportToggleType.Rank);
		m_pastRankPool.SetActiveSafely(p1 == ENReportToggleType.Rank);
		m_stageActive.SetActiveSafely(p1 == ENReportToggleType.Stage);
		m_stageTitle.SetActiveSafely(p1 == ENReportToggleType.Stage);
		m_stagePool.SetActiveSafely(p1 == ENReportToggleType.Stage);
		if (p2 == 0)
		{
			ShowNone(p1);
		}
		else
		{
			m_noneTxt.transform.parent.SetActiveSafely(p2: false);
		}
	}
}
