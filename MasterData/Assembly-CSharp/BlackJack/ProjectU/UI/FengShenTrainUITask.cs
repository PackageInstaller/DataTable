using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainUITask(string _1) : UITask(typeof(FengShenTrainUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		Changeschedule
	}

	private const int m_maxScheduleCount = 4;

	private FengShenTrainUIController m_mainCtrl;

	private FengShenTrainAssistantListUIController m_assistantListCtrl;

	private FengShenRoundInfo m_roundInfo;

	private FengShenTrainingInfo m_trainInfo;

	private FengShenTrainingInfo m_scheduleTrainInfo;

	private List<int> m_scheduleEfficientList = new List<int>(4);

	private List<int> m_trainCommandEfficientList = new List<int>();

	private int m_targetSkillId;

	private List<FengShenTrainingInstructionInfo> m_scheduleInfoList = new List<FengShenTrainingInstructionInfo>(4);

	public Dictionary<FengShenTrainingPropertyType, int> m_changedProperties = new Dictionary<FengShenTrainingPropertyType, int>();

	private List<FengShenTrainingInstructionInfo> m_trainCommandInfoList = new List<FengShenTrainingInstructionInfo>();

	private List<FengShenTrainingInstructionInfo> m_rewardCommandInfoList = new List<FengShenTrainingInstructionInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FengShenTrainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengShenTrainningUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenTrainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenTrainUIController"),
			m_ctrlName = "FengShenTrainUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenTrainUILayer",
			m_attachPath = "./Root/ZhuJiaoPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenTrainAssistantListUIController"),
			m_ctrlName = "FengShenTrainUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FengShenTrainUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FengShenTrainUITask).Name);
		FengShenTrainUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as FengShenTrainUITask;
		if (obj == null)
		{
			Debug.LogError("start FengShenTrainUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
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
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_targetSkillButton", null);
			m_mainCtrl.SetButtonClickListener("m_assistantButton", null);
			m_mainCtrl.SetButtonClickListener("m_trainButton", null);
			m_mainCtrl.SetButtonClickListener("m_commandTrainButton", null);
			m_mainCtrl.SetButtonClickListener("m_commandRewardButton", null);
			m_mainCtrl.SetButtonClickListener("m_targetSkillRemoveButton", null);
			m_mainCtrl.EventOnScheduleItemClick -= OnScheduleItemClick;
			m_mainCtrl.EventOnTrainCommandItemClick -= OnTrainCommandItemClick;
			m_mainCtrl.EventOnRewardCommandItemClick -= OnRewardCommandItemClick;
		}
		if (m_assistantListCtrl != null)
		{
			m_assistantListCtrl.EventOnSelectButtonClick -= OnAssistantSelectButtonClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FengShenTrainUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_targetSkillButton", OnLearningSkillIconClick);
			m_mainCtrl.SetButtonClickListener("m_assistantButton", OnAssistantButtonClick);
			m_mainCtrl.SetButtonClickListener("m_commandTrainButton", OnTrainCommandToggleClick);
			m_mainCtrl.SetButtonClickListener("m_commandRewardButton", OnRewardCommandToggleClick);
			m_mainCtrl.SetButtonClickListener("m_trainButton", OnTrainButtonClick);
			m_mainCtrl.SetButtonClickListener("m_targetSkillRemoveButton", OnTargetSkillRemoveClick);
			m_mainCtrl.EventOnScheduleItemClick += OnScheduleItemClick;
			m_mainCtrl.EventOnTrainCommandItemClick += OnTrainCommandItemClick;
			m_mainCtrl.EventOnRewardCommandItemClick += OnRewardCommandItemClick;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_assistantListCtrl = m_uiCtrlArray[1] as FengShenTrainAssistantListUIController;
		}
		if (m_assistantListCtrl != null)
		{
			m_assistantListCtrl.EventOnSelectButtonClick += OnAssistantSelectButtonClick;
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
			m_roundInfo = GameStaticVar.gamePlayer._0024jwd();
			m_trainInfo = FengShenEventUtil.GetTrainingInfo();
			m_scheduleTrainInfo = m_trainInfo._0024eHb();
			m_trainCommandInfoList.Clear();
			m_rewardCommandInfoList.Clear();
			foreach (FengShenTrainingInstructionInfo instructionInfo in m_trainInfo.InstructionInfos)
			{
				if (ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(instructionInfo.Id).Type == FengShenTrainingInstructionType.FengShenTrainingInstructionType_Morale)
				{
					m_rewardCommandInfoList.Add(instructionInfo);
				}
				else
				{
					m_trainCommandInfoList.Add(instructionInfo);
				}
			}
			m_changedProperties.Clear();
			foreach (KeyValuePair<FengShenTrainingPropertyType, int> property in m_trainInfo.Properties)
			{
				m_changedProperties.set_Item(property.Key, property.Value);
			}
			m_targetSkillId = FengShenGameUtil.GetLocalTargetPracticeNodeId();
			while (m_scheduleEfficientList.Count < 4)
			{
				m_scheduleEfficientList.Add(0);
			}
			for (int i = 0; i < m_scheduleEfficientList.Count; i++)
			{
				m_scheduleEfficientList.set_Item(i, 0);
			}
			while (m_trainCommandEfficientList.Count < m_trainCommandInfoList.Count)
			{
				m_trainCommandEfficientList.Add(0);
			}
			for (int j = 0; j < m_trainCommandEfficientList.Count; j++)
			{
				m_trainCommandEfficientList.set_Item(j, 0);
			}
			while (m_scheduleInfoList.Count < 4)
			{
				m_scheduleInfoList.Add(null);
			}
			for (int k = 0; k < m_scheduleInfoList.Count; k++)
			{
				m_scheduleInfoList.set_Item(k, (FengShenTrainingInstructionInfo)null);
			}
			EnablePipelineStateMask(PipeLineStateMaskType.Changeschedule);
		}
		if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.Changeschedule))
		{
			return;
		}
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> property2 in m_trainInfo.Properties)
		{
			m_changedProperties.set_Item(property2.Key, property2.Value);
		}
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> property3 in m_trainInfo.Properties)
		{
			m_scheduleTrainInfo.Properties.set_Item(property3.Key, property3.Value);
		}
		m_scheduleTrainInfo.ExecInstructionInfos.Clear();
		for (int l = 0; l < m_scheduleInfoList.Count && m_scheduleInfoList.get_Item(l) != null; l++)
		{
			m_scheduleTrainInfo.ExecInstructionInfos.Add(new FengShenTrainingExecInstructionInfo
			{
				Id = m_scheduleInfoList.get_Item(l).Id,
				Index = l
			});
		}
		for (int m = 0; m < m_scheduleEfficientList.Count; m++)
		{
			m_scheduleEfficientList.set_Item(m, 0);
		}
		for (int n = 0; n < m_trainCommandEfficientList.Count; n++)
		{
			m_trainCommandEfficientList.set_Item(n, 0);
		}
		if (m_scheduleTrainInfo.ExecInstructionInfos.Count > 0)
		{
			for (int num = 0; num < m_scheduleTrainInfo.ExecInstructionInfos.Count; num++)
			{
				FengShenTrainingEffectMultipleResultInfo fengShenTrainingEffectMultipleResultInfo = GameStaticVar.gamePlayer._0024Qwd(m_scheduleTrainInfo, m_scheduleTrainInfo.ExecInstructionInfos.get_Item(num));
				foreach (FengShenTrainingPropertyInfo propertyValue in ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(m_scheduleTrainInfo.ExecInstructionInfos.get_Item(num).Id).PropertyValueList)
				{
					int num2 = ((fengShenTrainingEffectMultipleResultInfo != null && fengShenTrainingEffectMultipleResultInfo.FixedPropertyValue.ContainsKey(propertyValue.Key)) ? fengShenTrainingEffectMultipleResultInfo.FixedPropertyValue.get_Item(propertyValue.Key) : 0);
					m_scheduleEfficientList.get_Item(num) += propertyValue.Value - m_scheduleTrainInfo.Properties.get_Item(propertyValue.Key) + m_changedProperties.get_Item(propertyValue.Key) - num2;
				}
				foreach (KeyValuePair<FengShenTrainingPropertyType, int> property4 in m_scheduleTrainInfo.Properties)
				{
					m_changedProperties.set_Item(property4.Key, property4.Value);
				}
			}
		}
		int num3 = 0;
		using (List<FengShenTrainingInstructionInfo>.Enumerator enumerator = m_scheduleInfoList.GetEnumerator())
		{
			while (enumerator.MoveNext() && enumerator.Current != null)
			{
				num3++;
			}
		}
		if (num3 >= 4)
		{
			return;
		}
		foreach (FengShenTrainingInstructionInfo trainCommandInfo in m_trainCommandInfoList)
		{
			int index = m_trainCommandInfoList.IndexOf(trainCommandInfo);
			foreach (KeyValuePair<FengShenTrainingPropertyType, int> property5 in m_trainInfo.Properties)
			{
				m_scheduleTrainInfo.Properties.set_Item(property5.Key, property5.Value);
			}
			while (m_scheduleTrainInfo.ExecInstructionInfos.Count > num3)
			{
				m_scheduleTrainInfo.ExecInstructionInfos.RemoveAt(m_scheduleTrainInfo.ExecInstructionInfos.Count - 1);
			}
			int count = m_scheduleTrainInfo.ExecInstructionInfos.Count;
			m_scheduleTrainInfo.ExecInstructionInfos.Add(new FengShenTrainingExecInstructionInfo
			{
				Id = trainCommandInfo.Id,
				Index = count
			});
			FengShenTrainingEffectMultipleResultInfo fengShenTrainingEffectMultipleResultInfo2 = null;
			foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in m_scheduleTrainInfo.ExecInstructionInfos)
			{
				fengShenTrainingEffectMultipleResultInfo2 = GameStaticVar.gamePlayer._0024Qwd(m_scheduleTrainInfo, execInstructionInfo);
			}
			foreach (FengShenTrainingPropertyInfo propertyValue2 in ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(trainCommandInfo.Id).PropertyValueList)
			{
				int num4 = ((fengShenTrainingEffectMultipleResultInfo2 != null && fengShenTrainingEffectMultipleResultInfo2.FixedPropertyValue.ContainsKey(propertyValue2.Key)) ? fengShenTrainingEffectMultipleResultInfo2.FixedPropertyValue.get_Item(propertyValue2.Key) : 0);
				m_trainCommandEfficientList.get_Item(index) += m_scheduleTrainInfo.Properties.get_Item(propertyValue2.Key) - m_changedProperties.get_Item(propertyValue2.Key) - propertyValue2.Value - num4;
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.m_titleGroup.SetActiveSafely(_1: true);
			m_assistantListCtrl.ShowOrClosePanel(false, true);
			m_mainCtrl.InitPanel(m_roundInfo, m_trainInfo, m_targetSkillId, m_trainCommandInfoList, m_rewardCommandInfoList);
			m_mainCtrl.SetCommandListState(_1: true, _1: true, m_rewardCommandInfoList.Count);
		}
		m_mainCtrl.UpdatePanel(m_changedProperties, m_scheduleInfoList);
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.Changeschedule))
		{
			UpdateCommandEfficientInfo();
		}
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag && m_scheduleTrainInfo.UsedTrainingSkillId == 0)
			{
				OnAssistantButtonClick(null);
			}
		});
	}

	private void UpdateCommandEfficientInfo()
	{
		m_mainCtrl.UpdateScheduleEfficient(m_scheduleEfficientList);
		m_mainCtrl.UpdateTrainCommandEfficientInfo(m_trainCommandEfficientList);
	}

	protected virtual void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("FengShenTrainUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_FengShenTrain);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("FengShenTrainUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
			ReturnPrevUITask();
		});
	}

	private void OnLearningSkillIconClick(UIControllerBase _1)
	{
		Debug.Log("FengShenTrainUITask.OnLearningSkillIconClick");
		if (FengShenGameUtil.CanOpen())
		{
			if (m_targetSkillId != 0)
			{
				FengShenPracticeNodeTipUITask.StartUITask(m_targetSkillId, m_mainCtrl.m_targetSkillButton.gameObject);
				return;
			}
			FengShenLearnSkillUITask.StartUITask(m_currIntent);
			Pause();
		}
	}

	private void OnAssistantButtonClick(UIControllerBase _1)
	{
		Debug.Log("FengShenTrainUITask.OnAssistantButtonClick");
		if (!FengShenGameUtil.CanOpen())
		{
			return;
		}
		if (FengShenEventUtil.IsTrainAssistLock())
		{
			if (_1 != null)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_FengShenTrainAssistLockTip);
			}
		}
		else
		{
			m_assistantListCtrl.UpdatePanel(m_roundInfo, m_trainInfo);
			m_assistantListCtrl.ShowOrClosePanel(true, false);
		}
	}

	private void OnTrainCommandItemClick(int _1)
	{
		Debug.Log("FengShenTrainUITask.OnTrainCommandItemClick");
		if (!FengShenGameUtil.CanOpen() || m_trainCommandInfoList.Count <= _1)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < m_scheduleInfoList.Count; i++)
		{
			if (m_scheduleInfoList.get_Item(i) == null)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			m_scheduleInfoList.set_Item(num, m_trainCommandInfoList.get_Item(_1));
			EnablePipelineStateMask(PipeLineStateMaskType.Changeschedule);
			StartUpdatePipeLine();
		}
		else
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FengShenTrainScheduleFillTip));
		}
	}

	private void OnRewardCommandItemClick(int _1)
	{
		Debug.Log("FengShenTrainUITask.OnRewardCommandItemClick");
		if (!FengShenGameUtil.CanOpen() || m_rewardCommandInfoList.Count <= _1)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < m_scheduleInfoList.Count; i++)
		{
			if (m_scheduleInfoList.get_Item(i) == null)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			m_scheduleInfoList.set_Item(num, m_rewardCommandInfoList.get_Item(_1));
			EnablePipelineStateMask(PipeLineStateMaskType.Changeschedule);
			StartUpdatePipeLine();
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_FengShenTrainCommandFullTip);
		}
	}

	private void OnTrainCommandToggleClick(UIControllerBase _1)
	{
		Debug.Log("FengShenTrainUITask.OnTrainCommandItemClick");
		if (FengShenGameUtil.CanOpen() && !m_mainCtrl.IsTrainCommandState())
		{
			m_mainCtrl.SetCommandListState(_1: true, _1: false, m_rewardCommandInfoList.Count);
			StartUpdateView();
		}
	}

	private void OnRewardCommandToggleClick(UIControllerBase _1)
	{
		Debug.Log("FengShenTrainUITask.OnTrainCommandItemClick");
		if (FengShenGameUtil.CanOpen() && m_mainCtrl.IsTrainCommandState())
		{
			m_mainCtrl.SetCommandListState(_1: false, _1: false, m_rewardCommandInfoList.Count);
			StartUpdateView();
		}
	}

	private void OnScheduleItemClick(int _1)
	{
		Debug.Log("FengShenTrainUITask.OnScheduleItemClick");
		if (FengShenGameUtil.CanOpen() && _1 < m_scheduleInfoList.Count)
		{
			m_scheduleInfoList.RemoveAt(_1);
			m_scheduleInfoList.Add(null);
			EnablePipelineStateMask(PipeLineStateMaskType.Changeschedule);
			StartUpdatePipeLine();
		}
	}

	private void OnTrainButtonClick(UIControllerBase _1)
	{
		Debug.Log("FengShenTrainUITask.OnTrainButtonClick");
		if (!FengShenGameUtil.CanOpen())
		{
			return;
		}
		int num = 0;
		foreach (FengShenTrainingInstructionInfo scheduleInfo in m_scheduleInfoList)
		{
			if (scheduleInfo != null)
			{
				num++;
			}
		}
		if (num != 4)
		{
			return;
		}
		bool flag = m_trainInfo.UsedTrainingSkillId == 0 && !FengShenEventUtil.IsTrainAssistLock();
		List<int> commandList = new List<int>();
		foreach (FengShenTrainingInstructionInfo scheduleInfo2 in m_scheduleInfoList)
		{
			ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(scheduleInfo2.Id);
			commandList.Add(scheduleInfo2.Id);
		}
		Action action = () =>
		{
			new FengShenTrainNetTask(commandList, m_trainInfo.UsedTrainingSkillId).Send((FengShenTrainNetTask fengShenTrainNetTask) =>
			{
				if (fengShenTrainNetTask.Result == 0)
				{
					m_mainCtrl.m_titleGroup.SetActiveSafely(_1: false);
					FengShenTrainRecordUITask.StartUITask(((UIIntentReturnable)m_currIntent).PrevTaskIntent, _1: false, null);
					OnBackButtonClick(null);
				}
			});
		};
		if (flag)
		{
			MessageBox.Show(StringTableId.StringTableId_FengShenTrainLackTrainCommandConfirmTip, action, () =>
			{
			});
		}
		else
		{
			action();
		}
	}

	private void OnTargetSkillRemoveClick(UIControllerBase _1)
	{
		if (FengShenGameUtil.CanOpen())
		{
			Debug.Log("FengShenTrainUITask.OnTargetSkillRemoveClick");
			FengShenGameUtil.UpdateLocalTargetPracticeNodeId(0);
			m_targetSkillId = 0;
			m_mainCtrl.InitTargetSkill(m_targetSkillId);
			StartUpdatePipeLine();
		}
	}

	private void OnAssistantSelectButtonClick(int _1)
	{
		if (FengShenGameUtil.CanOpen())
		{
			Debug.Log("FengShenTrainUITask.OnAssistantSelectButtonClick");
			m_trainInfo.UsedTrainingSkillId = _1;
			m_scheduleTrainInfo.UsedTrainingSkillId = _1;
			m_assistantListCtrl.ShowOrClosePanel(false, false);
			EnablePipelineStateMask(PipeLineStateMaskType.Changeschedule);
			StartUpdatePipeLine();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}
}
