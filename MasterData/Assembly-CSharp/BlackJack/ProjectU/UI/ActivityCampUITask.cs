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

public class ActivityCampUITask(string _1) : UITask(_1)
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

	public static ActivityCampUITask StartTask(UIIntent _1)
	{
		Debug.Log($"ActivityCampUITask StartTask\r\n{new StackTrace()}");
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ActivityCampUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as ActivityCampUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnResume(_1, _1);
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

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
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

	public new void ShowOrHideLayer(bool _1, SceneLayerBase _1 = null)
	{
		if (_1 == null)
		{
			_1 = MainLayer;
		}
		if (_1 == null)
		{
			return;
		}
		if (_1)
		{
			if (_1.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(_1);
			}
		}
		else if (_1.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(_1);
		}
	}

	public void ShowUIState(Action<UIProcess, bool> _1 = null)
	{
		if (MainLayer.State != SceneLayerBase.LayerState.InStack || State != TaskState.Running)
		{
			return;
		}
		PlayUIProcessSafe(m_ctrl.CreateShowUIProcess(), delegate
		{
			if (_1 != null)
			{
				_1(null, arg2: true);
			}
		});
	}

	private void PlayUIProcessSafe(UIProcess _1, Action<UIProcess, bool> _1 = null)
	{
		if (_1 != null)
		{
			PlayUIProcess(_1, _1: true, _1);
		}
	}

	private void OnClose(UIControllerBase _1)
	{
		if (WorldMapUtil.GetCurMapInfo().Type == WorldMapType.WorldMapType_XianJian)
		{
			int num = 16;
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num);
			Singleton<HappeningManager>.Instance.ChangeWorldMap(configDataWorldMapInfo.ReturnWorldMapId, WorldMapPipeType.MapChange, delegate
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

	public void OnGotoWorld(UIControllerBase _1)
	{
		if (MapTask.CheckCanLeaveCamp() && WorldMapUtil.CheckQianNvOpen())
		{
			OpenUnRealSea(0);
		}
	}

	public void OpenUnRealSea(int _1)
	{
		if (MapTask.CheckCanLeaveCamp() && WorldMapUtil.CheckQianNvOpen())
		{
			UnRealSeaManualUITask_V3.StartUITask(ActivityCampMapTask.CurrentActivityID(), _1, CurrentIntent);
		}
	}

	public void OnChallenge(UIControllerBase _1)
	{
		if (!XianJianChallengeUtils.CheckXianJianChallenge(_1: true))
		{
			AudioPlayUtility.PlayUISound("UI_General_ButtonClick_6");
			return;
		}
		Pause();
		AudioPlayUtility.PlayUISound("UI_XianJianQiXiaZhuan_ShouLingTiaoZhan", m_ctrl.m_btnChallenge.gameObject);
		XianJianChallengeUITask.StartUITask(m_currIntent);
	}

	public void OnSelectCard(UIControllerBase _1)
	{
		m_ctrl.ResetSelectCardRedPoint();
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_QianNv);
		if (activityInfo == null || activityInfo._0024ECe() == null || activityInfo._0024ECe().OperationalActivityParms.Count == 0)
		{
			Debug.LogError("activitycamp == null || activitycamp.GetConfig() == null || activitycamp.GetConfig().OperationalActivityParms.Count == 0");
			return;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = activityInfo._0024ECe();
		int selectCardPoolId = ((OperateActivityUIUtil.IsActivityOpen(activityInfo) && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0) ? configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2 : 0);
		if (selectCardPoolId > 0 && activityInfo._0024ECe().ActivityType == OperationalActivityType.OperationalActivityType_QianNv && GameStaticVar.gamePlayer._0024LRD(selectCardPoolId, out var _))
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
						if (GameStaticVar.gamePlayer._0024HRD(selectCardPoolId) <= GameStaticVar.playerContext.GetCurrServerTime())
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

	private void JumpToSelectCardUI(int _1)
	{
		Pause();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			SelectCardUITask.StartTask(CurrentIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(SelectCardUITask));
			}, _1);
		});
	}

	public void OnDiaryCb(UIControllerBase _1)
	{
		if (WorldMapUtil.CheckXianJianOpen())
		{
			XianJianReviewUITask.StartUITask();
		}
	}

	public void OnGoStoryCb(UIControllerBase _1)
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
