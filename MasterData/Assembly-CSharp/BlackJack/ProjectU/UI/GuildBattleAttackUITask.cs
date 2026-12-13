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

public class GuildBattleAttackUITask(string _1) : UITask(_1)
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

	public static void StartUITask(UIIntent _1, ulong _1 = 0uL, bool _1 = false, bool _1 = false, int _1 = -1, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		if (!GuildBattleUtil.IsGuildBattleOpen())
		{
			Debug.LogError("GuildBattleAttackUITask.StartUITask UnionBattle is not running");
		}
		else if (_1 != 0L)
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
			uIIntentReturnable.SetParam("TargetGuildId", _1);
			uIIntentReturnable.SetParam("FromBattle", _1);
			uIIntentReturnable.SetParam("Win", _1);
			uIIntentReturnable.SetParam("DefIndex", _1);
			UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
		}
	}

	public static void ReturnToUITask(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("FromBattle", false);
		}
		UIManager.Instance.ReturnUITaskWithPrepare(_1, delegate
		{
			Debug.Log("GuildBattleAttackUITask.ReturnPreUITaskWithPrepare");
		});
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom && _1 != null)
		{
			SendGetInfoReq(uIIntentCustom.GetStructParam<ulong>("TargetGuildId"), _1);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		RegisterNetWorkEvents();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		RegisterNetWorkEvents();
		return base.OnResume(_1, _1);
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
		bool flag2 = IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshScrollView);
		m_mainCtrl.UpdatePanel(m_curSelectDefendIndex, m_targetGuildId, m_formationInfoList, m_rewardList, m_breakDefIndex, flag, flag2);
		m_teamSelectCtrl.UpdatePanel(flag ? (-1) : m_teamSelectCtrl.SelectedIndex);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true), _1: true, OnShowPanelEnd);
		}
	}

	private void OnDistanceDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("GuildBattleAttackUITask.OnDistanceDescButtonClick");
		m_mainCtrl.ShowOrHideDistanceDescPanel();
	}

	private void OnRefreshButtonClick(UIControllerBase _1)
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

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("GuildBattleAttackUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnFightButtonClick(UIControllerBase _1)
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
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleEmptyTeamTip), OnTeamEditButtonClick, null);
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
						Singleton<BattleManager>.Instance.StartBattle(GuildBattleUtil.GetDeployBattleSceneId(), false, true);
					}
				}
			};
			guildBattleAttackStartNetTask.Start();
		}, null);
	}

	private void OnDefendItemClick(int _1)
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
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			GuildBuildTeamUITask.StartTask(m_currIntent, m_teamSelectCtrl.SelectedIndex);
			Pause();
		});
	}

	private void OnTeamSelectButtonClick(int _1)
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

	private void SendGetInfoReq(ulong _1, Action<bool> _1 = null)
	{
		bool result = true;
		GuildBattleGetDefFormationInfoNetTask guildBattleGetDefFormationInfoNetTask = new GuildBattleGetDefFormationInfoNetTask(_1);
		guildBattleGetDefFormationInfoNetTask.EventOnStop += (Task task) =>
		{
			GuildBattleGetDefFormationInfoNetTask guildBattleGetDefFormationInfoNetTask2 = task as GuildBattleGetDefFormationInfoNetTask;
			if (guildBattleGetDefFormationInfoNetTask2.Result != 0)
			{
				result = false;
				Debug.LogError("GuildBattleAttackUITask.SendGetInfoReq fail");
				CommonUtility.ShowErrorCodeStringInfo(guildBattleGetDefFormationInfoNetTask2.Result);
			}
			if (_1 != null)
			{
				EnablePipelineStateMask(PipeLineStateMaskType.UpdateDataCache);
				_1(result);
			}
		};
		guildBattleGetDefFormationInfoNetTask.Start();
	}

	private void OnShowPanelEnd(UIProcess _1, bool _1)
	{
		if (m_isFromBattle)
		{
			m_mainCtrl.ShowItemBreakAni(m_breakDefIndex);
			m_isFromBattle = false;
		}
		m_breakDefIndex = -1;
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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

	private void OnGuildBattleInfoGetAck(int _1)
	{
		Debug.Log("GuildBattleAttackUITask.OnGuildBattleInfoGetAck");
		OnRefreshButtonClick(null);
	}
}
