using System;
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

public class ActivityCampUITask_XianJian(string p1) : UITask(p1)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ActivityCampUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XianJianQiXia_ABS/AdventurePrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ActivityCampUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ActivityCampUICtrl_XianJian"),
			m_ctrlName = "ActivityCampUICtrl_XianJian"
		}
	};

	public ActivityCampUICtrl_XianJian m_ctrl;

	public ActivityCampMapTask MapTask;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ActivityCampUITask_XianJian StartTask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(ActivityCampUITask_XianJian).Name);
		return UIManager.Instance.StartUITask(p2, p2: true) as ActivityCampUITask_XianJian;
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
		m_ctrl = m_uiCtrlArray[0] as ActivityCampUICtrl_XianJian;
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
		}
		else
		{
			MapTask.Close();
		}
	}

	public void OnGotoWorld(UIControllerBase p1)
	{
		if (MapTask.CheckCanLeaveCamp())
		{
			CommonUITask.Instance.EnterXianJianMap();
		}
	}

	public void OpenUnRealSea(int p1)
	{
		if (MapTask.CheckCanLeaveCamp())
		{
			CommonUITask.Instance.EnterXianJianMap();
		}
	}

	public void OnChallenge(UIControllerBase p1)
	{
		bool p2 = false;
		DateTime p3 = DateTime.MaxValue;
		XianJianChallengeUtils.GetBossChallegneOpen(ref p2, ref p3);
		if (!p2)
		{
			string p4 = ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityNotOpen);
			if (p3 != DateTime.MinValue)
			{
				p4 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_BOSSChallengeUnlock), p3.Month, p3.Day);
			}
			TipWindowUITask.ShowTipWindow(p4);
			AudioPlayUtility.PlayUISound("UI_General_ButtonClick_6", m_ctrl.m_btnChallenge.gameObject);
		}
		else if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BossChallengeBattle) || UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_BossChallenge))
		{
			AudioPlayUtility.PlayUISound("UI_General_ButtonClick_6", m_ctrl.m_btnChallenge.gameObject);
		}
		else
		{
			Pause();
			AudioPlayUtility.PlayUISound("UI_XianJianQiXiaZhuan_ShouLingTiaoZhan", m_ctrl.m_btnChallenge.gameObject);
			XianJianChallengeUITask.StartUITask(m_currIntent);
		}
	}

	public void OnSelectCard(UIControllerBase p1)
	{
		m_ctrl.ResetSelectCardRedPoint();
		Pause();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_XianJian);
			if (activityInfo != null && OperateActivityUIUtil.IsActivityOpen(activityInfo) && activityInfo._0024Fke().OperationalActivityParms.Count > 0)
			{
				SelectCardUITask.StartTask(CurrentIntent, null, activityInfo._0024Fke().OperationalActivityParms.get_Item(0).P2);
			}
			else
			{
				SelectCardUITask.StartTask(CurrentIntent, null);
			}
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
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
