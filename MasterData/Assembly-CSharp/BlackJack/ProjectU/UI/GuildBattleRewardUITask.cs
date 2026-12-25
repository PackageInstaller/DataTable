using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleRewardUITask(string p1) : UITask(p1)
{
	protected enum PipeLineStateMaskType
	{
		UpdatePanel
	}

	private GuildBattleGrade m_curGrade;

	private List<GuildBattleEntityGroupInfo.EntitySummary> m_guildInfoList = new List<GuildBattleEntityGroupInfo.EntitySummary>();

	private GuildBattleRewardUIController m_mainCtrl;

	private bool m_isShowTab;

	private int m_targetToggleIndex;

	private static string ParamKey_ShowTab = "ShowTab";

	private static string ParamKey_ToggleIndex = "ToggleIndex";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GuildBattleRewardUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/UnionBattleRewardUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GuildBattleRewardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattleRewardUIController"),
			m_ctrlName = "GuildBattleRewardUIController"
		}
	};

	public static string TaskName = "GuildBattleRewardUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, int p2 = 0, Action<bool> p3 = null, Action<bool> p4 = null)
	{
		if (!GuildBattleUtil.IsGuildBattleOpen())
		{
			Debug.LogError("GuildBattleRewardUITask.StartUITask GuildBattle is not running");
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
		uIIntentReturnable.SetParam(ParamKey_ToggleIndex, p2);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, p3, p3: true, p4);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentCustom && p2 != null)
		{
			SendGetInfoReq(p1, p2);
		}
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

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.EventOnApplyButtonClick -= OnApplyButtonClick;
			m_mainCtrl.EventOnGradeRewardBoxButtonClick -= OnGradeRewardBoxButtonClick;
			m_mainCtrl.EventOnShowPlayerSummaryButtonClick -= OnShowPlayerInfoButtonClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GuildBattleRewardUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.EventOnApplyButtonClick += OnApplyButtonClick;
			m_mainCtrl.EventOnGradeRewardBoxButtonClick += OnGradeRewardBoxButtonClick;
			m_mainCtrl.EventOnShowPlayerSummaryButtonClick += OnShowPlayerInfoButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.UpdatePanel);
			m_guildInfoList = GuildBattleUtil.GetGuildBattleRankList();
			int gradeScore = m_playerContext.GamePlayer._0024oyd().GetGuildBattleEntityStaticInfo().BasicInfo.GradeScore;
			int p = 0;
			GuildBattleUtil.ParseGradeScore(gradeScore, out m_curGrade, out p);
			if (!m_isShowTab)
			{
				m_targetToggleIndex = 2;
			}
		}
	}

	protected override void UpdateView()
	{
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.UpdatePanel))
		{
			m_mainCtrl.UpdateToggle(m_isShowTab, m_targetToggleIndex);
			m_mainCtrl.UpdatePanel(m_curGrade, m_isShowTab, m_guildInfoList);
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true, m_isShowTab));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("GuildBattleRewardUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("GuildBattleRewardUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GuildBattleRank);
	}

	private void OnApplyButtonClick()
	{
		Debug.Log("GuildBattleRewardUITask.OnApplyButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			GuildBattleApplyUITask.StartTask(m_currIntent);
			Pause();
		});
	}

	private void OnGradeRewardBoxButtonClick(GuildBattleGrade p1, int p2)
	{
		Debug.Log("GuildBattleRewardUITask.OnGradeRewardBoxButtonClick");
		List<BagItem> list = new List<BagItem>();
		List<int> gradeRankRewardDropGroupIdList = GuildBattleUtil.GetGradeRankRewardDropGroupIdList(p1);
		if (gradeRankRewardDropGroupIdList != null && gradeRankRewardDropGroupIdList.Count > p2)
		{
			foreach (ItemInfo rewardItem in GuildBattleUtil.GetRewardItemList(gradeRankRewardDropGroupIdList.get_Item(p2)))
			{
				list.Add(new BagItem(rewardItem.ItemType, rewardItem.ItemId, rewardItem.Count));
			}
		}
		PreviewRewardUITask.StartUITask(m_currIntent, list);
	}

	private void OnShowPlayerInfoButtonClick(UserSummary p1)
	{
		Debug.Log("GuildBattleRewardUITask.OnRankingListItemClick");
		PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(p1, Vector3.zero, PostionType.Left, m_currIntent);
		if (playerSimpleInfoUITask != null)
		{
			playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
			playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask p1)
	{
		if (p1 != null)
		{
			p1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			p1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask p1, UserSummary p2)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, p2.UserId);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (!m_currPipeLineCtx.m_isRuning && !GuildBattleMainUIUtil.IsInGuild())
		{
			OnBackButtonClick(null);
		}
	}

	private void SendGetInfoReq(UIIntent p1, Action<bool> p2 = null)
	{
		GuildBattleScoreInfoGetReqNetTask guildBattleScoreInfoGetReqNetTask = new GuildBattleScoreInfoGetReqNetTask();
		guildBattleScoreInfoGetReqNetTask.EventOnStop += (Task task) =>
		{
			if ((task as GuildBattleScoreInfoGetReqNetTask).Result != 0)
			{
				if (p1 is UIIntentCustom uIIntentCustom)
				{
					uIIntentCustom.SetParam(ParamKey_ShowTab, false);
				}
				p2(obj: true);
				Debug.Log("GuildBattleDefendSettingUITask.SendGetInfoReq fail");
			}
			if (p2 != null)
			{
				if (p1 is UIIntentCustom uIIntentCustom2)
				{
					uIIntentCustom2.SetParam(ParamKey_ShowTab, m_playerContext.GamePlayer._0024oyd().InBattle());
				}
				p2(obj: true);
			}
		};
		guildBattleScoreInfoGetReqNetTask.Start();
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
			m_isShowTab = uIIntentCustom.GetStructParam<bool>(ParamKey_ShowTab);
			EnablePipelineStateMask(PipeLineStateMaskType.UpdatePanel);
			m_targetToggleIndex = uIIntentCustom.GetStructParam<int>(ParamKey_ToggleIndex);
		}
	}
}
