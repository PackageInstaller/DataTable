using System;
using System.Diagnostics;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class ActivityCampUITask(string p1) : UITask(p1)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ActivityCampUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/PreHeatPrefab_ABS/QiannvyouhunMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ActivityCampUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ActivityCampUICtrl"),
			m_ctrlName = "ActivityCampUICtrl"
		}
	};

	public ActivityCampUICtrl m_ctrl;

	public ActivityCampMapTask MapTask;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ActivityCampUITask StartTask(UIIntent p1)
	{
		Debug.Log($"ActivityCampUITask StartTask\r\n{new StackTrace()}");
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(ActivityCampUITask).Name);
		return UIManager.Instance.StartUITask(p2, p2: true) as ActivityCampUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
		MapTask.Stop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = m_uiCtrlArray[0] as ActivityCampUICtrl;
		if (!(m_ctrl != null))
		{
			return;
		}
		Singleton<FunctionOpenManager>.Instance.AddTaskToOpenManager(m_ctrl.gameObject);
		m_ctrl.SetBelongUITask(this);
		m_ctrl.SetButtonClickListener("m_btnBack", OnClose);
		m_ctrl.SetButtonClickListener("m_btnGoWld", OnGotoWorld);
		m_ctrl.SetButtonClickListener("m_btnChallenge", OnChallenge);
		m_ctrl.SetButtonClickListener("m_btnSelectCard", OnSelectCard);
		m_ctrl.SetButtonClickListener("m_diaryButton", OnDiaryCb);
		m_ctrl.SetButtonClickListener("m_btnStory", OnGoStoryCb);
		for (int i = 0; i < MapTask.mSlotSettings.Length; i++)
		{
			if (MapTask.mSlotSettings[i].Character is ActivityCampCharacterChest)
			{
				ActivityCampCharacterChest activityCampCharacterChest = MapTask.mSlotSettings[i].Character as ActivityCampCharacterChest;
				activityCampCharacterChest.SetHud(m_ctrl.m_goNewNotic.gameObject);
				m_ctrl.m_goNewNotic.OnClick.AddListener(activityCampCharacterChest.OnInteraction);
				break;
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_ctrl != null)
		{
			Singleton<FunctionOpenManager>.Instance.DelTaskFromOpenManager(m_ctrl.gameObject);
		}
	}

	protected override void OnLoadAllResCompleted()
	{
		base.OnLoadAllResCompleted();
	}

	protected override void UpdateView()
	{
		m_ctrl.Show();
		Singleton<FunctionOpenManager>.Instance.RefreshUI(m_ctrl.gameObject.name);
	}

	public new void ShowOrHideLayer(bool p1, SceneLayerBase p2 = null)
	{
		if (p2 == null)
		{
			p2 = MainLayer;
		}
		if (p2 == null)
		{
			return;
		}
		if (p1)
		{
			if (p2.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(p2);
			}
		}
		else if (p2.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(p2);
		}
	}

	public void ShowUIState(Action<UIProcess, bool> p1 = null)
	{
		if (MainLayer.State != SceneLayerBase.LayerState.InStack || State != TaskState.Running)
		{
			return;
		}
		PlayUIProcessSafe(m_ctrl.CreateShowUIProcess(), (UIProcess uIProcess, bool flag) =>
		{
			if (p1 != null)
			{
				p1(null, arg2: true);
			}
		});
	}

	private void PlayUIProcessSafe(UIProcess p1, Action<UIProcess, bool> p2 = null)
	{
		if (p1 != null)
		{
			PlayUIProcess(p1, p2: true, p2);
		}
	}

	private void OnClose(UIControllerBase p1)
	{
		if (WorldMapUtil.GetCurMapInfo().Type == WorldMapType.WorldMapType_XianJian)
		{
			int p2 = 16;
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p2);
			Singleton<HappeningManager>.Instance.ChangeWorldMap(configDataWorldMapInfo.ReturnWorldMapId, WorldMapPipeType.MapChange, (WorldMapPipeType worldMapPipeType) =>
			{
				MapTask.Close();
			});
			return;
		}
		MapTask.Close(() =>
		{
			UITaskBase uITaskBase = ReturnPrevUITask();
			if (uITaskBase != null && uITaskBase.Name != "WorldMapUITask" && WorldMapUITask.Instance != null && WorldMapUITask.Instance.State == TaskState.Running)
			{
				WorldMapUITask.Instance.Pause();
			}
			return true;
		});
	}

	public void OnGotoWorld(UIControllerBase p1)
	{
		if (MapTask.CheckCanLeaveCamp() && WorldMapUtil.CheckQianNvOpen())
		{
			OpenUnRealSea(0);
		}
	}

	public void OpenUnRealSea(int p1)
	{
		if (MapTask.CheckCanLeaveCamp() && WorldMapUtil.CheckQianNvOpen())
		{
			UnRealSeaManualUITask_V3.StartUITask(ActivityCampMapTask.CurrentActivityID(), p1, CurrentIntent);
		}
	}

	public void OnChallenge(UIControllerBase p1)
	{
		if (!XianJianChallengeUtils.CheckXianJianChallenge(p1: true))
		{
			AudioPlayUtility.PlayUISound("UI_General_ButtonClick_6");
			return;
		}
		Pause();
		AudioPlayUtility.PlayUISound("UI_XianJianQiXiaZhuan_ShouLingTiaoZhan", m_ctrl.m_btnChallenge.gameObject);
		XianJianChallengeUITask.StartUITask(m_currIntent);
	}

	public void OnSelectCard(UIControllerBase p1)
	{
		m_ctrl.ResetSelectCardRedPoint();
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_QianNv);
		if (activityInfo == null || activityInfo._0024Fke() == null || activityInfo._0024Fke().OperationalActivityParms.Count == 0)
		{
			Debug.LogError("activitycamp == null || activitycamp.GetConfig() == null || activitycamp.GetConfig().OperationalActivityParms.Count == 0");
			return;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = activityInfo._0024Fke();
		int selectCardPoolId = ((OperateActivityUIUtil.IsActivityOpen(activityInfo) && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0) ? configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2 : 0);
		if (selectCardPoolId > 0 && activityInfo._0024Fke().ActivityType == OperationalActivityType.OperationalActivityType_QianNv && GameStaticVar.gamePlayer._0024fyD(selectCardPoolId, out var _))
		{
			MessageBox.Show(StringTableId.StringTableId_ManualUnlockCardPoolTip, () =>
			{
				ActivityCampNetTask activityCampNetTask = new ActivityCampNetTask(selectCardPoolId);
				activityCampNetTask.EventOnStop += (Task task) =>
				{
					if (!(task is ActivityCampNetTask activityCampNetTask2))
					{
						TipWindowUITask.ShowTipWindow(-99, TipWindowUITask.TipType.Normal);
					}
					else if (activityCampNetTask2.Result != 0)
					{
						TipWindowUITask.ShowTipWindow(activityCampNetTask2.Result, TipWindowUITask.TipType.Normal);
					}
					else
					{
						if (GameStaticVar.gamePlayer._0024byD(selectCardPoolId) <= GameStaticVar.playerContext.GetCurrServerTime())
						{
							selectCardPoolId = 0;
						}
						JumpToSelectCardUI(selectCardPoolId);
					}
				};
				activityCampNetTask.Start();
			}, null);
		}
		else
		{
			JumpToSelectCardUI(selectCardPoolId);
		}
	}

	private void JumpToSelectCardUI(int p1)
	{
		Pause();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			SelectCardUITask.StartTask(CurrentIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(SelectCardUITask));
			}, p1);
		});
	}

	public void OnDiaryCb(UIControllerBase p1)
	{
		if (WorldMapUtil.CheckXianJianOpen())
		{
			XianJianReviewUITask.StartUITask();
		}
	}

	public void OnGoStoryCb(UIControllerBase p1)
	{
		ActivityCampMemoryUITask.StartUITask(CurrentIntent);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
		if (ActivityCampMapTask.IsActive)
		{
			ActivityCampMapTask.Instance.PlayCampMusic();
		}
	}
}
