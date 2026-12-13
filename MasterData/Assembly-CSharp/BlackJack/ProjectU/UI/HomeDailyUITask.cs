using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class HomeDailyUITask(string _1) : UITask(typeof(HomeDailyUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		AddGift
	}

	private HomeDailyUIController m_mainCtrl;

	private int m_charId;

	private List<IStaticActor> m_actors = new List<IStaticActor>();

	private int m_charIndex;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "HomeDairyUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeDairyUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HomeDairyUI",
			m_attachPath = "/",
			m_ctrlName = "HomeDailyUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HomeDailyUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HomeDailyUITask StartTask(UIIntent _1, int _1, List<IStaticActor> _1, Action _1 = null)
	{
		string name = typeof(HomeDailyUITask).Name;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, name);
		uIIntentReturnable.SetParam("CharId", _1);
		uIIntentReturnable.SetParam("StaticActors", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is HomeDailyUITask result))
		{
			Debug.LogError($"start HomeDailyUITask error!");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		m_mainCtrl.CleanCache();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void OnReconnectInitEnd()
	{
		base.OnReconnectInitEnd();
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as HomeDailyUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBack);
			m_mainCtrl.SetButtonClickListener("m_imageRight", OnRightCb);
			m_mainCtrl.SetButtonClickListener("m_imageLeft", OnLeftCb);
			m_mainCtrl.SetButtonClickListener("m_dialog", OnLevelRewardCb);
			m_mainCtrl.SetButtonClickListener("m_imageicon", OnLevelRewardCb);
			m_mainCtrl.m_dailyCtrl.EventOnGo += DailyCtrlOnEventOnGo;
			m_mainCtrl.m_dailyCtrl.EventOnGive += DailyCtrlOnEventOnGive;
			m_mainCtrl.m_dailyCtrl.EventOnFinish += DailyCtrlOnEventOnFinish;
			m_mainCtrl.m_giftCtrl.EventOnAddGift += OnGiftCb;
		}
	}

	private void SaveIntent()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("CharId", m_charId);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.m_dailyCtrl.EventOnGo -= DailyCtrlOnEventOnGo;
			m_mainCtrl.m_dailyCtrl.EventOnGive -= DailyCtrlOnEventOnGive;
			m_mainCtrl.m_dailyCtrl.EventOnFinish -= DailyCtrlOnEventOnFinish;
			m_mainCtrl.m_giftCtrl.EventOnAddGift -= OnGiftCb;
		}
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mainCtrl.m_detail1.SetActiveSafely(_1: true);
			m_mainCtrl.m_detail2.SetActiveSafely(_1: true);
			PlayUIProcess(m_mainCtrl.CreateUIProcess(HomeUtility.HasMission(m_charId)));
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.AddGift))
		{
			m_mainCtrl.UpdateAftExpAdd();
		}
		else
		{
			m_mainCtrl.UpdateView(m_charId, m_mainCtrl.m_uiMode);
		}
		HomeUtility.UpdateReputationRedPoint();
	}

	protected override void PostUpdateView()
	{
	}

	private void StartRecover(int _1)
	{
		RecoverItemNetTask recoverItemNetTask = new RecoverItemNetTask(_1);
		recoverItemNetTask.EventOnStop += (Task task) =>
		{
			RecoverItemNetTask recoverItemNetTask2 = task as RecoverItemNetTask;
			if (recoverItemNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(recoverItemNetTask2.Result);
			}
			else
			{
				StartUpdatePipeLine();
			}
		};
		recoverItemNetTask.Start();
	}

	private void ReceiveHomeDailyMission(int _1)
	{
		ReceiveHomeDailyMissionRewardNetTask receiveHomeDailyMissionRewardNetTask = new ReceiveHomeDailyMissionRewardNetTask(_1);
		receiveHomeDailyMissionRewardNetTask.EventOnStop += (Task task) =>
		{
			ReceiveHomeDailyMissionRewardNetTask receiveHomeDailyMissionRewardNetTask2 = task as ReceiveHomeDailyMissionRewardNetTask;
			if (receiveHomeDailyMissionRewardNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(receiveHomeDailyMissionRewardNetTask2.Result);
			}
			else
			{
				if (receiveHomeDailyMissionRewardNetTask2.m_items != null && receiveHomeDailyMissionRewardNetTask2.m_items.Count != 0)
				{
					ShowRewardUITask.StartUITask(receiveHomeDailyMissionRewardNetTask2.m_items);
				}
				StartUpdatePipeLine();
			}
		};
		receiveHomeDailyMissionRewardNetTask.Start();
	}

	private void StartSendGift(int _1, BagItem _1)
	{
		GiveHomeCharacterGiftTask giveHomeCharacterGiftTask = new GiveHomeCharacterGiftTask(_1, _1);
		giveHomeCharacterGiftTask.SetBlockUI(_1: false);
		giveHomeCharacterGiftTask.SetAutoRetry(_1: false);
		giveHomeCharacterGiftTask.EventOnStop += (Task task) =>
		{
			GiveHomeCharacterGiftTask giveHomeCharacterGiftTask2 = task as GiveHomeCharacterGiftTask;
			if (giveHomeCharacterGiftTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(giveHomeCharacterGiftTask2.Result);
			}
			else
			{
				m_mainCtrl.UpdateAftExpAdd();
				m_mainCtrl.UpdateDialog(_1.m_itemId);
				HomeUtility.UpdateReputationRedPoint();
			}
		};
		giveHomeCharacterGiftTask.Start();
	}

	private void StartLevelReward(int _1)
	{
		ReceiveHomeCharacterLevelRewardTask receiveHomeCharacterLevelRewardTask = new ReceiveHomeCharacterLevelRewardTask(_1);
		receiveHomeCharacterLevelRewardTask.EventOnStop += (Task task) =>
		{
			ReceiveHomeCharacterLevelRewardTask receiveHomeCharacterLevelRewardTask2 = task as ReceiveHomeCharacterLevelRewardTask;
			if (receiveHomeCharacterLevelRewardTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(receiveHomeCharacterLevelRewardTask2.Result);
			}
			else
			{
				if (receiveHomeCharacterLevelRewardTask2.m_items != null && receiveHomeCharacterLevelRewardTask2.m_items.Count > 0)
				{
					ShowRewardUITask.StartUITask(receiveHomeCharacterLevelRewardTask2.m_items);
				}
				StartUpdatePipeLine();
				HomeUtility.UpdateReputationRedPoint();
			}
		};
		receiveHomeCharacterLevelRewardTask.Start();
	}

	private void OnBack(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateCloseProcess(), _1: true, delegate
		{
			Pause();
			ClearSpine();
			ReturnPrevUITask();
		});
	}

	private void OnRightCb(UIControllerBase _1)
	{
		if (m_charIndex < m_actors.Count - 1)
		{
			m_charId = m_actors.get_Item(m_charIndex + 1)._0024QeC();
			m_charIndex++;
		}
		else
		{
			m_charId = m_actors.get_Item(0)._0024QeC();
			m_charIndex = 0;
		}
		ClearSpine();
		StartUpdatePipeLine();
	}

	private void OnLeftCb(UIControllerBase _1)
	{
		if (m_charIndex > 0)
		{
			m_charIndex--;
		}
		else
		{
			m_charIndex = m_actors.Count - 1;
		}
		m_charId = m_actors.get_Item(m_charIndex)._0024QeC();
		ClearSpine();
		StartUpdatePipeLine();
	}

	private void OnLevelRewardCb(UIControllerBase _1)
	{
		StartLevelReward(m_charId);
	}

	private void DailyCtrlOnEventOnFinish(HomeDailyInternalUIController _1)
	{
		ReceiveHomeDailyMission(m_charId);
	}

	private void DailyCtrlOnEventOnGive(HomeDailyInternalUIController _1)
	{
		StartRecover(_1.HomeCharInfo.CharacterId);
	}

	private void DailyCtrlOnEventOnGo(HomeDailyInternalUIController _1)
	{
		UIIntentReturnable prevIntent = m_currIntent as UIIntentReturnable;
		ConfigDataCharacterAchievementInfo confDailyAchievementInfo = _1.ConfDailyAchievementInfo;
		if (confDailyAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_GiveGift)
		{
			HomeGiftType homeGiftType = ((confDailyAchievementInfo.P1 == 0) ? HomeGiftType.HomeGiftType_GiftMackup : ((HomeGiftType)confDailyAchievementInfo.GoToFunctionP1));
			m_mainCtrl.UpdateView(m_charId, HomeDailyUIController.HomeDiaryUIMode.Gift, homeGiftType);
			return;
		}
		WindowJumpIntent windowJumpIntent = new WindowJumpIntent
		{
			m_prevIntent = prevIntent
		};
		windowJumpIntent.PushParam(confDailyAchievementInfo.GoToFunctionP1);
		windowJumpIntent.PushParam(confDailyAchievementInfo.GoToFunctionP2);
		if (WindowJump.JumpTo(confDailyAchievementInfo.GoToFunction, windowJumpIntent, true))
		{
			Pause();
			SaveIntent();
		}
	}

	private void OnGiftCb(BagItem _1)
	{
		if (!(m_mainCtrl.m_giftCtrl.m_curItemCtrl == null))
		{
			StartSendGift(m_charId, _1);
		}
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_charId = _1.GetStructParam<int>("CharId");
			m_actors = _1.GetClassParam<List<IStaticActor>>("StaticActors");
			CalCulateCharIndex();
		}
	}

	private void CalCulateCharIndex()
	{
		m_charIndex = 0;
		for (int i = 0; i < m_actors.Count; i++)
		{
			if (m_actors.get_Item(i)._0024QeC() == m_charId)
			{
				m_charIndex = i;
			}
		}
	}

	private void ClearSpine()
	{
		if (!(m_mainCtrl == null) && !(m_mainCtrl.m_charDummy == null) && m_mainCtrl.m_charDummy.transform.childCount > 8)
		{
			m_mainCtrl.m_charDummy.ClearCachedRes();
			CommonUITask.Instance.StartUnLoadUnUseAsset();
		}
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}
}
