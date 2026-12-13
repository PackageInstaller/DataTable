using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CaveRaidSweepTipUITask : UITask
{
	public enum Mode
	{
		Sweep,
		Reward
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CaveRaidSweepTipUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/CaveRaidConfirmPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidSweepTipUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidSweepTipUIController"),
			m_ctrlName = "CaveRaidSweepTipUIController"
		}
	};

	private CaveRaidSweepTipUIController m_mainCtrl;

	private int m_mountainId;

	private Mode m_mode;

	private Action<int> m_onOkAction;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool CanSweepLevel(int _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null || gamePlayer._0024dTd() < _1)
		{
			return false;
		}
		MountainHomeBuilding mountainHomeBuilding = gamePlayer._0024HVD<MountainHomeBuilding>(HomeBuildingType.HomeBuildingType_Mountain);
		if (mountainHomeBuilding == null)
		{
			return false;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_MountainSweepNeedHomeBuildingLevel;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (mountainHomeBuilding.GetLevel() < configDataConfigableConstInt)
		{
			return false;
		}
		return true;
	}

	public static bool CanSweepCurrent()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return false;
		}
		int num = GameStaticVar.gamePlayer._0024Ytd();
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(num);
		if (configDataMountainInfo == null)
		{
			return false;
		}
		return CanSweepLevel(configDataMountainInfo.Level);
	}

	public static bool IsLastBossFight()
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return false;
		}
		GameStaticVar.gamePlayer._0024CTd();
		int num = GameStaticVar.gamePlayer._0024Ytd();
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(num);
		if (configDataMountainInfo == null)
		{
			return false;
		}
		int num2 = 0;
		foreach (ConfigDataMountainChapterInfo chapter in configDataMountainInfo.Chapters)
		{
			num2 += chapter.Nodes.Count;
		}
		return GameStaticVar.gamePlayer._0024aTd() == num2 - 1;
	}

	public static int GetSweepEnergy()
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return 0;
		}
		return GetSweepEnergy(GameStaticVar.gamePlayer._0024Ytd());
	}

	public static int GetSweepEnergy(int _1)
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return 0;
		}
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(_1);
		if (configDataMountainInfo == null)
		{
			return 0;
		}
		int num = GameStaticVar.gamePlayer._0024aTd();
		int num2 = 0;
		int num3 = 0;
		foreach (ConfigDataMountainChapterInfo chapter in configDataMountainInfo.Chapters)
		{
			foreach (ConfigMountainNodeInfo node in chapter.Nodes)
			{
				num3++;
				if (num3 > num && node.NodeType == MountainNodeType.MountainNodeType_Battle)
				{
					ConfigDataMountainBattleNodeInfo configDataMountainBattleNodeInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleNodeInfo(node.Id);
					num2 += ((configDataMountainBattleNodeInfo != null) ? ((configDataMountainBattleNodeInfo.Type == MountainBattleNodeType.MountainBattleNodeType_Normal) ? 10 : ((configDataMountainBattleNodeInfo.Type == MountainBattleNodeType.MountainBattleNodeType_Boss) ? 20 : 0)) : 0);
				}
			}
		}
		return num2;
	}

	public static CaveRaidSweepTipUITask StartTask(int _1, UIIntent _1, Mode _1 = Mode.Sweep, Action<int> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "CaveRaidSweepTipUITask");
		uIIntentReturnable.SetParam("id", _1);
		uIIntentReturnable.SetParam("0", _1);
		uIIntentReturnable.SetParam("1", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as CaveRaidSweepTipUITask;
	}

	public CaveRaidSweepTipUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_mountainId = _1.GetStructParam<int>("id");
		m_mode = _1.GetStructParam<Mode>("0");
		m_onOkAction = _1.GetClassParam<Action<int>>("1");
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 50);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as CaveRaidSweepTipUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClicked);
			m_mainCtrl.SetButtonClickListener("m_sweepBtn", OnSweepBtnClicked);
			m_mainCtrl.SetButtonClickListener("m_fightBtn", OnFightBtnClicked);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(m_mountainId, m_mode);
	}

	private void OnCloseBtnClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnFightBtnClicked(UIControllerBase _1)
	{
		switch (m_mode)
		{
		case Mode.Sweep:
			new MountainGetNodesNetTask(m_mountainId).Start(() =>
			{
				StartCaveRaidScrollUITask();
				Stop();
			});
			break;
		case Mode.Reward:
			OnCloseBtnClicked(null);
			break;
		}
	}

	private static void StartCaveRaidScrollUITask()
	{
		Action action = () =>
		{
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(CaveRaidSelectUITask).Name);
			UIManager.Instance.PauseUITask(uITaskBase.Name);
			CaveRaidScrollUITask.StartTask(uITaskBase.CurrentIntent, _1: false, null);
		};
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, action);
	}

	private void OnSweepBtnClicked(UIControllerBase _1)
	{
		switch (m_mode)
		{
		case Mode.Sweep:
		{
			IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
			if (gamePlayer == null)
			{
				break;
			}
			if (gamePlayer._0024aDD() < GetSweepEnergy(m_mountainId))
			{
				BuyEnergyUITask.StartUITask();
				Stop();
				break;
			}
			if (IsEnchantmentScrollBagFull())
			{
				Stop();
				break;
			}
			new MountainGetNodesNetTask(m_mountainId).Start(() =>
			{
				SendMountainSweepReq();
				Stop();
			});
			break;
		}
		case Mode.Reward:
		{
			ConfigDataOldWorldClassicWeeklyRewardInfo configDataOldWorldClassicWeeklyRewardInfo = ConfigDataLoader.Instance.GetConfigDataOldWorldClassicWeeklyRewardInfo(m_mountainId);
			int num = m_playerContext.GamePlayer._0024aDD();
			if (configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxEnergyCost > num)
			{
				BuyEnergyUITask.StartUITask(configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxEnergyCost - num);
				Stop();
			}
			else
			{
				m_onOkAction?.Invoke(m_mountainId);
				OnCloseBtnClicked(null);
			}
			break;
		}
		}
	}

	public static void SendMountainSweepReq()
	{
		MountainSweepNetTask netTask = new MountainSweepNetTask();
		netTask.Start(() =>
		{
			if (netTask.Result == 0)
			{
				CaveRaidResultUITask.StartTask(SweepEndCallBack, _1: false);
			}
			else if (UIManager.Instance.FindUITaskWithName("CaveRaidScrollUITask") is CaveRaidScrollUITask { State: TaskState.Running })
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(netTask.Result);
			}
			else
			{
				StartCaveRaidScrollUITask();
			}
		});
	}

	public static bool IsEnchantmentScrollBagFull()
	{
		if (BagUtilty.CheckBagOverflowWithBagType(BagType.BagType_EnchantmentScroll))
		{
			CaveRaidScrollUITask scrollTask = UIManager.Instance.FindUITaskWithName("CaveRaidScrollUITask") as CaveRaidScrollUITask;
			CaveRaidSelectUITask caveRaidSelectUITask = UIManager.Instance.FindUITaskWithName("CaveRaidSelectUITask") as CaveRaidSelectUITask;
			UIIntent uIIntent = null;
			if (scrollTask != null && scrollTask.State == TaskState.Running)
			{
				uIIntent = scrollTask.CurrentIntent;
			}
			else if (caveRaidSelectUITask != null && caveRaidSelectUITask.State == TaskState.Running)
			{
				uIIntent = caveRaidSelectUITask.CurrentIntent;
			}
			BagFullTipUITask.StartBagFullTipUITask(BagType.BagType_EnchantmentScroll, uIIntent, () =>
			{
				if (scrollTask != null && scrollTask.State == TaskState.Running)
				{
					scrollTask.CloseScrollUITask();
				}
				UIManager.Instance.PauseUITask("CaveRaidSelectUITask");
			});
			return true;
		}
		return false;
	}

	private static void SweepEndCallBack()
	{
		CaveRaidScrollUITask caveRaidScrollUITask = UIManager.Instance.FindUITaskWithName("CaveRaidScrollUITask") as CaveRaidScrollUITask;
		CaveRaidSelectUITask caveRaidSelectUITask = UIManager.Instance.FindUITaskWithName("CaveRaidSelectUITask") as CaveRaidSelectUITask;
		if (caveRaidScrollUITask != null && caveRaidScrollUITask.State == TaskState.Running)
		{
			caveRaidScrollUITask.HandleReturn();
		}
		else if (caveRaidSelectUITask != null && caveRaidSelectUITask.State == TaskState.Running)
		{
			caveRaidSelectUITask.OnNewIntent(caveRaidSelectUITask.CurrentIntent, null);
		}
	}
}
