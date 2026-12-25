using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class GuildBattleAttackUITask(string p1) : UITask(p1)
{
	protected enum PipeLineStateMaskType
	{
		RefillScrollView,
		RefreshScrollView,
		UpdateDataCache
	}

	private ulong m_targetGuildId;

	private bool m_isFromBattle;

	private int m_breakDefIndex = -1;

	private GuildBattleAttackUIController m_mainCtrl;

	private GuildBattleTeamSelectUIController m_teamSelectCtrl;

	private int m_curSelectDefendIndex;

	private List<ItemInfo> m_rewardList = new List<ItemInfo>();

	private List<GuildBattleDefFormationSimpleInfo> m_formationInfoList;

	private const string ParamKey_FromBattle = "FromBattle";

	private const string ParamKey_Win = "Win";

	private const string ParamKey_DefIndex = "DefIndex";

	private const string ParamKey_TargetGuildId = "TargetGuildId";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GuildBattleAttackUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/UnionBattleAttackPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GuildBattleAttackUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattleAttackUIController"),
			m_ctrlName = "GuildBattleAttackUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GuildBattleAttackUILayer",
			m_attachPath = "./Detail/LeftPresetPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattleTeamSelectUIController"),
			m_ctrlName = "GuildBattleTeamSelectUIController"
		}
	};

	public static string TaskName = "GuildBattleAttackUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, ulong p2 = 0uL, bool p3 = false, bool p4 = false, int p5 = -1, Action<bool> p6 = null, Action<bool> p7 = null)
	{
		if (!GuildBattleUtil.IsGuildBattleOpen())
		{
			Debug.LogError("GuildBattleAttackUITask.StartUITask UnionBattle is not running");
		}
		else if (p2 != 0L)
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
			uIIntentReturnable.SetParam("TargetGuildId", p2);
			uIIntentReturnable.SetParam("FromBattle", p3);
			uIIntentReturnable.SetParam("Win", p4);
			uIIntentReturnable.SetParam("DefIndex", p5);
			UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, p6, p3: true, p7);
		}
	}

	public static void ReturnToUITask(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("FromBattle", false);
		}
		UIManager.Instance.ReturnUITaskWithPrepare(p1, (bool flag) =>
		{
			Debug.Log("GuildBattleAttackUITask.ReturnPreUITaskWithPrepare");
		});
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentCustom uIIntentCustom && p2 != null)
		{
			SendGetInfoReq(uIIntentCustom.GetStructParam<ulong>("TargetGuildId"), p2);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		RegisterNetWorkEvents();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		RegisterNetWorkEvents();
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		base.OnPause();
		UnregisterNetWorkEvents();
	}

	protected override void OnStop()
	{
		UnregisterNetWorkEvents();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
			m_mainCtrl.SetButtonClickListener("m_fightButton", null);
			m_mainCtrl.SetButtonClickListener("m_refreshButton", null);
			m_mainCtrl.SetButtonClickListener("m_totalDistanceDescButton", null);
			m_mainCtrl.SetButtonClickListener("m_totalDistanceDescCloseButton", null);
			m_mainCtrl.EventOnDefendItemClick -= OnDefendItemClick;
			m_mainCtrl.EventOnPlayBackButtonClick -= OnPlayBackButtonClick;
		}
		if (m_teamSelectCtrl != null)
		{
			m_teamSelectCtrl.EventOnEditButtonClick -= OnTeamEditButtonClick;
			m_teamSelectCtrl.EventOnSelectItemClick -= OnTeamSelectButtonClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GuildBattleAttackUIController;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_teamSelectCtrl = m_uiCtrlArray[1] as GuildBattleTeamSelectUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_fightButton", OnFightButtonClick);
			m_mainCtrl.SetButtonClickListener("m_refreshButton", OnRefreshButtonClick);
			m_mainCtrl.SetButtonClickListener("m_totalDistanceDescButton", OnDistanceDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_totalDistanceDescCloseButton", OnDistanceDescButtonClick);
			m_mainCtrl.EventOnDefendItemClick += OnDefendItemClick;
			m_mainCtrl.EventOnPlayBackButtonClick += OnPlayBackButtonClick;
		}
		if (m_teamSelectCtrl != null)
		{
			m_teamSelectCtrl.EventOnEditButtonClick += OnTeamEditButtonClick;
			m_teamSelectCtrl.EventOnSelectItemClick += OnTeamSelectButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.UpdateDataCache);
	}

	protected override void UpdateDataCache()
	{
		m_formationInfoList = GuildBattleUtil.GetDefFormationInfo(m_targetGuildId);
		m_curSelectDefendIndex = GuildBattleUtil.GetGuildBattleAttackIndexInfo(m_targetGuildId).AttackIdx;
		m_rewardList.Clear();
		ConfigDataGuildBattleDefFormationIndexInfo configDataGuildBattleDefFormationIndexInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleDefFormationIndexInfo(m_curSelectDefendIndex);
		m_rewardList.AddRange(GuildBattleUtil.GetRewardItemList(configDataGuildBattleDefFormationIndexInfo?.SuccessDropId ?? 0));
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefillScrollView);
		bool p = IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshScrollView);
		m_mainCtrl.UpdatePanel(m_curSelectDefendIndex, m_targetGuildId, m_formationInfoList, m_rewardList, m_breakDefIndex, flag, p);
		m_teamSelectCtrl.UpdatePanel(flag ? (-1) : m_teamSelectCtrl.SelectedIndex);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true), p2: true, OnShowPanelEnd);
		}
	}

	private void OnDistanceDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("GuildBattleAttackUITask.OnDistanceDescButtonClick");
		m_mainCtrl.ShowOrHideDistanceDescPanel();
	}

	private void OnRefreshButtonClick(UIControllerBase p1)
	{
		Debug.Log("GuildBattleAttackUITask.OnRefreshButtonClick");
		SendGetInfoReq(m_targetGuildId, (bool flag) =>
		{
			if (flag)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GuildBattleOpponentFlushSuccessTip);
				EnablePipelineStateMask(PipeLineStateMaskType.RefreshScrollView);
				StartUpdatePipeLine();
			}
		});
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("GuildBattleAttackUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnFightButtonClick(UIControllerBase p1)
	{
		Debug.Log("GuildBattleAttackUITask.OnFightButtonClick");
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
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleEmptyTeamTip), OnTeamEditButtonClick, null);
			return;
		}
		MessageBox.Show(StringTableId.StringTableId_GuildBattleAttackWarningBeforeBattleTip, () =>
		{
			GuildBattleAttackStartNetTask guildBattleAttackStartNetTask = new GuildBattleAttackStartNetTask(m_targetGuildId, m_teamSelectCtrl.SelectedIndex, GuildBattleUtil.GetGuildBattleAttackIndexInfo(m_targetGuildId).AttackIdx);
			guildBattleAttackStartNetTask.EventOnStop += (Task task) =>
			{
				if (task is GuildBattleAttackStartNetTask guildBattleAttackStartNetTask2)
				{
					if (guildBattleAttackStartNetTask2.Result != 0)
					{
						if (guildBattleAttackStartNetTask2.Result == 8140)
						{
							TipWindowUITask.ShowTipWindow(guildBattleAttackStartNetTask2.Result, TipWindowUITask.TipType.Normal);
							OnRefreshButtonClick(null);
						}
						else
						{
							WorldMapUtil.HanleEnterLevelError(guildBattleAttackStartNetTask2.Result);
							EnablePipelineStateMask(PipeLineStateMaskType.RefreshScrollView);
							StartUpdatePipeLine();
						}
					}
					else
					{
						Singleton<BattleManager>.Instance.StartBattle(GuildBattleUtil.GetDeployBattleSceneId(), p2: false, p3: true);
					}
				}
			};
			guildBattleAttackStartNetTask.Start();
		}, null);
	}

	private void OnDefendItemClick(int p1)
	{
		Debug.Log("GuildBattleAttackUITask.OnDefendItemClick");
	}

	private void OnTeamEditButtonClick()
	{
		Debug.Log("GuildBattleAttackUITask.OnTeamEditButtonClick");
		GuildExpeditionTeamInfo selectTeamInfo = m_teamSelectCtrl.GetSelectTeamInfo();
		if (selectTeamInfo != null && selectTeamInfo.ColdState)
		{
			CommonUtility.ShowErrorCodeStringInfo(8104);
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			GuildBuildTeamUITask.StartTask(m_currIntent, m_teamSelectCtrl.SelectedIndex);
			Pause();
		});
	}

	private void OnTeamSelectButtonClick(int p1)
	{
		Debug.Log("GuildBattleAttackUITask.OnTeamSelectButtonClick");
	}

	private void OnPlayBackButtonClick()
	{
		Debug.Log("GuildBattleAttackUITask.OnPlayBackButtonClick");
		ulong lastBattleReportId = GuildBattleUtil.GetLastBattleReportId(m_targetGuildId);
		if (lastBattleReportId == 0L)
		{
			Debug.Log("GuildBattleAttackUITask.OnPlayBackButtonClick invalid report id");
		}
		else
		{
			GuildBattleUtil.ReplayGuildBattleReportForGuildBattleAttack(lastBattleReportId);
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (!m_currPipeLineCtx.m_isRuning && !GuildBattleMainUIUtil.IsInGuild())
		{
			OnBackButtonClick(null);
		}
	}

	protected void RegisterNetWorkEvents()
	{
		m_playerContext.EventOnGuildBattleInfoGetAck += OnGuildBattleInfoGetAck;
	}

	protected void UnregisterNetWorkEvents()
	{
		m_playerContext.EventOnGuildBattleInfoGetAck -= OnGuildBattleInfoGetAck;
	}

	private void SendGetInfoReq(ulong p1, Action<bool> p2 = null)
	{
		bool result = true;
		GuildBattleGetDefFormationInfoNetTask guildBattleGetDefFormationInfoNetTask = new GuildBattleGetDefFormationInfoNetTask(p1);
		guildBattleGetDefFormationInfoNetTask.EventOnStop += (Task task) =>
		{
			GuildBattleGetDefFormationInfoNetTask guildBattleGetDefFormationInfoNetTask2 = task as GuildBattleGetDefFormationInfoNetTask;
			if (guildBattleGetDefFormationInfoNetTask2.Result != 0)
			{
				result = false;
				Debug.LogError("GuildBattleAttackUITask.SendGetInfoReq fail");
				CommonUtility.ShowErrorCodeStringInfo(guildBattleGetDefFormationInfoNetTask2.Result);
			}
			if (p2 != null)
			{
				EnablePipelineStateMask(PipeLineStateMaskType.UpdateDataCache);
				p2(result);
			}
		};
		guildBattleGetDefFormationInfoNetTask.Start();
	}

	private void OnShowPanelEnd(UIProcess p1, bool p2)
	{
		if (m_isFromBattle)
		{
			m_mainCtrl.ShowItemBreakAni(m_breakDefIndex);
			m_isFromBattle = false;
		}
		m_breakDefIndex = -1;
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_targetGuildId = uIIntentCustom.GetStructParam<ulong>("TargetGuildId");
			m_isFromBattle = uIIntentCustom.GetStructParam<bool>("FromBattle");
			m_breakDefIndex = -1;
			if (m_isFromBattle && uIIntentCustom.GetStructParam<bool>("Win"))
			{
				m_breakDefIndex = uIIntentCustom.GetStructParam<int>("DefIndex");
			}
		}
	}

	private void OnGuildBattleInfoGetAck(int p1)
	{
		Debug.Log("GuildBattleAttackUITask.OnGuildBattleInfoGetAck");
		OnRefreshButtonClick(null);
	}
}
