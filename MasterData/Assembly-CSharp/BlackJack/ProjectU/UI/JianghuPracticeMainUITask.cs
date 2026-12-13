using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeMainUITask(string _1) : UITask(_1)
{
	private float m_tickCounter;

	private JianghuPracticeMainUIController m_mainCtrl;

	private int m_selectedStoryId;

	private List<int> m_storyList = new List<int>();

	private List<int> m_attachFaBaoEnergyUIIndexList = new List<int>();

	private List<int> m_attachSMatchUIIndexList = new List<int>();

	private List<int> m_attachSMatchChallengeUIIndexList = new List<int>();

	private int m_faBaoEnergyActivityId;

	private int m_sMatchActivityId;

	private int m_sMatchChallengeActivityId;

	public const int m_sweepType = 1;

	public const int m_collectType = 2;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JianghuPracticeMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiangHu_ABS/JianghuBGPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JianghuPracticeMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JianghuPracticeMainUIController"),
			m_ctrlName = "JianghuPracticeMainUIController"
		}
	};

	public static string TaskName = "JianghuPracticeMainUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnConfirmButtonClick;

	public static UITaskBase StartUITask(UIIntent _1, Action _1 = null)
	{
		if (!JianghuPracticeUtil.IsFuncOpen(_1: true))
		{
			return null;
		}
		if (JianghuPracticeUtil.IsNewJianghu())
		{
			JianghuPracticeUtil.PlayFirstEnterPv(() =>
			{
				StartUITaskInternal(_1, _1);
			});
			return null;
		}
		return StartUITaskInternal(_1, _1);
	}

	private static UITaskBase StartUITaskInternal(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is JianghuPracticeMainUITask result))
		{
			Debug.LogError("start JianghuPracticeMainUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_playerContext.EventOnSweepCliqueChallengeLevelAck += OnSweepAck;
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		m_playerContext.EventOnSweepCliqueChallengeLevelAck -= OnSweepAck;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_quickButton", null);
			m_mainCtrl.SetButtonClickListener("m_addSweepTimeButton", null);
			m_mainCtrl.SetButtonClickListener("m_addCollectTimeButton", null);
			m_mainCtrl.SetButtonClickListener("m_addCollect2TimeButton", null);
			m_mainCtrl.SetButtonClickListener("m_menpai", null);
			m_mainCtrl.SetButtonClickListener("m_sMatchActivityButton", null);
			m_mainCtrl.EventOnStoryItemClick -= OnStoryItemClick;
			m_mainCtrl.EventOnSweepButtonClick -= OnSweepButtonClick;
			m_mainCtrl.EventOnFaBaoEnergyDetailButtonClick -= OnFaBaoEnergyDetailButtonClick;
		}
		EventOnConfirmButtonClick = null;
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as JianghuPracticeMainUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_quickButton", OnQuickButtonClick);
			m_mainCtrl.SetButtonClickListener("m_doorWithTearItemBtn", OnTearWithDoor);
			m_mainCtrl.SetButtonClickListener("m_addSweepTimeButton", OnAddSweepTimeButtonClick);
			m_mainCtrl.SetButtonClickListener("m_addCollectTimeButton", OnAddCollectTimeButtonClick);
			m_mainCtrl.SetButtonClickListener("m_addCollect2TimeButton", OnAddCollectTimeButtonClick);
			m_mainCtrl.SetButtonClickListener("m_fabao", OnFabaoClick);
			m_mainCtrl.SetButtonClickListener("m_menpai", OnMenpaiClick);
			m_mainCtrl.SetButtonClickListener("m_sMatchActivityButton", OnSMatchButtonClick);
			m_mainCtrl.EventOnStoryItemClick += OnStoryItemClick;
			m_mainCtrl.EventOnSweepButtonClick += OnSweepButtonClick;
			m_mainCtrl.EventOnFaBaoEnergyDetailButtonClick += OnFaBaoEnergyDetailButtonClick;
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
			m_selectedStoryId = -1;
			m_storyList = JianghuPracticeUtil.GetCurCliqueChallengeIdList();
		}
		m_faBaoEnergyActivityId = JianghuPracticeUtil.GetFaBaoEnergyActivityId();
		m_sMatchActivityId = JianghuPracticeUtil.GetSMatchActivityId();
		m_sMatchChallengeActivityId = JianghuPracticeUtil.GetSMatchChallengeActivityId();
		m_attachFaBaoEnergyUIIndexList.Clear();
		m_attachSMatchUIIndexList.Clear();
		m_attachSMatchChallengeUIIndexList.Clear();
		if (m_faBaoEnergyActivityId != 0)
		{
			foreach (ConfigDataFaBaoAttachEnergyActivityInfo value in ConfigDataLoader.Instance.GetAllConfigDataFaBaoAttachEnergyActivityInfo().Values)
			{
				if (value.ActivityId != m_faBaoEnergyActivityId)
				{
					continue;
				}
				foreach (int item in value.Params)
				{
					ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(item);
					if (!m_attachFaBaoEnergyUIIndexList.Contains(configDataCliqueChallengeCliqueInfo.UIIndex))
					{
						m_attachFaBaoEnergyUIIndexList.Add(configDataCliqueChallengeCliqueInfo.UIIndex);
					}
				}
			}
		}
		if (m_sMatchActivityId != 0)
		{
			foreach (ConfigDataCliqueChallengeSMatchInfo value2 in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeSMatchInfo().Values)
			{
				if (value2.ActivityId == m_sMatchActivityId)
				{
					ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo2 = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo((int)value2.RacingCliqueType);
					if (!m_attachSMatchUIIndexList.Contains(configDataCliqueChallengeCliqueInfo2.UIIndex))
					{
						m_attachSMatchUIIndexList.Add(configDataCliqueChallengeCliqueInfo2.UIIndex);
					}
				}
			}
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(m_sMatchChallengeActivityId);
		if (m_sMatchChallengeActivityId == 0 || iLBOperationalActivityBase == null)
		{
			return;
		}
		foreach (ConfigDataCliqueChallengeSMatchChallengeInfo value3 in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeSMatchChallengeInfo().Values)
		{
			if (value3.ActivityId != m_sMatchChallengeActivityId)
			{
				continue;
			}
			DateTime dateTime = iLBOperationalActivityBase._0024RIe().AddHours(value3.StartHours);
			DateTime dateTime2 = iLBOperationalActivityBase._0024RIe().AddHours(value3.EndHours);
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			if (dateTime <= currServerTime && currServerTime < dateTime2)
			{
				ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo3 = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo((int)value3.ChallengeCliqueType);
				if (!m_attachSMatchChallengeUIIndexList.Contains(configDataCliqueChallengeCliqueInfo3.UIIndex))
				{
					m_attachSMatchChallengeUIIndexList.Add(configDataCliqueChallengeCliqueInfo3.UIIndex);
				}
			}
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_storyList, m_attachFaBaoEnergyUIIndexList, m_attachSMatchUIIndexList, m_attachSMatchChallengeUIIndexList);
		m_mainCtrl.UpdateMenPaiEnter(m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		m_mainCtrl.UpdateSMatchActivity(_1: true);
		m_mainCtrl.UpdateFaBaoEnergyInfo(m_faBaoEnergyActivityId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		JianghuPracticeUtil.UpdateRedMask();
		m_tickCounter = 1f;
	}

	protected override void OnTick()
	{
		base.OnTick();
		m_tickCounter -= Time.unscaledDeltaTime;
		if (m_mainCtrl != null && State == TaskState.Running && !m_currPipeLineCtx.m_isRuning && m_tickCounter <= 0f)
		{
			m_tickCounter = 1f;
			m_mainCtrl.UpdateMenPaiEnter(_1: false);
			m_mainCtrl.UpdateSMatchActivity(_1: false);
			m_mainCtrl.UpdateFaBaoEnergyInfo(m_faBaoEnergyActivityId);
			if (JianghuPracticeUtil.GetFaBaoEnergyActivityId() != m_faBaoEnergyActivityId)
			{
				StartUpdatePipeLine();
			}
			if (JianghuPracticeUtil.GetSMatchActivityId() != m_sMatchActivityId)
			{
				StartUpdatePipeLine();
			}
			if (JianghuPracticeUtil.GetSMatchChallengeActivityId() != m_sMatchChallengeActivityId)
			{
				StartUpdatePipeLine();
			}
		}
	}

	private void OnQuickButtonClick(UIControllerBase _1)
	{
		Debug.Log("JianghuPracticeMainUITask.OnQuickButtonClick");
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnSweepAck(int _1, bool _1, IEnumerable<BagItem> _1)
	{
		m_mainCtrl.UpdateTop();
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("JianghuPracticeMainUITask.OnBackButtonClick");
		ReturnPrevUITask();
		Pause();
	}

	private void OnTearWithDoor(UIControllerBase _1)
	{
		if (FlopGameUtils.CheckFlopOpen(_1: true))
		{
			FlopGameEntryUITask.StartUITask(m_currIntent);
			Pause();
		}
	}

	private void OnStoryItemClick(int _1)
	{
		Debug.Log("JianghuPracticeMainUITask.OnStoryItemClick");
		if (!JianghuPracticeUtil.IsUIIndexUnlock(_1, _1: true))
		{
			return;
		}
		List<int> cliqueChallengeIdsByUIIndex = JianghuPracticeUtil.GetCliqueChallengeIdsByUIIndex(_1);
		if (cliqueChallengeIdsByUIIndex != null && cliqueChallengeIdsByUIIndex.Count != 0)
		{
			PlayUIProcess(m_mainCtrl.GetEnterUIProcess(_1), _1: true, delegate
			{
				JianghuPracticeUtil.EnterStoryTask(_1, m_currIntent, Pause);
			});
		}
	}

	private void OnSweepButtonClick(int _1)
	{
		Debug.Log("JianghuPracticeMainUITask.OnSweepButtonClick");
		m_mainCtrl.HideSweepButton();
		List<int> list = new List<int>();
		foreach (int story in m_storyList)
		{
			if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(story).SweepType == _1)
			{
				list.Add(story);
			}
		}
		switch (_1)
		{
		case 1:
			JianghuPracticeSweepUITask.StartUITask(m_currIntent, list);
			break;
		case 2:
			JianghuPracticeCollectUITask.StartUITask(m_currIntent, list);
			break;
		case 3:
			JianghuPracticeCollectUITask.StartUITask(m_currIntent, list);
			break;
		}
	}

	private void OnAddSweepTimeButtonClick(UIControllerBase _1)
	{
		Debug.Log("JianghuPracticeMainUITask.OnAddSweepTimeButtonClick");
		JianghuAddSweepTimeUITask.StartUITask(m_currIntent, ItemFunType.ItemFunType_AddCliqueChallengeSweep, () =>
		{
			StartUpdatePipeLine();
		});
	}

	private void OnAddCollectTimeButtonClick(UIControllerBase _1)
	{
		Debug.Log("JianghuPracticeMainUITask.OnAddCollectTimeButtonClick");
		JianghuAddSweepTimeUITask.StartUITask(m_currIntent, ItemFunType.ItemFunType_AddCliqueChallengeCollectTimes, () =>
		{
			StartUpdatePipeLine();
		});
	}

	private void OnFabaoClick(UIControllerBase _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FaBao))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			FaBaoMainUITask.StartUITask(m_currIntent, () =>
			{
				Pause();
				UIUtility.UITaskLoadAllResCompleted(typeof(FaBaoMainUITask));
			});
		});
	}

	private void OnMenpaiClick(UIControllerBase _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SelfBuildSect) || SBSectHomeUIUtil.GetCurSeasonID() <= 0)
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			SBSectHomeUITask.StartUITask(m_currIntent, (bool flag) =>
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				if (flag)
				{
					Pause();
				}
			});
		});
	}

	private void OnSMatchButtonClick(UIControllerBase _1)
	{
		Debug.Log("JianghuPracticeMainUITask.OnSMatchButtonClick");
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_CliqueChallengeSMatchOPATShow);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			OperateActivityUITask.StartTask(m_currIntent, iLBOperationalActivityBase);
			Pause();
		}
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("JianghuPracticeMainUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_CliqueChallenge);
	}

	private void OnFaBaoEnergyDetailButtonClick(int _1, GameObject _1)
	{
		Debug.Log("JianghuPracticeMainUITask.OnFaBaoEnergyDetailButtonClick");
		int num = 0;
		foreach (ConfigDataFaBaoAttachEnergyActivityInfo value in ConfigDataLoader.Instance.GetAllConfigDataFaBaoAttachEnergyActivityInfo().Values)
		{
			if (value.ActivityId != m_faBaoEnergyActivityId)
			{
				continue;
			}
			foreach (int item in value.Params)
			{
				ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(item);
				if (_1 == configDataCliqueChallengeCliqueInfo.UIIndex)
				{
					num = value.AttachEnergyId;
					break;
				}
			}
		}
		JianghuFaBaoEnergyTipUITask.StartUITask(num, _1);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_BenXing");
		AudioPlayUtility.PlaySoundIndependently("BGM_ResetBGM");
	}
}
