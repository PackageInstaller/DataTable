using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameBetListUITask(string p1) : UITask(typeof(BotGameBetListUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		SwitchPrePage,
		SwitchNextPage
	}

	private static string ParamKey_BotTopUsers = "BotTopUsers";

	private static string ParamKey_MyBotUsers = "MyBotUsers";

	private static string ParamKey_BotUserInfos = "BotUserInfos";

	private static string ParamKey_UsersSummarys = "UsersSummarys";

	private static string ParamKey_Index = "Index";

	private float m_timeTicker = 1f;

	private int m_index;

	private int m_botCount;

	private List<string> m_botTopUsers;

	private List<string> m_showUserList = new List<string>();

	private Dictionary<string, int> m_usersWeightDic = new Dictionary<string, int>();

	private Dictionary<string, int> m_myBotUsers;

	private Dictionary<string, BotGameDisplayInfo> m_botUserInfos;

	private Dictionary<string, UserSummary> m_usersSummarys;

	private BotGameBetListUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BotGameBetListUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuListUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameBetListUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameBetListUIController"),
			m_ctrlName = "BotGameBetListUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action<bool> p2 = null, Action<bool> p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(BotGameBetListUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_Index, 0);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, p2, p3: true, p3);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		UIIntentCustom customIntent = p1 as UIIntentCustom;
		if (customIntent == null)
		{
			return;
		}
		BotGameGetBotListNetTask botGameGetBotListNetTask = new BotGameGetBotListNetTask();
		botGameGetBotListNetTask.EventOnStop += (Task task) =>
		{
			BotGameGetBotListNetTask botGameGetBotListNetTask2 = task as BotGameGetBotListNetTask;
			if ((botGameGetBotListNetTask2 == null || botGameGetBotListNetTask2.IsNetworkError || botGameGetBotListNetTask2.Result != 0) && p2 != null)
			{
				p2(obj: false);
			}
			else
			{
				customIntent.SetParam(ParamKey_BotTopUsers, botGameGetBotListNetTask2.BotTopUsers);
				customIntent.SetParam(ParamKey_BotUserInfos, botGameGetBotListNetTask2.BotUserInfos);
				customIntent.SetParam(ParamKey_UsersSummarys, botGameGetBotListNetTask2.UsersSummarys);
				if (p2 != null)
				{
					p2(obj: true);
				}
			}
		};
		botGameGetBotListNetTask.Start();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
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
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_preButton", null);
			m_mainCtrl.SetButtonClickListener("m_nextButton", null);
			m_mainCtrl.SetButtonClickListener("m_storeBtn", null);
			m_mainCtrl.SetButtonClickListener("m_ruleBtn", null);
			m_mainCtrl.SetButtonClickListener("m_kuiXingButton", null);
			m_mainCtrl.SetButtonClickListener("m_rankRewardButton", null);
			m_mainCtrl.SetButtonClickListener("m_popularityWinnersButton", null);
			m_mainCtrl.EventOnBetItemDetailButtonClick -= OnPlayerDetailButtonClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BotGameBetListUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_preButton", OnPreButtonClick);
			m_mainCtrl.SetButtonClickListener("m_nextButton", OnNextButtonClick);
			m_mainCtrl.SetButtonClickListener("m_storeBtn", OnStoreButtonClick);
			m_mainCtrl.SetButtonClickListener("m_ruleBtn", OnRuleButtonClick);
			m_mainCtrl.SetButtonClickListener("m_kuiXingButton", OnKuiXingBtnClick);
			m_mainCtrl.SetButtonClickListener("m_rankRewardButton", OnRankRewardButtonClick);
			m_mainCtrl.SetButtonClickListener("m_popularityWinnersButton", OnPopularityWinnersClick);
			m_mainCtrl.EventOnBetItemDetailButtonClick += OnPlayerDetailButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_botCount = 0;
		m_myBotUsers = BotGameUtility.GetMyBotUserInfos();
		foreach (KeyValuePair<string, int> myBotUser in m_myBotUsers)
		{
			m_botCount += myBotUser.Value;
		}
		m_timeTicker = 0f;
		m_showUserList.Clear();
		m_showUserList.AddRange(m_myBotUsers.Keys);
		foreach (string botTopUser in m_botTopUsers)
		{
			if (m_showUserList.Count >= m_botTopUsers.Count)
			{
				break;
			}
			if (!m_myBotUsers.ContainsKey(botTopUser))
			{
				m_showUserList.Add(botTopUser);
			}
		}
		m_usersWeightDic.Clear();
		foreach (string showUser in m_showUserList)
		{
			int num = 0;
			if (!m_botUserInfos.TryGetValue(showUser, out var value))
			{
				m_usersWeightDic.set_Item(showUser, num);
				continue;
			}
			foreach (KeyValuePair<int, BotGameJoinModeInfo> joinModeInfo in value.JoinModeInfos)
			{
				List<int> botGameJoinModeInfoRankKeyList = BotGameUtility.GetBotGameJoinModeInfoRankKeyList(joinModeInfo.Value);
				num += BotGameUtility.GetBotGameDisplayRankWeight(joinModeInfo.Value, botGameJoinModeInfoRankKeyList);
			}
			m_usersWeightDic.set_Item(showUser, num);
		}
		m_showUserList.Sort((string p1, string p2) =>
		{
			int num2 = ((!m_myBotUsers.ContainsKey(p1) || m_myBotUsers.get_Item(p1) <= 0) ? 1 : (-1));
			int num3 = ((!m_myBotUsers.ContainsKey(p2) || m_myBotUsers.get_Item(p2) <= 0) ? 1 : (-1));
			return (num2 != num3) ? (num2 - num3) : (m_usersWeightDic.get_Item(p2) - m_usersWeightDic.get_Item(p1));
		});
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel(m_showUserList, m_myBotUsers, m_botUserInfos, m_usersSummarys);
		}
		m_mainCtrl.UpdatePanel(m_index, m_botCount);
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchNextPage) || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchPrePage))
		{
			m_mainCtrl.SwitchPage(IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchNextPage));
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		m_timeTicker -= Time.unscaledDeltaTime;
		if (m_mainCtrl != null && m_timeTicker < 0.0001f)
		{
			m_mainCtrl.UpdateTime();
			m_timeTicker = 1f;
		}
	}

	private void OnPopularityWinnersClick(UIControllerBase p1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
		if (botGameGSEntryInfo != null)
		{
			BotGamePopularityWinnersUITask.StartUITask(botGameGSEntryInfo.EntryId);
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameBetListUITask.OnBackButtonClick");
		ReturnPrevUITask();
		Pause();
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameBetListUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGameBetList);
	}

	private void OnPreButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameBetListUITask.OnPreButtonClick");
		if (m_index - 1 >= 0)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchPrePage);
			m_index--;
			StartUpdatePipeLine();
		}
	}

	private void OnNextButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameBetListUITask.OnNextButtonClick");
		if ((m_index + 1) * 5 < m_showUserList.Count)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchNextPage);
			m_index++;
			StartUpdatePipeLine();
		}
	}

	private void OnPlayerDetailButtonClick(string p1)
	{
		Debug.Log("BotGameBetListUITask.OnPlayerDetailButtonClick");
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam(ParamKey_Index, m_index);
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			BotGameFormationShowUITask.StartUITask(m_currIntent, m_usersSummarys.get_Item(p1), m_botUserInfos.get_Item(p1), () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(BotGameFormationShowUITask));
			});
			Pause();
		});
	}

	private void OnStoreButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameBetListUITask.OnStoreButtonClickButtonClick");
		List<ILBOperationalActivityBase> list = m_playerContext.GamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_BotGame).ToList();
		if (list.Count == 0)
		{
			Debug.LogError("in OnStoreButtonClickButtonClick,, OperationalActivityType_BaoQingTian isnull ");
			return;
		}
		int? storeId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(list.get_Item(0)._0024eke());
		if (!storeId.HasValue)
		{
			Debug.LogError("ActivityStoreExchangeUITask storeId is null !");
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ActivityStoreExchangeUITask.StartTask(storeId.Value, m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
			});
			Pause();
		});
	}

	private void OnRankRewardButtonClick(UIControllerBase p1)
	{
		BotGameRankRewardUITask.StartTask();
	}

	private void OnRuleButtonClick(UIControllerBase p1)
	{
		BotGameBetRuleUITask.StartUITask();
	}

	private void OnKuiXingBtnClick(UIControllerBase p1)
	{
		BotGameChampionsListUITask.StartUITask(m_currIntent, null, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_botTopUsers = uIIntentCustom.GetClassParam<List<string>>(ParamKey_BotTopUsers);
			m_botUserInfos = uIIntentCustom.GetClassParam<Dictionary<string, BotGameDisplayInfo>>(ParamKey_BotUserInfos);
			m_usersSummarys = uIIntentCustom.GetClassParam<Dictionary<string, UserSummary>>(ParamKey_UsersSummarys);
			m_index = uIIntentCustom.GetStructParam<int>(ParamKey_Index);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}
}
