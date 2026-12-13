using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HuanShouInfoUITask(string _1) : UITask(typeof(HuanShouInfoUITask).Name)
{
	public enum E_HuanShouInfoUIType
	{
		List,
		Single,
		SnapShot
	}

	private HuanShouInfoUIController m_mainCtrl;

	protected E_HuanShouInfoUIType m_uiType;

	private int m_index;

	private SBSectHuanShouPrefabInstance m_insInfo;

	private SBSectHuanShouSnapshotInstanceInfo m_snapInfo;

	private HuanShouJieJinInfoUnlockCtrl m_unLockCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanShouInfoUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouUsePrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouInfoUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouInfoUIController"),
			m_ctrlName = "HuanShouInfoUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouInfoUI",
			m_attachPath = "./UnlockPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouJieJinInfoUnlockCtrl"),
			m_ctrlName = "HuanShouJieJinInfoUnlockCtrl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HuanShouInfoUITask StartUITask(UIIntent _1, int _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HuanShouInfoUITask).Name);
		uIIntentReturnable.SetParam("Index", _1);
		uIIntentReturnable.SetParam("HuanShouUIType", E_HuanShouInfoUIType.List);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as HuanShouInfoUITask;
	}

	public static HuanShouInfoUITask StartUITask(UIIntent _1, SBSectHuanShouPrefabInstance _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HuanShouInfoUITask).Name);
		uIIntentReturnable.SetParam("HuanShouUIType", E_HuanShouInfoUIType.Single);
		uIIntentReturnable.SetParam("SBSectHuanShouPrefabInstance", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as HuanShouInfoUITask;
	}

	public static HuanShouInfoUITask StartSnapUITask(UIIntent _1, SBSectHuanShouSnapshotInstanceInfo _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HuanShouInfoUITask).Name);
		uIIntentReturnable.SetParam("HuanShouUIType", E_HuanShouInfoUIType.SnapShot);
		uIIntentReturnable.SetParam("SBSectHuanShouSnapshotInfo", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as HuanShouInfoUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as HuanShouInfoUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnConfirmButtonClick);
			m_mainCtrl.SetButtonClickListener("m_useButton", OnSureCb);
			m_mainCtrl.SetButtonClickListener("m_conditionButton", OnConditionCb);
			m_mainCtrl.SetButtonClickListener("m_blackBG", OnConfirmButtonClick);
		}
		m_unLockCtrl = m_uiCtrlArray[1] as HuanShouJieJinInfoUnlockCtrl;
		if (m_unLockCtrl != null)
		{
			m_unLockCtrl.SetButtonClickListener("m_closeButton", OnLockUIClose);
		}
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
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true, m_uiType == E_HuanShouInfoUIType.List));
		}
		m_mainCtrl.m_uiType = m_uiType;
		if (m_uiType == E_HuanShouInfoUIType.List)
		{
			m_mainCtrl.UpdatePanel();
		}
		else if (m_uiType == E_HuanShouInfoUIType.SnapShot)
		{
			m_mainCtrl.UpdateSnapPanel(m_snapInfo);
		}
		else
		{
			m_mainCtrl.UpdateSinglePanel(m_insInfo);
		}
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		Stop();
	}

	private void OnSureCb(UIControllerBase _1)
	{
		SBSectHuanShouPrefabChangeBaseNetTask sBSectHuanShouPrefabChangeBaseNetTask = new SBSectHuanShouPrefabChangeBaseNetTask(m_index, m_mainCtrl.m_curItem.m_huanShouConf.ID);
		sBSectHuanShouPrefabChangeBaseNetTask.EventOnStop += (Task task) =>
		{
			SBSectHuanShouPrefabChangeBaseNetTask sBSectHuanShouPrefabChangeBaseNetTask2 = task as SBSectHuanShouPrefabChangeBaseNetTask;
			if (sBSectHuanShouPrefabChangeBaseNetTask2.Result == 0)
			{
				Stop();
				Singleton<EventManager>.Instance._0024VNb(EventID.HuanShou_PrefabChangeBase, m_index);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(sBSectHuanShouPrefabChangeBaseNetTask2.Result);
			}
		};
		sBSectHuanShouPrefabChangeBaseNetTask.Start();
	}

	private void OnConditionCb(UIControllerBase _1)
	{
		if (!GameStaticVar.gamePlayer._0024qde(m_mainCtrl.ConfHuanShouInfo.ID))
		{
			m_unLockCtrl.UpdateInfo(m_mainCtrl.ConfHuanShouInfo);
			m_unLockCtrl.Show(_1: true);
		}
	}

	private void OnLockUIClose(UIControllerBase _1)
	{
		m_unLockCtrl.Show(_1: false);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_index = uIIntentCustom.GetStructParam<int>("Index");
			m_uiType = uIIntentCustom.GetStructParam<E_HuanShouInfoUIType>("HuanShouUIType");
			m_insInfo = uIIntentCustom.GetClassParam<SBSectHuanShouPrefabInstance>("SBSectHuanShouPrefabInstance");
			m_snapInfo = uIIntentCustom.GetClassParam<SBSectHuanShouSnapshotInstanceInfo>("SBSectHuanShouSnapshotInfo");
		}
	}
}
