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

public class HuanShouSaveUITask(string _1) : UITask(typeof(HuanShouSaveUITask).Name)
{
	private static int m_clickSlotIndex = 0;

	private HuanShouSaveUIController m_mainCtrl;

	public static List<SBSectHuanShouPrefabInstance> m_tuplesInfo = new List<SBSectHuanShouPrefabInstance>(3) { null, null, null };

	private List<SBSectHuanShouSnapshotInfo> m_snapshotInfos = new List<SBSectHuanShouSnapshotInfo>(3);

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanShouSaveUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouBefallPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouSaveUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouSaveUIController"),
			m_ctrlName = "HuanShouSaveUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HuanShouSaveUITask StartUITask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HuanShouSaveUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as HuanShouSaveUITask;
	}

	public static void CleanCahce()
	{
		m_tuplesInfo = new List<SBSectHuanShouPrefabInstance>(3) { null, null, null };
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
			m_mainCtrl = m_uiCtrlArray[0] as HuanShouSaveUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnConfirmButtonClick);
			m_mainCtrl.SetButtonClickListener("m_befallButton", OnSaveCb);
			m_mainCtrl.EventOnClick += MainCtrlOnEventOnClick;
			m_mainCtrl.EventOnReplace += MainCtrlOnEventOnRepalce;
		}
		Singleton<EventManager>.Instance._0024nNb<SBSectHuanShouPrefabInstance>(EventID.HuanShou_SaveChoose, OnChooseCbEnd);
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClick -= MainCtrlOnEventOnClick;
			m_mainCtrl.EventOnReplace -= MainCtrlOnEventOnRepalce;
		}
		Singleton<EventManager>.Instance._0024PNb<SBSectHuanShouPrefabInstance>(EventID.HuanShou_SaveChoose, OnChooseCbEnd);
		base.ClearAllContextAndRes();
	}

	private void MainCtrlOnEventOnClick(HuanShouSaveItemUIController _1)
	{
		if (_1.m_info == null)
		{
			Debug.LogError("HuanShouSaveItemUIController , ctrl.m_info is null");
			return;
		}
		SBSectHuanShouSnapshotInstanceInfo sBSectHuanShouSnapshotInstanceInfo = new SBSectHuanShouSnapshotInstanceInfo(_1.m_info);
		HuanShouInfoUITask.StartSnapUITask(m_currIntent, sBSectHuanShouSnapshotInstanceInfo);
	}

	private void MainCtrlOnEventOnRepalce(HuanShouSaveItemUIController _1)
	{
		if (!GameStaticVar.gamePlayer._0024yXD(_1.Index, out var _) || !SBSectHomeUIUtil.IsInReward())
		{
			Debug.LogError("In MainCtrlOnEventOnRepalce, on state is not ");
			return;
		}
		if (HuanShouUtils.GetValidPrefabLst().Count == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HuanShouTip11);
			return;
		}
		m_clickSlotIndex = _1.Index;
		HuanShouListUITask.StartUITask(m_currIntent, HuanShouListUITask.E_HuanShouType.Save);
	}

	private void OnChooseCbEnd(SBSectHuanShouPrefabInstance _1)
	{
		int num = m_tuplesInfo.FindIndex((SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance) => sBSectHuanShouPrefabInstance != null && sBSectHuanShouPrefabInstance._0024YEc() == _1._0024YEc());
		if (num >= 0)
		{
			m_tuplesInfo.set_Item(num, (SBSectHuanShouPrefabInstance)null);
		}
		m_tuplesInfo.set_Item(m_clickSlotIndex, _1);
		StartUpdatePipeLine();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_snapshotInfos = new List<SBSectHuanShouSnapshotInfo> { null, null, null };
		for (int i = 0; i < 3; i++)
		{
			SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = m_playerContext.GamePlayer._0024gXD(i);
			if (sBSectHuanShouSnapshotInfo != null)
			{
				m_snapshotInfos.set_Item(i, sBSectHuanShouSnapshotInfo);
			}
		}
		for (int j = 0; j < m_tuplesInfo.Count; j++)
		{
			SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = m_tuplesInfo.get_Item(j);
			if (sBSectHuanShouPrefabInstance != null)
			{
				m_snapshotInfos.set_Item(j, sBSectHuanShouPrefabInstance._0024ZEc());
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.UpdatePanel(m_snapshotInfos);
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void OnSaveCb(UIControllerBase _1)
	{
		if (!SBSectHomeUIUtil.IsInReward())
		{
			CommonUtility.ShowErrorCodeStringInfo(13597);
			return;
		}
		int num = 0;
		for (int i = 0; i < m_mainCtrl.m_itemCtrls.Count; i++)
		{
			if (m_mainCtrl.m_itemCtrls.get_Item(i).m_info != null && m_mainCtrl.m_itemCtrls.get_Item(i).m_info.HuanShouId > 0)
			{
				num++;
			}
		}
		if (num == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HuanShouTip14);
		}
		else
		{
			MessageBox.Show(StringTableId.StringTableId_HuanShouTip2, ChooseNetTask, null);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void ChooseNetTask()
	{
		m_mainCtrl.GetSlotIds();
		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>();
		for (int i = 0; i < m_tuplesInfo.Count; i++)
		{
			if (m_tuplesInfo.get_Item(i) != null)
			{
				KeyValuePair<int, int> item = new KeyValuePair<int, int>(i, m_tuplesInfo.get_Item(i)._0024YEc());
				list.Add(item);
			}
			else
			{
				KeyValuePair<int, int> item2 = new KeyValuePair<int, int>(i, -1);
				list.Add(item2);
			}
		}
		BSectHuanShouSaveSnapshotNetTask bSectHuanShouSaveSnapshotNetTask = new BSectHuanShouSaveSnapshotNetTask(list);
		bSectHuanShouSaveSnapshotNetTask.EventOnStop += (Task task) =>
		{
			BSectHuanShouSaveSnapshotNetTask bSectHuanShouSaveSnapshotNetTask2 = task as BSectHuanShouSaveSnapshotNetTask;
			if (bSectHuanShouSaveSnapshotNetTask2.Result == 0)
			{
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(bSectHuanShouSaveSnapshotNetTask2.Result);
			}
		};
		bSectHuanShouSaveSnapshotNetTask.Start();
	}
}
