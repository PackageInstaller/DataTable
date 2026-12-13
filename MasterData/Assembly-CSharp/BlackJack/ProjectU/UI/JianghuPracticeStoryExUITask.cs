using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeStoryExUITask(string _1) : JianghuPracticeStoryUITask(_1)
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

	public static UITaskBase StartUITask(UIIntent _1, List<int> _1, CliqueChallengeMode _1 = CliqueChallengeMode.CliqueChallengeMode_Normal, Action _1 = null, int _1 = 0)
	{
		if (_1 == null || _1.Count == 0)
		{
			Debug.LogError("JianghuPracticeStoryExUITask.StartUITask null or empty storyIds");
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam("StoryId", (_1 != 0 && _1.Contains(_1)) ? _1 : _1.get_Item(0));
		uIIntentReturnable.SetParam("StoryIds", _1);
		uIIntentReturnable.SetParam("CliqueChallengeMode", _1);
		JianghuPracticeStoryExUITask jianghuPracticeStoryExUITask = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as JianghuPracticeStoryExUITask;
		if (jianghuPracticeStoryExUITask == null)
		{
			Debug.LogError("JianghuPracticeStoryExUITask.StartUITask start fail");
		}
		foreach (int item in _1)
		{
			ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(item);
			if (configDataCliqueChallengeCliqueInfo.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				EquipSeparatorWrapper.SendEnterEquipSeparator(configDataCliqueChallengeCliqueInfo.EquipSeparatorType);
			}
		}
		return jianghuPracticeStoryExUITask;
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
		return base.OnNewIntent(_1, _1);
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

	private void OnChangeStoryButtonClick(int _1)
	{
		Debug.Log("JianghuPracticeStoryUITask.OnChangeStoryButtonClick");
		if (m_storyId == _1)
		{
			return;
		}
		int _2 = 0;
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(_1);
		if (!GameStaticVar.gamePlayer._0024lpD(configDataCliqueChallengeCliqueInfo.UnlockFuncType, out _2))
		{
			CommonUtility.ShoGameFunctionOpenMessage(configDataCliqueChallengeCliqueInfo.UnlockFuncType);
			return;
		}
		m_storyId = _1;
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_storyIdList = uIIntentCustom.GetClassParam<List<int>>("StoryIds");
			if (m_storyIdList == null)
			{
				m_storyIdList = new List<int>();
			}
		}
	}
}
