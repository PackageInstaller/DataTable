using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CookingGameAchievementUITask(string p1) : UITask(p1)
{
	private readonly LayerDesc[] m_descArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "HomeCookingAchievementUILayer",
			m_layerResPath = ConstDefine.m_homeCookingAchievementUIPrefab
		}
	};

	private readonly UIControllerDesc[] m_ctrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HomeCookingAchievementUILayer",
			m_attachPath = "./",
			m_ctrlName = "CookingGameAchievementUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CookingGameAchievementUIController")
		}
	};

	private CookingGameAchievementUIController m_controller;

	protected override LayerDesc[] LayerDescArray => m_descArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDescArray;

	public static void StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(CookingGameAchievementUITask).Name);
		if (UIManager.Instance.StartUITask(p2) == null)
		{
			Debug.LogError("CookingGameAchievementUITask is failed");
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_controller = m_uiCtrlArray[0] as CookingGameAchievementUIController;
		m_controller.SetButtonClickListener("m_closeButton", OnCloseBtnClicked);
		m_controller.EventOnRewardBtnClicked += OnRewardBtnClicked;
	}

	protected override void UpdateView()
	{
		List<ILBGamePlayerProcessingMissionBase> p = GameStaticVar.gamePlayer._0024nyD(MissionType.MissionType_HomeCooking).ToList();
		List<ConfigDataMissionInfo> receivedMissionInfosByType = CommonLogicUtil.GetReceivedMissionInfosByType(GameStaticVar.gamePlayer._0024NyD(), MissionType.MissionType_HomeCooking);
		m_controller.UpdateView(p, receivedMissionInfosByType);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_controller.CreateUIProcess("Show"));
		}
	}

	private void OnCloseBtnClicked(UIControllerBase p1)
	{
		PlayUIProcess(m_controller.CreateUIProcess("Close"), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnRewardBtnClicked(int p1)
	{
		Debug.Log($"点击领取任务ID:{p1.ToString()}");
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(p1);
		missionCompletedConfirmReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2))
			{
				Debug.LogError("CookingGameAchievementUITask :: mission completed request equals to null");
			}
			else if (missionCompletedConfirmReqNetTask2.IsNetworkError)
			{
				Debug.LogError("CookingGameAchievementUITask :: mission completed request.IsNetworkError");
			}
			else if (missionCompletedConfirmReqNetTask2.Result == 0)
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.HomeCooking_UpdateAchievementRedPoint);
				StartUpdatePipeLine();
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask2.Rewards);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask2.Result);
			}
		};
		missionCompletedConfirmReqNetTask.Start();
	}
}
