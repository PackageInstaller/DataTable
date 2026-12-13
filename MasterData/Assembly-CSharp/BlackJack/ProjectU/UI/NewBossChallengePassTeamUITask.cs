using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengePassTeamUITask(string _1) : UITask(_1)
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

	public static void StartUITask(UIIntent _1, RankingListType _1, UserSummary _1, int _1 = 0, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam("UserInfo", _1);
		uIIntentReturnable.SetParam("RankType", _1);
		uIIntentReturnable.SetParam("Params", _1);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
	}

	public static void StartUITask(UIIntent _1, UserSummary _1, BossChallengeExResultInfo _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam("UserInfo", _1);
		uIIntentReturnable.SetParam("ResultInfo", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, true);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		UIIntentCustom customIntent = _1 as UIIntentCustom;
		if (customIntent == null)
		{
			return;
		}
		RankingListType structParam = customIntent.GetStructParam<RankingListType>("RankType");
		UserSummary classParam = customIntent.GetClassParam<UserSummary>("UserInfo");
		int structParam2 = customIntent.GetStructParam<int>("Params");
		if (structParam == RankingListType.RankingListType_BossChallengeExTotalScore)
		{
			NewBossChallengeRankResultInfoNetTask newBossChallengeRankResultInfoNetTask = new NewBossChallengeRankResultInfoNetTask(classParam.UserId, m_playerContext.GamePlayer._0024spd());
			newBossChallengeRankResultInfoNetTask.EventOnStop += (Task task) =>
			{
				bool obj = true;
				NewBossChallengeRankResultInfoNetTask newBossChallengeRankResultInfoNetTask2 = task as NewBossChallengeRankResultInfoNetTask;
				if (newBossChallengeRankResultInfoNetTask2.Result != 0)
				{
					obj = false;
				}
				customIntent.SetParam("ResultInfo", newBossChallengeRankResultInfoNetTask2.ResultInfo);
				if (_1 != null)
				{
					_1(obj);
				}
			};
			newBossChallengeRankResultInfoNetTask.Start();
		}
		else if (JianghuPracticeUtil.SwitchRankTypeToCliqueChallengeType(structParam) != 0 || structParam == RankingListType.RankingListType_CliqueChallengeEnergyAct)
		{
			bool flag = false;
			int num = JianghuPracticeUtil.SwitchRankTypeToCliqueChallengeType(structParam);
			if (structParam == RankingListType.RankingListType_CliqueChallengeEnergyAct)
			{
				num = structParam2;
				flag = true;
			}
			JianghuRankResultInfoNetTask jianghuRankResultInfoNetTask = new JianghuRankResultInfoNetTask(classParam.UserId, num, flag);
			jianghuRankResultInfoNetTask.EventOnStop += (Task task) =>
			{
				bool obj = true;
				JianghuRankResultInfoNetTask jianghuRankResultInfoNetTask2 = task as JianghuRankResultInfoNetTask;
				if (jianghuRankResultInfoNetTask2.Result != 0)
				{
					obj = false;
				}
				customIntent.SetParam("ResultInfo", jianghuRankResultInfoNetTask2.ResultInfo);
				if (_1 != null)
				{
					_1(obj);
				}
			};
			jianghuRankResultInfoNetTask.Start();
		}
		else if (_1 != null)
		{
			_1(obj: false);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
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

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("NewBossChallengePassTeamUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnHeroItemClick(CharSimpleInfo _1)
	{
		Debug.Log("NewBossChallengePassTeamUITask.OnHeroItemClick");
		CharacterSinlgeDetailUITask.StartUITask(_1, null, false);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_userInfo = uIIntentCustom.GetClassParam<UserSummary>("UserInfo");
			m_resultInfo = uIIntentCustom.GetClassParam<object>("ResultInfo");
			m_rankType = uIIntentCustom.GetStructParam<RankingListType>("RankType");
			uIIntentCustom.SetParam("UserInfo", null);
			uIIntentCustom.SetParam("ResultInfo", null);
		}
	}
}
