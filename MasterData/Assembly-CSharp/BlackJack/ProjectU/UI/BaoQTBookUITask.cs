using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class BaoQTBookUITask(string _1) : UITask(_1)
{
	protected enum PipeLineStateMaskType
	{
		PlayPv,
		PlayBookDialogue
	}

	private int m_curBookDialogueId;

	private BaoQTBookUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "BaoQTBookUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/BaoQingTian_ABS/StudyRoomUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BaoQTBookUI",
			m_attachPath = "/",
			m_ctrlName = "BaoQTBookUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BaoQTBookUIController")
		}
	};

	public static string TaskName = "BaoQTBookUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BaoQTBookUITask StartUITask(UIIntent _1 = null)
	{
		BaoQTUtilty.IsNewActivity();
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is BaoQTBookUITask result))
		{
			Debug.LogError("start BaoQTBookUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateCaseOpenDialogueDataCache();
	}

	private void UpdateCaseOpenDialogueDataCache()
	{
		m_curBookDialogueId = 0;
		int num = m_playerContext.GamePlayer._0024OdD();
		if (!(m_playerContext.GamePlayer is GamePlayerBase gamePlayerBase))
		{
			return;
		}
		List<int> list = gamePlayerBase._0024vLd()._0024sne();
		foreach (ConfigDataBaoQingTianBookDialogueInfo value in ConfigDataLoader.Instance.GetAllConfigDataBaoQingTianBookDialogueInfo().Values)
		{
			if (value.ActivityId == num && m_playerContext.GamePlayer._0024kkD(value.UnlockCond, out var _) && !list.Contains(value.ID))
			{
				EnablePipelineStateMask(PipeLineStateMaskType.PlayBookDialogue);
				m_curBookDialogueId = value.ID;
				break;
			}
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		return m_assets;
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
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BaoQTBookUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_backButton", MainCtrlOnEventOnClose);
				m_mainCtrl.SetButtonClickListener("m_storeButton", OnShopCb);
				m_mainCtrl.SetButtonClickListener("m_bossBattleButton", OnBossChallengeCb);
				m_mainCtrl.SetButtonClickListener("m_juanzong", OnRecordCb);
				m_mainCtrl.SetButtonClickListener("m_shouJi", OnNoteCb);
				m_mainCtrl.SetButtonClickListener("m_waichu", OnOutSideCb);
				m_mainCtrl.SetButtonClickListener("m_linkSelectCardButton", OnCardCb);
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView();
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(), _1: true, delegate
			{
				PlayCaseOpenDialogue();
			});
		}
		else
		{
			PlayCaseOpenDialogue();
		}
		BaoQTUtilty.AddBaoQTDailyNew();
	}

	private void MainCtrlOnEventOnClose(UIControllerBase _1)
	{
		Debug.Log("BaoQTBookUITask.MainCtrlOnEventOnClose");
		Pause();
		ReturnPrevUITask();
		CommonUtility.FireWorldMapEnterEnd(m_currIntent);
		if (WorldMapUtil.GetCurMapInfo().Type == WorldMapType.WorldMapType_BaoQingTian)
		{
			int num = 17;
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num);
			Singleton<HappeningManager>.Instance.ChangeWorldMap(configDataWorldMapInfo.ReturnWorldMapId);
		}
	}

	private void OnShopCb(UIControllerBase _1)
	{
		Debug.Log("BaoQTBookUITask.OnShopCb");
		List<ILBOperationalActivityBase> list = m_playerContext.GamePlayer._0024cTD(OperationalActivityType.OperationalActivityType_BaoQingTian).ToList();
		if (list.Count == 0)
		{
			Debug.LogError("in OnShopCb,, OperationalActivityType_BaoQingTian isnull ");
			return;
		}
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(list.get_Item(0)._0024dCe());
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogError("ActivityStoreExchangeUITask storeId is null !");
			return;
		}
		Pause();
		ActivityStoreExchangeUITask.StartTask(recycleStoreInstanceId.Value, m_currIntent);
	}

	private void OnBossChallengeCb(UIControllerBase _1)
	{
		Debug.Log("BaoQTBookUITask.OnBossChallengeCb");
		if (!XianJianChallengeUtils.CheckXianJianChallenge(_1: true))
		{
			AudioPlayUtility.PlayUISound("UI_General_ButtonClick_6");
			return;
		}
		Pause();
		XianJianChallengeUITask.StartUITask(m_currIntent);
	}

	private void OnOutSideCb(UIControllerBase _1)
	{
		CommonUITask.Instance.EnterBaoQTMap();
		Stop();
	}

	private void OnCardCb(UIControllerBase _1)
	{
		OperateActivityUIUtil.JumpToSelectCard(OperationalActivityType.OperationalActivityType_BaoQingTian, m_currIntent, Pause);
	}

	private void OnNoteCb(UIControllerBase _1)
	{
		Debug.Log("BaoQTBookUITask.OnNoteCb");
		BaoQingTianClueNoteUITask.StartUITask(m_currIntent);
	}

	private void OnRecordCb(UIControllerBase _1)
	{
		Debug.Log("BaoQTBookUITask.OnRecordCb");
		BaoQingTianNoteUITask.StartUITask(m_currIntent);
	}

	private void PlayCaseOpenDialogue()
	{
		Debug.Log("BaoQTBookUITask.PlayBookDialogue");
		if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.PlayBookDialogue))
		{
			return;
		}
		ConfigDataBaoQingTianBookDialogueInfo bookDialogueInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianBookDialogueInfo(m_curBookDialogueId);
		if (m_curBookDialogueId == 0 || bookDialogueInfo == null)
		{
			return;
		}
		Action action = () =>
		{
			BaoQTBookDialogueCompNetTask baoQTBookDialogueCompNetTask = new BaoQTBookDialogueCompNetTask(m_curBookDialogueId);
			baoQTBookDialogueCompNetTask.EventOnStop += (Task task) =>
			{
				if (task is BaoQTBookDialogueCompNetTask baoQTBookDialogueCompNetTask2)
				{
					if (baoQTBookDialogueCompNetTask2.IsNetworkError)
					{
						Debug.LogError("BaoQTBookDialogueCompNetTask.IsNetworkError");
					}
					else if (baoQTBookDialogueCompNetTask2.Result == 0)
					{
						StartUpdatePipeLine();
					}
				}
			};
			baoQTBookDialogueCompNetTask.Start();
		};
		if (bookDialogueInfo.DialogueId == 0 && bookDialogueInfo.CutInVideoID == 0)
		{
			Debug.LogWarningFormat("BaoQTBookUITask.PlayBookDialogue BaoQingTianBookDialogueInfo DialogueId == 0 and CutInVideoId == 0 ID:{0}", bookDialogueInfo.ID);
			action();
		}
		else if (bookDialogueInfo.CutInVideoID != 0)
		{
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(bookDialogueInfo.CutInVideoID);
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				if (bookDialogueInfo.DialogueId != 0)
				{
					DialogUITask.StartDialogUITask(bookDialogueInfo.DialogueId, DialogCallType.Normal, delegate
					{
						action();
					});
				}
				else
				{
					action();
				}
			});
		}
		else if (bookDialogueInfo.DialogueId != 0)
		{
			DialogUITask.StartDialogUITask(bookDialogueInfo.DialogueId, DialogCallType.Normal, delegate
			{
				action();
			});
		}
	}

	private void InitIntent(UIIntentCustom _1)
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

	private void HandleUIAudio()
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
	}
}
