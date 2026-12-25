using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GuildBattleApplyUITask(string p1) : UITask(typeof(GuildBattleApplyUITask).Name)
{
	private GuildBattleApplyUIController m_mainCtrl;

	private LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "GuildBattleApplyUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/UnionBattleSignUpUIPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_ctrlers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachPath = "./",
			m_attachLayerName = "GuildBattleApplyUILayer",
			m_ctrlName = "GuildBattleApplyUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattleApplyUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlers;

	public static void StartTask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(GuildBattleApplyUITask).Name);
		UIManager.Instance.StartUITask(p2);
		GetGuildBattleInfoAndUpdate();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as GuildBattleApplyUIController;
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_backBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
		m_mainCtrl.SetButtonClickListener("m_signBtn", OnApplyBtnClick);
		m_mainCtrl.SetButtonClickListener("m_rewardBtn", OnRewardBtnClick);
		m_mainCtrl.SetToggleValueChangedListener("m_autoSign", OnAutoApplyValueChange);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView();
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GuildBattleApply);
	}

	private void OnRewardBtnClick(UIControllerBase p1)
	{
		if (GuildBattleMainUIUtil.IsInGuild())
		{
			GuildBattleRewardUITask.StartUITask(null);
			Pause();
		}
	}

	private void OnApplyBtnClick(UIControllerBase p1)
	{
		if (!GuildBattleMainUIUtil.IsInGuild())
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGuild guild = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024oyd() : null);
		if (projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && guild != null)
		{
			if (!guild.GetGuildBattleEntityStaticInfo().ApplyInfo.IsApply)
			{
				SendBattleApplyMessage(p1: true);
			}
			else
			{
				MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleApplyCancelHint), OnCancelApplyConfirm, null);
			}
		}
	}

	private void OnCancelApplyConfirm()
	{
		SendBattleApplyMessage(p1: false);
	}

	private void SendBattleApplyMessage(bool p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !GuildBattleMainUIUtil.IsInGuild())
		{
			return;
		}
		int p2 = 0;
		if (!projectUPlayerContext.GamePlayer._0024oyd().CanGuildBattleApply(projectUPlayerContext.GamePlayer._0024qkD(), p1, out p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		GuildBattleApplyReqNetTask guildBattleApplyReqNetTask = new GuildBattleApplyReqNetTask(p1, GuildBattleMainUIUtil.GetSeverSeasonId());
		guildBattleApplyReqNetTask.EventOnStop += (Task task) =>
		{
			GuildBattleApplyReqNetTask guildBattleApplyReqNetTask2 = task as GuildBattleApplyReqNetTask;
			if (guildBattleApplyReqNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(guildBattleApplyReqNetTask2.Result);
				GetGuildBattleInfoAndUpdate();
			}
			else if (guildBattleApplyReqNetTask2.Result == 0 && guildBattleApplyReqNetTask2.m_isApply)
			{
				ApplySuccessAndTryGetGuildBattleInfo();
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GuildBattleApplySuccessHint);
				OnCloseBtnClick(null);
			}
			else
			{
				StartUpdatePipeLine();
			}
		};
		guildBattleApplyReqNetTask.Start();
	}

	private void OnAutoApplyValueChange(UIControllerBase p1, bool p2)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !GuildBattleMainUIUtil.IsInGuild() || p2 == projectUPlayerContext.GamePlayer._0024oyd().GetGuildBattleEntityStaticInfo().ApplyInfo.IsAutoApply)
		{
			return;
		}
		int p3 = 0;
		if (!projectUPlayerContext.GamePlayer._0024oyd().CanGuildBattleSetAutoApply(projectUPlayerContext.GamePlayer._0024qkD(), p2, out p3))
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
			return;
		}
		GuildBattleEntityStaticInfo guildBattleEntityStaticInfo = projectUPlayerContext.GamePlayer._0024oyd().GetGuildBattleEntityStaticInfo();
		bool isApply = guildBattleEntityStaticInfo.ApplyInfo.IsApply;
		GuildBattleApplyAutoReqNetTask guildBattleApplyAutoReqNetTask = new GuildBattleApplyAutoReqNetTask(p2, GuildBattleMainUIUtil.GetSeverSeasonId());
		guildBattleApplyAutoReqNetTask.EventOnStop += (Task task) =>
		{
			GuildBattleApplyAutoReqNetTask guildBattleApplyAutoReqNetTask2 = task as GuildBattleApplyAutoReqNetTask;
			if (guildBattleApplyAutoReqNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(guildBattleApplyAutoReqNetTask2.Result);
				GetGuildBattleInfoAndUpdate();
			}
			else if (guildBattleApplyAutoReqNetTask2.Result == 0 && guildBattleApplyAutoReqNetTask2.m_isApply)
			{
				ApplySuccessAndTryGetGuildBattleInfo();
			}
			if (!isApply && guildBattleApplyAutoReqNetTask2.Result == 0 && guildBattleApplyAutoReqNetTask2.m_isApply)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GuildBattleApplySuccessHint);
			}
			StartUpdatePipeLine();
		};
		guildBattleApplyAutoReqNetTask.Start();
	}

	private void ApplySuccessAndTryGetGuildBattleInfo()
	{
		if (GuildBattleMainUIUtil.IsInGuild(p1: false) && GuildBattleMainUIUtil.GetSeverSeasonId() <= 0)
		{
			GuildBattleEntityStaticInfo guildBattleEntityStaticInfo = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024oyd() : null)?.GetGuildBattleEntityStaticInfo();
			if (guildBattleEntityStaticInfo != null && (guildBattleEntityStaticInfo.ApplyInfo.IsApply || guildBattleEntityStaticInfo.ApplyInfo.IsAutoApply))
			{
				GuildBattleMainUIUtil.SendGetGuildBattleInfoReq(null);
			}
		}
	}

	private static void GetGuildBattleInfoAndUpdate()
	{
		if (!GuildBattleMainUIUtil.IsInGuild(p1: false))
		{
			return;
		}
		GuildBattleMainUIUtil.SendGetGuildBattleInfoReq((bool p1) =>
		{
			if (p1 && UIManager.Instance.FindUITaskWithName(typeof(GuildBattleApplyUITask).Name) is GuildBattleApplyUITask { State: TaskState.Running } guildBattleApplyUITask)
			{
				guildBattleApplyUITask.StartUpdatePipeLine();
			}
		});
	}
}
