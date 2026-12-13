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

public class CookingGameAchievementUITask(string _1) : UITask(_1)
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

	public static void StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CookingGameAchievementUITask).Name);
		if (UIManager.Instance.StartUITask(uIIntentReturnable) == null)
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
		List<ILBGamePlayerProcessingMissionBase> list = GameStaticVar.gamePlayer._0024lxD(MissionType.MissionType_HomeCooking).ToList();
		List<ConfigDataMissionInfo> receivedMissionInfosByType = CommonLogicUtil.GetReceivedMissionInfosByType(GameStaticVar.gamePlayer._0024LxD(), MissionType.MissionType_HomeCooking);
		m_controller.UpdateView(list, receivedMissionInfosByType);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_controller.CreateUIProcess("Show"));
		}
	}

	private void OnCloseBtnClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_controller.CreateUIProcess("Close"), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnRewardBtnClicked(int _1)
	{
		Debug.Log($"点击领取任务ID:{_1.ToString()}");
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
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
				Singleton<EventManager>.Instance._0024vNb(EventID.HomeCooking_UpdateAchievementRedPoint);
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
