using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldStageUITask(string p1) : UITask(p1)
{
	private const string EntryIdKey = "EntryId";

	private int m_entryId;

	private ConfigDataMajorBattleFieldEntryInfo m_entryConf;

	private List<ConfigDataBattleAchievementInfo> m_achievementInfos;

	private int m_achievementCount;

	private int m_completedAchievementCount;

	private MajorBattleFieldStageUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MajorBattleFieldStageUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB75SanGuoPrefab_ABS/OB75SanGuoGameUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MajorBattleFieldStageUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MajorBattleFieldStageUIController"),
			m_ctrlName = "MajorBattleFieldStageUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static MajorBattleFieldStageUITask StartUITask(UIIntent p1, int p2, Action<bool> p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, "MajorBattleFieldStageUITask");
		uIIntentReturnable.SetParam("EntryId", p2);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3) as MajorBattleFieldStageUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1);
		return base.OnNewIntent(p1, p2);
	}

	private void InitIntent(UIIntent p1)
	{
		m_entryId = ((UIIntentCustom)p1).GetStructParam<int>("EntryId");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = (MajorBattleFieldStageUIController)m_uiCtrlArray[0];
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackButtonClick);
		m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainButtonClick);
		m_mainCtrl.SetButtonClickListener("m_startButton", OnStartButtonClick);
		m_mainCtrl.SetButtonClickListener("m_achievementButton", OnAchievementButtonClick);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_entryConf = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(m_entryId);
		m_achievementInfos = (from p1 in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldAnecdoteInfo().Values.Where((ConfigDataMajorBattleFieldAnecdoteInfo p1) => p1.EntryId == m_entryId).SelectMany((ConfigDataMajorBattleFieldAnecdoteInfo p1) => p1.AchievementIds).Distinct()
			select ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(p1) into p1
			where p1 != null && !p1.IsHide
			select p1).ToList();
		List<int> completed = m_playerContext.GamePlayer._0024sKd();
		m_achievementCount = m_achievementInfos.Count;
		m_completedAchievementCount = Enumerable.Count(m_achievementInfos, (ConfigDataBattleAchievementInfo p1) => completed.Contains(p1.ID));
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: true));
		}
		m_mainCtrl.Refresh(m_entryConf, m_completedAchievementCount, m_achievementCount);
	}

	protected override void OnReconnectInitEnd()
	{
		StartUpdatePipeLine();
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask((bool flag2) =>
			{
				if (flag2)
				{
					Pause();
				}
			});
		});
	}

	private void OnExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_MajorBattleField);
	}

	private void OnStartButtonClick(UIControllerBase p1)
	{
		MajorBattleFieldPrepareUITask.StartUITask(m_currIntent, m_entryId, OnPrepareOpened);
	}

	private void OnPrepareOpened(bool p1)
	{
		if (p1)
		{
			Pause();
		}
	}

	private void OnAchievementButtonClick(UIControllerBase p1)
	{
		AchievementUITask.ShowAchievements(m_achievementInfos);
	}
}
