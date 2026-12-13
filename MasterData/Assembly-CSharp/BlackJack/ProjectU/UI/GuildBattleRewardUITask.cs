using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleRewardUITask(string _1) : UITask(_1)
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

	public static void StartUITask(UIIntent _1, int _1 = 0, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		if (!GuildBattleUtil.IsGuildBattleOpen())
		{
			Debug.LogError("GuildBattleRewardUITask.StartUITask GuildBattle is not running");
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam(ParamKey_ToggleIndex, _1);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		if (_1 is UIIntentCustom && _1 != null)
		{
			SendGetInfoReq(_1, _1);
		}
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

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnNewIntent(_1, _1);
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
			int gradeScore = m_playerContext.GamePlayer._0024HSd().GetGuildBattleEntityStaticInfo().BasicInfo.GradeScore;
			int  = 0;
			GuildBattleUtil.ParseGradeScore(gradeScore, out m_curGrade, out );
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true, m_isShowTab));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("GuildBattleRewardUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(false, false), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("GuildBattleRewardUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GuildBattleRank);
	}

	private void OnApplyButtonClick()
	{
		Debug.Log("GuildBattleRewardUITask.OnApplyButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(false, false), _1: true, delegate
		{
			GuildBattleApplyUITask.StartTask(m_currIntent);
			Pause();
		});
	}

	private void OnGradeRewardBoxButtonClick(GuildBattleGrade _1, int _1)
	{
		Debug.Log("GuildBattleRewardUITask.OnGradeRewardBoxButtonClick");
		List<BagItem> list = new List<BagItem>();
		List<int> gradeRankRewardDropGroupIdList = GuildBattleUtil.GetGradeRankRewardDropGroupIdList(_1);
		if (gradeRankRewardDropGroupIdList != null && gradeRankRewardDropGroupIdList.Count > _1)
		{
			foreach (ItemInfo rewardItem in GuildBattleUtil.GetRewardItemList(gradeRankRewardDropGroupIdList.get_Item(_1)))
			{
				list.Add(new BagItem(rewardItem.ItemType, rewardItem.ItemId, rewardItem.Count));
			}
		}
		PreviewRewardUITask.StartUITask(m_currIntent, list);
	}

	private void OnShowPlayerInfoButtonClick(UserSummary _1)
	{
		Debug.Log("GuildBattleRewardUITask.OnRankingListItemClick");
		PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(_1, Vector3.zero, PostionType.Left, m_currIntent);
		if (playerSimpleInfoUITask != null)
		{
			playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
			playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask _1)
	{
		if (_1 != null)
		{
			_1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			_1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask _1, UserSummary _1)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, _1.UserId);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (!m_currPipeLineCtx.m_isRuning && !GuildBattleMainUIUtil.IsInGuild())
		{
			OnBackButtonClick(null);
		}
	}

	private void SendGetInfoReq(UIIntent _1, Action<bool> _1 = null)
	{
		GuildBattleScoreInfoGetReqNetTask guildBattleScoreInfoGetReqNetTask = new GuildBattleScoreInfoGetReqNetTask();
		guildBattleScoreInfoGetReqNetTask.EventOnStop += (Task task) =>
		{
			if ((task as GuildBattleScoreInfoGetReqNetTask).Result != 0)
			{
				if (_1 is UIIntentCustom uIIntentCustom)
				{
					uIIntentCustom.SetParam(ParamKey_ShowTab, false);
				}
				_1(obj: true);
				Debug.Log("GuildBattleDefendSettingUITask.SendGetInfoReq fail");
			}
			if (_1 != null)
			{
				if (_1 is UIIntentCustom uIIntentCustom2)
				{
					uIIntentCustom2.SetParam(ParamKey_ShowTab, m_playerContext.GamePlayer._0024HSd().InBattle());
				}
				_1(obj: true);
			}
		};
		guildBattleScoreInfoGetReqNetTask.Start();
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
			m_isShowTab = uIIntentCustom.GetStructParam<bool>(ParamKey_ShowTab);
			EnablePipelineStateMask(PipeLineStateMaskType.UpdatePanel);
			m_targetToggleIndex = uIIntentCustom.GetStructParam<int>(ParamKey_ToggleIndex);
		}
	}
}
