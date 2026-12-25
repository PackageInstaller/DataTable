using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FaBaoMainUITask(string p1) : UITask(typeof(FaBaoMainUITask).Name)
{
	private FaBaoMainUIController m_mainCtrl;

	private FaoBaoUnLockSuccessUICtrl m_unLockCtrl;

	private SceneLayerBase m_unLockLayer;

	private int m_showFaBaoId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "FaBaoMainUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MagicMainPrefab.Prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "FaBaoUnLockUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MagicUnlockSuccessUIPrefab.Prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FaBaoMainUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaBaoMainUIController"),
			m_ctrlName = "FaBaoMainUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FaBaoUnLockUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaoBaoUnLockSuccessUICtrl"),
			m_ctrlName = "FaoBaoUnLockSuccessUICtrl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FaBaoMainUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(FaBaoMainUITask).Name);
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) as FaBaoMainUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JinYu");
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JinYu");
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		_ = m_mainCtrl != null;
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FaBaoMainUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_buttonFa", OnFaCb);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnDescCb);
			m_mainCtrl.EventOnUnLockCb += MainCtrlOnEventOnUnLockCb;
			m_mainCtrl.EventOnFaBaoCb += MainCtrlOnEventOnFaBaoIconCb;
			m_mainCtrl.m_lockCtrl.EventWeaponShowMat += MainCtrl_OnPathCb;
			m_mainCtrl.SetButtonClickListener("m_showButton", OnShowTipCb);
		}
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
		m_unLockCtrl = m_uiCtrlArray[1] as FaoBaoUnLockSuccessUICtrl;
		m_unLockLayer = m_layerArray[1];
	}

	private void MainCtrl_OnPathCb(ItemType p1, int p2, int p3)
	{
		ItemGetApproachUITask.StartUITask(p1, p2, m_currIntent, p3, OnPathGotoCb);
	}

	private void OnPathGotoCb()
	{
		Stop();
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnUnLockCb -= MainCtrlOnEventOnUnLockCb;
			m_mainCtrl.EventOnFaBaoCb -= MainCtrlOnEventOnFaBaoIconCb;
			m_mainCtrl.m_lockCtrl.EventWeaponShowMat -= MainCtrl_OnPathCb;
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
		base.ClearAllContextAndRes();
	}

	private void OnDescCb(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_FaBao);
	}

	private void OnShowTipCb(UIControllerBase p1)
	{
		FaBaoDescUITask.StartUITask(m_currIntent);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		FaBaoUtility.UpdateRedPoint();
		int p = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_FaBaoVideo);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (FaBaoUtility.IsFirstEnter(GameFunctionType.GameFunctionType_FaBao) && ConfigDataLoader.Instance.GetConfigDataCutInVideo(p) != null)
			{
				ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(p);
				CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
				{
					PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
					ShowUI();
				});
			}
			else
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
				ShowUI();
			}
			CheckFaBaoUnLock();
		}
		else
		{
			ShowUI();
		}
	}

	protected void ShowUI()
	{
		m_mainCtrl.UpdatePanel(m_showFaBaoId);
		m_showFaBaoId = 0;
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		m_mainCtrl.CleanCache();
		Pause();
		ReturnPrevUITask();
		ReleaseOnLowMemory();
	}

	private void OnFaCb(UIControllerBase p1)
	{
		int iD = m_mainCtrl.CurFaBaoConf.ID;
		if (m_playerContext.GamePlayer._0024YtD(iD) is FaBaoActor faBaoActor && faBaoActor._0024rOC())
		{
			FaoBaoUITask.StartUITask(iD, FaoBaoUITask.FaBaoUIType.Soul, m_currIntent);
			Pause();
		}
	}

	private void MainCtrlOnEventOnUnLockCb(int p1)
	{
		StartFaBaoUnlockTask(p1);
	}

	private void MainCtrlOnEventOnFaBaoIconCb(ConfigDataFaBaoInfo p1)
	{
		FaBaoActor faBaoActor = m_playerContext.GamePlayer._0024YtD(p1.ID) as FaBaoActor;
		int p2 = faBaoActor?._0024QOC() ?? 1;
		ConfigDataFaBaoLevelInfo levelInfo = p1.GetLevelInfo(p2);
		if (levelInfo == null)
		{
			Debug.LogError("In fabaoConf,get level error ,fabao id is " + p1.ID + "  level is" + p2);
		}
		else
		{
			FaBaoSkillUITask.StartUITask(levelInfo.SkillId, faBaoActor, null);
		}
	}

	private bool StartFaBaoUnlockTask(int p1, bool p2 = true)
	{
		bool flag = m_playerContext.GamePlayer._0024ztD(p1, out var p3);
		if (!flag & p2)
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
		}
		FaBaoUnlockNetTask faBaoUnlockNetTask = new FaBaoUnlockNetTask(p1);
		faBaoUnlockNetTask.EventOnStop += (Task task) =>
		{
			FaBaoUnlockNetTask faBaoUnlockNetTask2 = task as FaBaoUnlockNetTask;
			if (faBaoUnlockNetTask2.Result == 0)
			{
				ShowFaBaoUnLock(p1);
				m_showFaBaoId = p1;
				UpdateView();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(faBaoUnlockNetTask2.Result);
			}
		};
		faBaoUnlockNetTask.Start();
		return flag;
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void ShowFaBaoUnLock(int p1)
	{
		ShowOrHideLayer(p1: true, m_unLockLayer);
		m_unLockCtrl.UpdatePanel(p1, () =>
		{
			ShowOrHideLayer(p1: false, m_unLockLayer);
		});
	}

	private void CheckFaBaoUnLock()
	{
		foreach (KeyValuePair<int, ConfigDataFaBaoInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoInfo())
		{
			ConfigDataFaBaoInfo value = item.Value;
			int p = 0;
			if (m_playerContext.GamePlayer._0024ztD(item.Key, out p) && value.UnlockNeedItems.Count == 0 && value.UnlockCondInfoList.Count != 0)
			{
				StartFaBaoUnlockTask(item.Key, p2: false);
				break;
			}
		}
	}

	private void ReleaseOnLowMemory()
	{
		if (DeviceInfoRatingHelper._0024sob())
		{
			UIManager.Instance.StopUITask(typeof(FaBaoMainUITask).Name);
			UIManager.Instance.StopUITask(typeof(FaoBaoUITask).Name);
			UIManager.Instance.StopUITask(typeof(FaBaoSkillUITask).Name);
			UIManager.Instance.StopUITask(typeof(FaBaoSlotTipUITask).Name);
			UIManager.Instance.StopUITask(typeof(FaBaoLevelUpUITask).Name);
			UIManager.Instance.StopUITask(typeof(FaBaoBagUITask).Name);
			UIManager.Instance.StopUITask(typeof(FaBaoChooseHeroUITask).Name);
			UIManager.Instance.StopUITask(typeof(FaBaoLingBaoReclaimUITask).Name);
			UIManager.Instance.StopUITask(typeof(FaBaoLingBaoRewardUITask).Name);
			UIManager.Instance.StopUITask(typeof(FaBaoLingBaoTipUITask).Name);
			UIManager.Instance.StopUITask(typeof(FaBaoSoulChangeUITask).Name);
			UIManager.Instance.StopUITask(typeof(FaBaoLingBaoReclaimUITask).Name);
		}
	}
}
