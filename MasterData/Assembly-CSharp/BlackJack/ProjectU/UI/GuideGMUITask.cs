using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GuideGMUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GuideGMUILayer",
			m_layerResPath = ConstDefine.m_guideGMResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GuideGMUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuideGMUIController"),
			m_ctrlName = "GuideGMUIController"
		}
	};

	private GuideGMUIController m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GuideGMUITask StartTask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GuideGMUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is GuideGMUITask result))
		{
			Debug.LogError("start GuideGMUITask error! ");
			return null;
		}
		return result;
	}

	public static GuideGMUITask StartTask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GuideGMUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is GuideGMUITask result))
		{
			Debug.LogError("start GuideGMUITask error! ");
			return null;
		}
		return result;
	}

	public GuideGMUITask(string _1)
		: base(_1)
	{
		RegisterListener();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 255);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		Singleton<GuideManager>.Instance.SetBlockEnableInput(_1: true);
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		Singleton<GuideManager>.Instance.SetBlockEnableInput(_1: true);
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as GuideGMUIController;
		if (m_mainCtrl != null)
		{
			GuideGMUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnReturnBtnClicked = (Action)Delegate.Combine(mainCtrl.actionOnReturnBtnClicked, new Action(OnReturnBtnClicked));
			GuideGMUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.actionOnCompleteCurBtnClicked = (Action)Delegate.Combine(mainCtrl2.actionOnCompleteCurBtnClicked, new Action(OnCompleteCurBtnClicked));
			GuideGMUIController mainCtrl3 = m_mainCtrl;
			mainCtrl3.actionOnCompleteAllBtnClicked = (Action)Delegate.Combine(mainCtrl3.actionOnCompleteAllBtnClicked, new Action(OnCompleteAllBtnClicked));
			GuideGMUIController mainCtrl4 = m_mainCtrl;
			mainCtrl4.actionOnLockAllBtnClicked = (Action)Delegate.Combine(mainCtrl4.actionOnLockAllBtnClicked, new Action(OnLockAllBtnClicked));
			GuideGMUIController mainCtrl5 = m_mainCtrl;
			mainCtrl5.actionOnStartBtnClicked = (Action<GuideGroupInfo>)Delegate.Combine(mainCtrl5.actionOnStartBtnClicked, new Action<GuideGroupInfo>(OnStartBtnClicked));
			GuideGMUIController mainCtrl6 = m_mainCtrl;
			mainCtrl6.actionOnLockBtnClicked = (Action<GuideGroupInfo>)Delegate.Combine(mainCtrl6.actionOnLockBtnClicked, new Action<GuideGroupInfo>(OnLockBtnClicked));
			GuideGMUIController mainCtrl7 = m_mainCtrl;
			mainCtrl7.actionOnUnlockBtnClicked = (Action<GuideGroupInfo>)Delegate.Combine(mainCtrl7.actionOnUnlockBtnClicked, new Action<GuideGroupInfo>(OnUnlockBtnClicked));
			GuideGMUIController mainCtrl8 = m_mainCtrl;
			mainCtrl8.actionOnCompleteBtnClicked = (Action<GuideGroupInfo>)Delegate.Combine(mainCtrl8.actionOnCompleteBtnClicked, new Action<GuideGroupInfo>(OnCompleteBtnClicked));
			GuideGMUIController mainCtrl9 = m_mainCtrl;
			mainCtrl9.actionOnActionBtnClicked = (Action<GuideGroupInfo, GuideStepInfo>)Delegate.Combine(mainCtrl9.actionOnActionBtnClicked, new Action<GuideGroupInfo, GuideStepInfo>(OnActionBtnClicked));
			GuideGMUIController mainCtrl10 = m_mainCtrl;
			mainCtrl10.actionOnResetBtnClicked = (Action<GuideGroupInfo>)Delegate.Combine(mainCtrl10.actionOnResetBtnClicked, new Action<GuideGroupInfo>(OnResetBtnClicked));
			GuideGMUIController mainCtrl11 = m_mainCtrl;
			mainCtrl11.actionOnUnsafeBtnClicked = (Action<GuideGroupInfo>)Delegate.Combine(mainCtrl11.actionOnUnsafeBtnClicked, new Action<GuideGroupInfo>(OnUnsafeBtnClicked));
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			GuideGMUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnReturnBtnClicked = (Action)Delegate.Remove(mainCtrl.actionOnReturnBtnClicked, new Action(OnReturnBtnClicked));
			GuideGMUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.actionOnCompleteCurBtnClicked = (Action)Delegate.Remove(mainCtrl2.actionOnCompleteCurBtnClicked, new Action(OnCompleteCurBtnClicked));
			GuideGMUIController mainCtrl3 = m_mainCtrl;
			mainCtrl3.actionOnCompleteAllBtnClicked = (Action)Delegate.Remove(mainCtrl3.actionOnCompleteAllBtnClicked, new Action(OnCompleteAllBtnClicked));
			GuideGMUIController mainCtrl4 = m_mainCtrl;
			mainCtrl4.actionOnLockAllBtnClicked = (Action)Delegate.Remove(mainCtrl4.actionOnLockAllBtnClicked, new Action(OnLockAllBtnClicked));
			GuideGMUIController mainCtrl5 = m_mainCtrl;
			mainCtrl5.actionOnStartBtnClicked = (Action<GuideGroupInfo>)Delegate.Remove(mainCtrl5.actionOnStartBtnClicked, new Action<GuideGroupInfo>(OnStartBtnClicked));
			GuideGMUIController mainCtrl6 = m_mainCtrl;
			mainCtrl6.actionOnLockBtnClicked = (Action<GuideGroupInfo>)Delegate.Remove(mainCtrl6.actionOnLockBtnClicked, new Action<GuideGroupInfo>(OnLockBtnClicked));
			GuideGMUIController mainCtrl7 = m_mainCtrl;
			mainCtrl7.actionOnUnlockBtnClicked = (Action<GuideGroupInfo>)Delegate.Remove(mainCtrl7.actionOnUnlockBtnClicked, new Action<GuideGroupInfo>(OnUnlockBtnClicked));
			GuideGMUIController mainCtrl8 = m_mainCtrl;
			mainCtrl8.actionOnCompleteBtnClicked = (Action<GuideGroupInfo>)Delegate.Remove(mainCtrl8.actionOnCompleteBtnClicked, new Action<GuideGroupInfo>(OnCompleteBtnClicked));
			GuideGMUIController mainCtrl9 = m_mainCtrl;
			mainCtrl9.actionOnActionBtnClicked = (Action<GuideGroupInfo, GuideStepInfo>)Delegate.Remove(mainCtrl9.actionOnActionBtnClicked, new Action<GuideGroupInfo, GuideStepInfo>(OnActionBtnClicked));
			GuideGMUIController mainCtrl10 = m_mainCtrl;
			mainCtrl10.actionOnResetBtnClicked = (Action<GuideGroupInfo>)Delegate.Remove(mainCtrl10.actionOnResetBtnClicked, new Action<GuideGroupInfo>(OnResetBtnClicked));
			GuideGMUIController mainCtrl11 = m_mainCtrl;
			mainCtrl11.actionOnUnsafeBtnClicked = (Action<GuideGroupInfo>)Delegate.Remove(mainCtrl11.actionOnUnsafeBtnClicked, new Action<GuideGroupInfo>(OnUnsafeBtnClicked));
		}
		UnregisterListener();
	}

	private void RegisterListener()
	{
	}

	private void UnregisterListener()
	{
	}

	private void OnReturnBtnClicked()
	{
		Pause();
		Singleton<GuideManager>.Instance.SetBlockEnableInput(_1: false);
	}

	private void OnCompleteCurBtnClicked()
	{
		Pause();
		Singleton<GuideManager>.Instance.SkipCurGuide();
	}

	private void OnCompleteAllBtnClicked()
	{
		Singleton<GuideManager>.Instance.CompleteAllGuide();
		StartUpdatePipeLine();
	}

	private void OnLockAllBtnClicked()
	{
		Singleton<GuideManager>.Instance.DisableAllGuide();
		StartUpdatePipeLine();
	}

	private void OnStartBtnClicked(GuideGroupInfo _1)
	{
		Singleton<GuideManager>.Instance.ManualTriggerGuide(_1.id);
		StartUpdatePipeLine();
	}

	private void OnLockBtnClicked(GuideGroupInfo _1)
	{
		if (Singleton<GuideManager>.Instance.CheckStepGroupRunning(_1.id))
		{
			Singleton<GuideManager>.Instance.ResetAllState();
		}
		_1.enabled = false;
		StartUpdatePipeLine();
	}

	private void OnUnlockBtnClicked(GuideGroupInfo _1)
	{
		_1.enabled = true;
		StartUpdatePipeLine();
	}

	private void OnCompleteBtnClicked(GuideGroupInfo _1)
	{
		if (Singleton<GuideManager>.Instance.CheckStepGroupRunning(_1.id))
		{
			Singleton<GuideManager>.Instance.ResetAllState();
		}
		Singleton<GuideManager>.Instance.SendCompleteGuideGroup(_1.id);
		StartUpdatePipeLine();
	}

	private void OnActionBtnClicked(GuideGroupInfo _1, GuideStepInfo _1)
	{
		if (Singleton<GuideManager>.Instance.CheckStepGroupRunning(_1.id))
		{
			Singleton<GuideManager>.Instance.ResetAllState();
		}
		Singleton<GuideManager>.Instance.GuideFromStep(_1, _1);
	}

	private void OnResetBtnClicked(GuideGroupInfo _1)
	{
		CommandLineModuleNet.GMCmd.SendGMCmdReq("clearuserguide " + _1.id, delegate
		{
			Singleton<GuideManager>.Instance.ResetGuideGroup(_1.id, _1: false);
			Singleton<GuideManager>.Instance.RestartAllTrigger();
			StartUpdatePipeLine();
		});
	}

	private void OnUnsafeBtnClicked(GuideGroupInfo _1)
	{
		for (int num = _1.firstStep.config.TriggerConditionList.Count - 1; num >= 0; num--)
		{
			UserGuideTriggerConditionInfo userGuideTriggerConditionInfo = _1.firstStep.config.TriggerConditionList.get_Item(num);
			if (userGuideTriggerConditionInfo.Type == UserGuideTriggerConditionType.UserGuideTriggerConditionType_GuideGroupNotFinished || userGuideTriggerConditionInfo.Type == UserGuideTriggerConditionType.UserGuideTriggerConditionType_RiftLevelNotFinished || userGuideTriggerConditionInfo.Type == UserGuideTriggerConditionType.UserGuideTriggerConditionType_ScenarioNotFinished)
			{
				_1.firstStep.config.TriggerConditionList.RemoveAt(num);
			}
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateGroupState();
	}
}
