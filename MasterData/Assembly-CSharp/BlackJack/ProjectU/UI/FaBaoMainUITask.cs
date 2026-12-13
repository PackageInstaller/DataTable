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

public class FaBaoMainUITask(string _1) : UITask(typeof(FaBaoMainUITask).Name)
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

	public static FaBaoMainUITask StartUITask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FaBaoMainUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as FaBaoMainUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JinYu");
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JinYu");
		return base.OnResume(_1, _1);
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
		Singleton<EventManager>.Instance._0024MNb(EventID.Bag_ItemChange, OnItemChangeCb);
		m_unLockCtrl = m_uiCtrlArray[1] as FaoBaoUnLockSuccessUICtrl;
		m_unLockLayer = m_layerArray[1];
	}

	private void MainCtrl_OnPathCb(ItemType _1, int _1, int _1)
	{
		ItemGetApproachUITask.StartUITask(_1, _1, m_currIntent, _1, OnPathGotoCb);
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
		Singleton<EventManager>.Instance._0024pNb(EventID.Bag_ItemChange, OnItemChangeCb);
		base.ClearAllContextAndRes();
	}

	private void OnDescCb(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_FaBao);
	}

	private void OnShowTipCb(UIControllerBase _1)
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
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_FaBaoVideo);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (FaBaoUtility.IsFirstEnter(GameFunctionType.GameFunctionType_FaBao) && ConfigDataLoader.Instance.GetConfigDataCutInVideo(num) != null)
			{
				ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(num);
				CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
				{
					PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
					ShowUI();
				});
			}
			else
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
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

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		m_mainCtrl.CleanCache();
		Pause();
		ReturnPrevUITask();
		ReleaseOnLowMemory();
	}

	private void OnFaCb(UIControllerBase _1)
	{
		int iD = m_mainCtrl.CurFaBaoConf.ID;
		if (m_playerContext.GamePlayer._0024GnD(iD) is FaBaoActor faBaoActor && faBaoActor._0024wjC())
		{
			FaoBaoUITask.StartUITask(iD, FaoBaoUITask.FaBaoUIType.Soul, m_currIntent);
			Pause();
		}
	}

	private void MainCtrlOnEventOnUnLockCb(int _1)
	{
		StartFaBaoUnlockTask(_1);
	}

	private void MainCtrlOnEventOnFaBaoIconCb(ConfigDataFaBaoInfo _1)
	{
		FaBaoActor faBaoActor = m_playerContext.GamePlayer._0024GnD(_1.ID) as FaBaoActor;
		int num = faBaoActor?._0024VjC() ?? 1;
		ConfigDataFaBaoLevelInfo levelInfo = _1.GetLevelInfo(num);
		if (levelInfo == null)
		{
			Debug.LogError("In fabaoConf,get level error ,fabao id is " + _1.ID + "  level is" + num);
		}
		else
		{
			FaBaoSkillUITask.StartUITask(levelInfo.SkillId, faBaoActor, null);
		}
	}

	private bool StartFaBaoUnlockTask(int _1, bool _1 = true)
	{
		bool flag = m_playerContext.GamePlayer._0024hnD(_1, out var _2);
		if (!flag & _1)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		FaBaoUnlockNetTask faBaoUnlockNetTask = new FaBaoUnlockNetTask(_1);
		faBaoUnlockNetTask.EventOnStop += (Task task) =>
		{
			FaBaoUnlockNetTask faBaoUnlockNetTask2 = task as FaBaoUnlockNetTask;
			if (faBaoUnlockNetTask2.Result == 0)
			{
				ShowFaBaoUnLock(_1);
				m_showFaBaoId = _1;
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void ShowFaBaoUnLock(int _1)
	{
		ShowOrHideLayer(_1: true, m_unLockLayer);
		m_unLockCtrl.UpdatePanel(_1, () =>
		{
			ShowOrHideLayer(_1: false, m_unLockLayer);
		});
	}

	private void CheckFaBaoUnLock()
	{
		foreach (KeyValuePair<int, ConfigDataFaBaoInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoInfo())
		{
			ConfigDataFaBaoInfo value = item.Value;
			int  = 0;
			if (m_playerContext.GamePlayer._0024hnD(item.Key, out ) && value.UnlockNeedItems.Count == 0 && value.UnlockCondInfoList.Count != 0)
			{
				StartFaBaoUnlockTask(item.Key, _1: false);
				break;
			}
		}
	}

	private void ReleaseOnLowMemory()
	{
		if (DeviceInfoRatingHelper._0024INb())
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
