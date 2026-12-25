using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class DunHuangMainUITask(string p1) : UITask(typeof(DunHuangMainUITask).Name)
{
	public DunHuangMainUIController m_mainCtrl;

	public DunHuangMainBGUIController m_mainBguiController;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "DunHuangMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DunHuangPrefab_ABS/DunHuangMainUIPrefab.prefab",
			m_isUILayer = true,
			m_index = 0
		},
		new LayerDesc
		{
			m_layerName = "DunHuangMainBGUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Dunhuang_ABS/Scene_Dunhuang_Graphic_Prefab.prefab",
			m_isUILayer = true,
			m_index = 1
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DunHuangMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DunHuangMainUIController"),
			m_ctrlName = "DunHuangMainUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "DunHuangMainBGUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DunHuangMainBGUIController"),
			m_ctrlName = "DunHuangMainBGUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static DunHuangMainUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(DunHuangMainUITask).Name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is DunHuangMainUITask result))
		{
			Debug.LogError("start DunHuangMainUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JiuSeLu");
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JiuSeLu");
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		if (MainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(MainLayer);
		}
		for (int i = 0; i < m_layerArray.Length; i++)
		{
			UIUtility.SetLayerProperty(m_layerArray[i], 100);
		}
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as DunHuangMainUIController;
			m_mainBguiController = m_uiCtrlArray[1] as DunHuangMainBGUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnReturnBtnClick);
			m_mainCtrl.SetButtonClickListener("m_paintingRepairButton", OnRepairBtnClick);
			m_mainCtrl.SetButtonClickListener("m_summonButton", OnSummonBtnClick);
			m_mainCtrl.SetButtonClickListener("m_catStoreButton", OnCatStoreBtnClick);
			m_mainCtrl.SetButtonClickListener("m_challengeButton", OnChallengeBtnClick);
			m_mainCtrl.SetButtonClickListener("m_qiChengButton", OnQiChengBtnClick);
		}
	}

	protected override void UpdateView()
	{
		UITaskPipeLineCtx pipeLineCtx = GetPipeLineCtx();
		m_mainCtrl.UpdateView();
		if (!pipeLineCtx.m_isTaskResume && !pipeLineCtx.m_isInitPipeLine)
		{
			return;
		}
		m_mainBguiController.SetActiveSafely(p2: false);
		if (IsFirstEnter())
		{
			ConfigDataUnrealSeaSetting p = null;
			DunHuangHelper.GetConfList(ref p);
			if (p == null)
			{
				return;
			}
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(p.Video);
			if (configDataCutInVideo != null)
			{
				CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
				{
					ShowProcess();
				});
			}
			else
			{
				ShowProcess();
			}
		}
		else
		{
			ShowProcess();
		}
	}

	private void ShowProcess()
	{
		PlayUIProcess(m_mainCtrl.ShowMainUI(p1: true));
		m_mainBguiController.SetActiveSafely(p2: true);
		m_mainBguiController.ShowAnim(DunHuangHelper.IsAllDunHuangStagesComplete());
	}

	public bool IsFirstEnter()
	{
		ILBOperationalActivityBase activityInfo = DunHuangHelper.GetActivityInfo();
		if (activityInfo != null && !m_playerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_DunHuang, activityInfo._0024eke()))
		{
			m_playerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_DunHuang, activityInfo._0024eke());
			return true;
		}
		return false;
	}

	private void OnReturnBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnReturnBtnClick");
		m_mainBguiController.SetActiveSafely(p2: false);
		PlayUIProcess(m_mainCtrl.ShowMainUI(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnQiChengBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnQiChengBtnClick");
		if (DunHuangHelper.GetActivityInfo() != null)
		{
			m_mainBguiController.SetActiveSafely(p2: false);
			DunHuangChapterUITask.StartUITask(m_currIntent, DunHuangHelper.GetFirstUnlockedLevel(), (bool flag) =>
			{
				DunHuangHelper.SetChapterListRedPoint();
				Pause();
			});
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(6916);
		}
	}

	private void OnRepairBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnRepairBtnClick");
		m_mainBguiController.SetActiveSafely(p2: false);
		FillColorMainUITask.StartUITask(CurrentIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnSummonBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnSummonBtnClick");
		OperateActivityUIUtil.JumpToSelectCard(OperationalActivityType.OperationalActivityType_DunHuang, m_currIntent, Stop);
	}

	private void OnCatStoreBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnCatStoreBtnClick");
		int p2 = DunHuangHelper.GetActivityInfo()?._0024eke() ?? 0;
		int? storeId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(p2);
		if (!storeId.HasValue)
		{
			Debug.LogError("DunHuangMainUITask storeId is null ! ActivityId=" + p2);
			return;
		}
		m_mainBguiController.SetActiveSafely(p2: false);
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ActivityStoreExchangeUITask.StartTask(storeId.Value, m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
			});
			Pause();
		});
	}

	private void OnChallengeBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnChallengeBtnClick");
		if (XianJianChallengeUtils.CheckXianJianChallenge(p1: true))
		{
			m_mainBguiController.SetActiveSafely(p2: false);
			if (XianJianChallengeUITask.StartUITask(m_currIntent) != null)
			{
				Pause();
			}
			else
			{
				Debug.LogError("XianJianChallengeUITask start failed");
			}
		}
	}
}
