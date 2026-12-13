using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class GuildBattlePVEUITask(string _1) : GuildBattleLevelBaseUITask(_1)
{
	private int m_levelId;

	private int m_levelGroupId;

	private GuildBattlePVEUIController m_mainCtrl;

	private const string ParamKey_LevelGroupId = "LevelId";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GuildBattlePVEUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/UnionBattlePVEUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GuildBattlePVEUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattlePVEUIController"),
			m_ctrlName = "GuildBattlePVEUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GuildBattlePVEUILayer",
			m_attachPath = "./Detail/LeftPresetPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattleTeamSelectUIController"),
			m_ctrlName = "GuildBattleTeamSelectUIController"
		}
	};

	public new static string TaskName = "GuildBattlePVEUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GuildBattlePVEUITask StartUITask(UIIntent _1, int _1 = 0)
	{
		if (!GuildBattleUtil.IsGuildBattleOpen())
		{
			Debug.LogError("GuildBattlePVEUITask.StartUITask UnionBattle is not running");
			return null;
		}
		int num = GameStaticVar.gamePlayer._0024XAe(_1);
		if (ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(num) == null)
		{
			Debug.LogError("GuildBattlePVEUITask.StartUITask LevelInfo is Null");
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam("LevelId", _1);
		GuildBattlePVEUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as GuildBattlePVEUITask;
		if (obj == null)
		{
			Debug.LogError("GuildBattlePVEUITask.StartUITask start fail");
		}
		return obj;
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

	protected override void OnStop()
	{
		base.OnStop();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_battleButton", null);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GuildBattlePVEUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_battleButton", OnBattleButtonClick);
			m_mainCtrl.SetButtonClickListener("m_sweepButton", OnPveSweepButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_levelId = m_playerContext.GamePlayer._0024XAe(m_levelGroupId);
		ConfigDataGuildBattlePveLevelInfo configDataGuildBattlePveLevelInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(m_levelId);
		m_rewardList = GuildBattleUtil.GetRewardItemList(configDataGuildBattlePveLevelInfo.SuccessDropId);
		m_battleSceneId = configDataGuildBattlePveLevelInfo.BattleSceneID;
	}

	protected override void UpdateView()
	{
		base.UpdateView();
		m_mainCtrl.UpdatePveInfo(m_levelGroupId, m_levelId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnPveSweepButtonClick(UIControllerBase _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		ConfigDataGuildBattlePveLevelGroupInfo levelGroupConfig = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelGroupInfo(m_levelGroupId);
		if (m_teamSelectCtrl.SelectedIndex < 0)
		{
			return;
		}
		GuildExpeditionTeamInfo selectTeamInfo = m_teamSelectCtrl.GetSelectTeamInfo();
		if (selectTeamInfo != null && selectTeamInfo.ColdState)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GuildBattlePVEMaxTimeHint);
			return;
		}
		if (!gamePlayer._0024YAe(m_levelGroupId, out var _2, out var _, out var _))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(_2);
			return;
		}
		Action action = () =>
		{
			GuildBattlePveSweepNetTask guildBattlePveSweepNetTask = new GuildBattlePveSweepNetTask(levelGroupConfig.LibraryID, m_teamSelectCtrl.SelectedIndex);
			guildBattlePveSweepNetTask.EventOnStop += (Task task) =>
			{
				if (task is GuildBattlePveSweepNetTask guildBattlePveSweepNetTask2)
				{
					if (guildBattlePveSweepNetTask2.Result != 0)
					{
						WorldMapUtil.HanleEnterLevelError(guildBattlePveSweepNetTask2.Result);
					}
					else
					{
						ShowRewardUITask.StartUITask(guildBattlePveSweepNetTask2.CompletedRewardList);
						OnBackButtonClick(null);
					}
				}
			};
			guildBattlePveSweepNetTask.Start();
		};
		if (MessageBox.NeedConfirm(GuildBattleUtil.IsInBattleStage() ? ENMessageBoxConfirmMask.GuildBattleBattleStagePveSweep : ENMessageBoxConfirmMask.GuildBattleDeployStagePveSweep))
		{
			MessageBox.Show((!GuildBattleUtil.IsInBattleStage()) ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleDeployStagePveTip1) : ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleBattleStagePveTip1), action, null, (bool flag) =>
			{
				MessageBox.SetConfirmMask(GuildBattleUtil.IsInBattleStage() ? ENMessageBoxConfirmMask.GuildBattleBattleStagePveSweep : ENMessageBoxConfirmMask.GuildBattleDeployStagePveSweep, !flag);
			});
		}
		else
		{
			action();
		}
	}

	private void OnBattleButtonClick(UIControllerBase _1)
	{
		Debug.Log("GuildBattlePVEUITask.OnBattleButtonClick groupid=" + m_levelGroupId);
		ConfigDataGuildBattlePveLevelGroupInfo levelGroupConfig = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelGroupInfo(m_levelGroupId);
		if (m_teamSelectCtrl.SelectedIndex < 0)
		{
			return;
		}
		GuildExpeditionTeamInfo selectTeamInfo = m_teamSelectCtrl.GetSelectTeamInfo();
		if (selectTeamInfo != null && selectTeamInfo.ColdState)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GuildBattlePVEMaxTimeHint);
			return;
		}
		if (selectTeamInfo == null || selectTeamInfo.CharIds.Count <= 0)
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleEmptyTeamTip), OnTeamEditButtonClick, null);
			return;
		}
		Action action = () =>
		{
			GuildBattlePveStartNetTask netTask = new GuildBattlePveStartNetTask(levelGroupConfig.LibraryID, m_teamSelectCtrl.SelectedIndex);
			netTask.EventOnStop += (Task task) =>
			{
				if (task is GuildBattlePveStartNetTask guildBattlePveStartNetTask)
				{
					if (guildBattlePveStartNetTask.Result != 0)
					{
						WorldMapUtil.HanleEnterLevelError(guildBattlePveStartNetTask.Result);
					}
					else
					{
						ConfigDataGuildBattlePveLevelInfo configDataGuildBattlePveLevelInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(netTask.LevelId);
						Singleton<BattleManager>.Instance.StartBattle(configDataGuildBattlePveLevelInfo.BattleSceneID, false, true);
					}
				}
			};
			netTask.Start();
		};
		if (MessageBox.NeedConfirm(GuildBattleUtil.IsInBattleStage() ? ENMessageBoxConfirmMask.GuildBattleBattleStagePve : ENMessageBoxConfirmMask.GuildBattleDeployStagePve))
		{
			GuildBattleMessageBoxUITask.Show(m_levelId, (!GuildBattleUtil.IsInBattleStage()) ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleDeployStagePveTip) : ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleBattleStagePveTip), action, null, (bool flag) =>
			{
				MessageBox.SetConfirmMask(GuildBattleUtil.IsInBattleStage() ? ENMessageBoxConfirmMask.GuildBattleBattleStagePve : ENMessageBoxConfirmMask.GuildBattleDeployStagePve, !flag);
			});
		}
		else
		{
			action();
		}
	}

	protected override void InitPipeLineCtx(UIIntent _1)
	{
		base.InitPipeLineCtx(_1);
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_levelGroupId = uIIntentCustom.GetStructParam<int>("LevelId");
		}
	}
}
