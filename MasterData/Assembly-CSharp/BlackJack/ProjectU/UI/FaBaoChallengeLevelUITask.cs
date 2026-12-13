using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FaBaoChallengeLevelUITask(string _1) : UITask(_1)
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

	public static void StartUITask(int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(FaBaoChallengeLevelUITask).Name);
		uIIntentCustom.SetParam("id", _1);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnBattleBtnClick(UIControllerBase _1)
	{
		if (!FaBaoChallengeUtil.CanOpen())
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(m_levelId);
		if (projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && configDataFaBaoChallengeLevelInfo != null)
		{
			int num = (((projectUPlayerContext.GamePlayer._0024dND(configDataFaBaoChallengeLevelInfo.LevelDifficulty)?.HighestNumber ?? 0) >= configDataFaBaoChallengeLevelInfo.LevelNumber) ? configDataFaBaoChallengeLevelInfo.EnergySuccess : configDataFaBaoChallengeLevelInfo.FirstEnergySuccess);
			if (!projectUPlayerContext.GamePlayer._0024bDD(num))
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

	private void BattleStartNetworkOnStop(Task _1)
	{
		FaBaoChallengeBattleStartNetwork faBaoChallengeBattleStartNetwork = _1 as FaBaoChallengeBattleStartNetwork;
		if (faBaoChallengeBattleStartNetwork.Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(faBaoChallengeBattleStartNetwork.Result);
		}
		else
		{
			Singleton<BattleManager>.Instance.StartBattle(faBaoChallengeBattleStartNetwork.m_battleSceneCnfId, false, true);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_levelId = uIIntentCustom.GetStructParam<int>("id");
		}
	}
}
