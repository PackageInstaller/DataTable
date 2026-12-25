using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FaBaoChallengeLevelUITask(string p1) : UITask(p1)
{
	private FaBaoChallengeLevelUIController m_mainCtrl;

	private int m_levelId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FaBaoChallengeLevelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BaoJianZhengFengPrefab_ABS/BaoJianStageInfoPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FaBaoChallengeLevelUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaBaoChallengeLevelUIController"),
			m_ctrlName = "FaBaoChallengeLevelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(int p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(FaBaoChallengeLevelUITask).Name);
		uIIntentCustom.SetParam("id", p1);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FaBaoChallengeLevelUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_attackButton", OnBattleBtnClick);
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_levelId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnBattleBtnClick(UIControllerBase p1)
	{
		if (!FaBaoChallengeUtil.CanOpen())
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(m_levelId);
		if (projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && configDataFaBaoChallengeLevelInfo != null)
		{
			int p2 = (((projectUPlayerContext.GamePlayer._0024vTD(configDataFaBaoChallengeLevelInfo.LevelDifficulty)?.HighestNumber ?? 0) >= configDataFaBaoChallengeLevelInfo.LevelNumber) ? configDataFaBaoChallengeLevelInfo.EnergySuccess : configDataFaBaoChallengeLevelInfo.FirstEnergySuccess);
			if (!projectUPlayerContext.GamePlayer._0024BJD(p2))
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(2005);
				return;
			}
			FaBaoChallengeBattleStartNetwork faBaoChallengeBattleStartNetwork = new FaBaoChallengeBattleStartNetwork(configDataFaBaoChallengeLevelInfo.BattleSceneId, configDataFaBaoChallengeLevelInfo.LevelDifficulty, configDataFaBaoChallengeLevelInfo.LevelNumber);
			faBaoChallengeBattleStartNetwork.EventOnStop += BattleStartNetworkOnStop;
			faBaoChallengeBattleStartNetwork.Start();
			FaBaoChallengeUtil.RecordDifficult(configDataFaBaoChallengeLevelInfo.LevelDifficulty);
		}
	}

	private void BattleStartNetworkOnStop(Task p1)
	{
		FaBaoChallengeBattleStartNetwork faBaoChallengeBattleStartNetwork = p1 as FaBaoChallengeBattleStartNetwork;
		if (faBaoChallengeBattleStartNetwork.Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(faBaoChallengeBattleStartNetwork.Result);
		}
		else
		{
			Singleton<BattleManager>.Instance.StartBattle(faBaoChallengeBattleStartNetwork.m_battleSceneCnfId, p2: false, p3: true);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_levelId = uIIntentCustom.GetStructParam<int>("id");
		}
	}
}
