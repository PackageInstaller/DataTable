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

	public static bool CanSweepLevel(int p1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null || gamePlayer._0024pzd() < p1)
		{
			return false;
		}
		MountainHomeBuilding mountainHomeBuilding = gamePlayer._0024bce<MountainHomeBuilding>(HomeBuildingType.HomeBuildingType_Mountain);
		if (mountainHomeBuilding == null)
		{
			return false;
		}
		ConfigableConstId p2 = ConfigableConstId.ConfigableConstId_MountainSweepNeedHomeBuildingLevel;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p2);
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
		int p = GameStaticVar.gamePlayer._0024Kzd();
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(p);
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
		GameStaticVar.gamePlayer._0024Ozd();
		int p = GameStaticVar.gamePlayer._0024Kzd();
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(p);
		if (configDataMountainInfo == null)
		{
			return false;
		}
		int num = 0;
		foreach (ConfigDataMountainChapterInfo chapter in configDataMountainInfo.Chapters)
		{
			num += chapter.Nodes.Count;
		}
		return GameStaticVar.gamePlayer._0024mzd() == num - 1;
	}

	public static int GetSweepEnergy()
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return 0;
		}
		return GetSweepEnergy(GameStaticVar.gamePlayer._0024Kzd());
	}

	public static int GetSweepEnergy(int p1)
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return 0;
		}
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(p1);
		if (configDataMountainInfo == null)
		{
			return 0;
		}
		int num = GameStaticVar.gamePlayer._0024mzd();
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

	public static CaveRaidSweepTipUITask StartTask(int p1, UIIntent p2, Mode p3 = Mode.Sweep, Action<int> p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, "CaveRaidSweepTipUITask");
		uIIntentReturnable.SetParam("id", p1);
		uIIntentReturnable.SetParam("0", p3);
		uIIntentReturnable.SetParam("1", p4);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as CaveRaidSweepTipUITask;
	}

	public CaveRaidSweepTipUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_mountainId = p1.GetStructParam<int>("id");
		m_mode = p1.GetStructParam<Mode>("0");
		m_onOkAction = p1.GetClassParam<Action<int>>("1");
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_mountainId, m_mode);
	}

	private void OnCloseBtnClicked(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnFightBtnClicked(UIControllerBase p1)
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
		Action p = () =>
		{
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(CaveRaidSelectUITask).Name);
			UIManager.Instance.PauseUITask(uITaskBase.Name);
			CaveRaidScrollUITask.StartTask(uITaskBase.CurrentIntent, p2: false, null);
		};
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, p);
	}

	private void OnSweepBtnClicked(UIControllerBase p1)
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
			if (gamePlayer._0024AJD() < GetSweepEnergy(m_mountainId))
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
			int num = m_playerContext.GamePlayer._0024AJD();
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
				CaveRaidResultUITask.StartTask(SweepEndCallBack, p2: false);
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
			UIIntent p = null;
			if (scrollTask != null && scrollTask.State == TaskState.Running)
			{
				p = scrollTask.CurrentIntent;
			}
			else if (caveRaidSelectUITask != null && caveRaidSelectUITask.State == TaskState.Running)
			{
				p = caveRaidSelectUITask.CurrentIntent;
			}
			BagFullTipUITask.StartBagFullTipUITask(BagType.BagType_EnchantmentScroll, p, () =>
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
