using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengePassTeamUITask(string p1) : UITask(p1)
{
	private NewBossChallengePassTeamUIController m_mainCtrl;

	private object m_resultInfo;

	private UserSummary m_userInfo;

	private RankingListType m_rankType;

	private const string ParamKey_UserInfo = "UserInfo";

	private const string ParamKey_ResultInfo = "ResultInfo";

	private const string ParamKey_RankType = "RankType";

	private const string ParamKey_RankParam = "Params";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BossChallengePassTeamUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BossChallengePrefab_ABS/PassTeamUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BossChallengePassTeamUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.NewBossChallengePassTeamUIController"),
			m_ctrlName = "NewBossChallengePassTeamUIController"
		}
	};

	public static string TaskName = "NewBossChallengePassTeamUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, RankingListType p2, UserSummary p3, int p4 = 0, Action<bool> p5 = null, Action<bool> p6 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
		uIIntentReturnable.SetParam("UserInfo", p3);
		uIIntentReturnable.SetParam("RankType", p2);
		uIIntentReturnable.SetParam("Params", p4);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, p5, p3: true, p6);
	}

	public static void StartUITask(UIIntent p1, UserSummary p2, BossChallengeExResultInfo p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
		uIIntentReturnable.SetParam("UserInfo", p2);
		uIIntentReturnable.SetParam("ResultInfo", p3);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		UIIntentCustom customIntent = p1 as UIIntentCustom;
		if (customIntent == null)
		{
			return;
		}
		RankingListType structParam = customIntent.GetStructParam<RankingListType>("RankType");
		UserSummary classParam = customIntent.GetClassParam<UserSummary>("UserInfo");
		int structParam2 = customIntent.GetStructParam<int>("Params");
		if (structParam == RankingListType.RankingListType_BossChallengeExTotalScore)
		{
			NewBossChallengeRankResultInfoNetTask newBossChallengeRankResultInfoNetTask = new NewBossChallengeRankResultInfoNetTask(classParam.UserId, m_playerContext.GamePlayer._0024yUd());
			newBossChallengeRankResultInfoNetTask.EventOnStop += (Task task) =>
			{
				bool obj = true;
				NewBossChallengeRankResultInfoNetTask newBossChallengeRankResultInfoNetTask2 = task as NewBossChallengeRankResultInfoNetTask;
				if (newBossChallengeRankResultInfoNetTask2.Result != 0)
				{
					obj = false;
				}
				customIntent.SetParam("ResultInfo", newBossChallengeRankResultInfoNetTask2.ResultInfo);
				if (p2 != null)
				{
					p2(obj);
				}
			};
			newBossChallengeRankResultInfoNetTask.Start();
		}
		else if (JianghuPracticeUtil.SwitchRankTypeToCliqueChallengeType(structParam) != 0 || structParam == RankingListType.RankingListType_CliqueChallengeEnergyAct)
		{
			bool p3 = false;
			int p4 = JianghuPracticeUtil.SwitchRankTypeToCliqueChallengeType(structParam);
			if (structParam == RankingListType.RankingListType_CliqueChallengeEnergyAct)
			{
				p4 = structParam2;
				p3 = true;
			}
			JianghuRankResultInfoNetTask jianghuRankResultInfoNetTask = new JianghuRankResultInfoNetTask(classParam.UserId, p4, p3);
			jianghuRankResultInfoNetTask.EventOnStop += (Task task) =>
			{
				bool obj = true;
				JianghuRankResultInfoNetTask jianghuRankResultInfoNetTask2 = task as JianghuRankResultInfoNetTask;
				if (jianghuRankResultInfoNetTask2.Result != 0)
				{
					obj = false;
				}
				customIntent.SetParam("ResultInfo", jianghuRankResultInfoNetTask2.ResultInfo);
				if (p2 != null)
				{
					p2(obj);
				}
			};
			jianghuRankResultInfoNetTask.Start();
		}
		else if (p2 != null)
		{
			p2(obj: false);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.EventOnHeroItemClick -= OnHeroItemClick;
		}
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as NewBossChallengePassTeamUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.EventOnHeroItemClick += OnHeroItemClick;
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return base.CollectAllDynamicResForLoad();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_userInfo, m_resultInfo, m_rankType);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("NewBossChallengePassTeamUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnHeroItemClick(CharSimpleInfo p1)
	{
		Debug.Log("NewBossChallengePassTeamUITask.OnHeroItemClick");
		CharacterSinlgeDetailUITask.StartUITask(p1, null, p3: false);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_userInfo = uIIntentCustom.GetClassParam<UserSummary>("UserInfo");
			m_resultInfo = uIIntentCustom.GetClassParam<object>("ResultInfo");
			m_rankType = uIIntentCustom.GetStructParam<RankingListType>("RankType");
			uIIntentCustom.SetParam("UserInfo", null);
			uIIntentCustom.SetParam("ResultInfo", null);
		}
	}
}
