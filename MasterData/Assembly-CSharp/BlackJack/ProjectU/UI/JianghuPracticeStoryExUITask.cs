using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeStoryExUITask(string p1) : JianghuPracticeStoryUITask(p1)
{
	private JianghuPracticeStoryExUIController m_mainCtrl;

	private List<int> m_storyIdList;

	private const string ParamKey_StoryIds = "StoryIds";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JianghuPracticeStoryExUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiangHu_ABS/FuSangTreeCompetitionUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JianghuPracticeStoryExUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JianghuPracticeStoryExUIController"),
			m_ctrlName = "JianghuPracticeStoryExUIController"
		}
	};

	public new static string TaskName = "JianghuPracticeStoryExUITask";

	protected override string DefaultUIPrefabPath => "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiangHu_ABS/FuSangTreeCompetitionUIPrefab.prefab";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UITaskBase StartUITask(UIIntent p1, List<int> p2, CliqueChallengeMode p3 = CliqueChallengeMode.CliqueChallengeMode_Normal, Action p4 = null, int p5 = 0)
	{
		if (p2 == null || p2.Count == 0)
		{
			Debug.LogError("JianghuPracticeStoryExUITask.StartUITask null or empty storyIds");
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
		uIIntentReturnable.SetParam("StoryId", (p5 != 0 && p2.Contains(p5)) ? p5 : p2.get_Item(0));
		uIIntentReturnable.SetParam("StoryIds", p2);
		uIIntentReturnable.SetParam("CliqueChallengeMode", p3);
		JianghuPracticeStoryExUITask jianghuPracticeStoryExUITask = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p4) as JianghuPracticeStoryExUITask;
		if (jianghuPracticeStoryExUITask == null)
		{
			Debug.LogError("JianghuPracticeStoryExUITask.StartUITask start fail");
		}
		foreach (int item in p2)
		{
			ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(item);
			if (configDataCliqueChallengeCliqueInfo.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				EquipSeparatorWrapper.SendEnterEquipSeparator(configDataCliqueChallengeCliqueInfo.EquipSeparatorType);
			}
		}
		return jianghuPracticeStoryExUITask;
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
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnStoryToggleClick -= OnChangeStoryButtonClick;
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ClearAllRes();
		}
		base.OnPause();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as JianghuPracticeStoryExUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnStoryToggleClick += OnChangeStoryButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeStory);
		}
		return true;
	}

	protected override void PostOnLoadAllResCompleted()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.ClearAllRes();
			m_mainCtrl.ResetStoryRes();
		}
		base.PostOnLoadAllResCompleted();
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
		base.UpdateDataCache();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitStoryList(m_storyIdList);
		}
		m_mainCtrl.UpdateStoryList(m_mode, m_storyId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeStory))
		{
			m_mainCtrl.SetMapChangeState();
		}
		base.UpdateView();
	}

	protected override void OnDescButtonClick()
	{
		Debug.Log("JianghuPracticeStoryEXUITask.OnDescButtonClick");
		base.OnDescButtonClick();
	}

	private void OnChangeStoryButtonClick(int p1)
	{
		Debug.Log("JianghuPracticeStoryUITask.OnChangeStoryButtonClick");
		if (m_storyId == p1)
		{
			return;
		}
		int p2 = 0;
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(p1);
		if (!GameStaticVar.gamePlayer._0024dVD(configDataCliqueChallengeCliqueInfo.UnlockFuncType, out p2))
		{
			CommonUtility.ShoGameFunctionOpenMessage(configDataCliqueChallengeCliqueInfo.UnlockFuncType);
			return;
		}
		m_storyId = p1;
		m_mode = CliqueChallengeMode.CliqueChallengeMode_Normal;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ClearMoveState();
			m_mainCtrl.ChangeStory();
		}
		EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
		EnablePipelineStateMask(PipeLineStateMaskType.ChangeStory);
		EnablePipelineStateMask(PipeLineStateMaskType.HideLevelDesc);
		StartUpdatePipeLine();
	}

	protected override int GetFaBaoEnergyActivityId()
	{
		return JianghuPracticeUtil.GetFaBaoEnergyActivityId(m_mode, m_storyIdList);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_storyIdList = uIIntentCustom.GetClassParam<List<int>>("StoryIds");
			if (m_storyIdList == null)
			{
				m_storyIdList = new List<int>();
			}
		}
	}
}
