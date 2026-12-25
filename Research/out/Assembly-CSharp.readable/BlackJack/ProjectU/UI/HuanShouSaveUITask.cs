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

public class HuanShouSaveUITask(string p1) : UITask(typeof(HuanShouSaveUITask).Name)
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

	public static HuanShouSaveUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(HuanShouSaveUITask).Name);
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) as HuanShouSaveUITask;
	}

	public static void CleanCahce()
	{
		m_tuplesInfo = new List<SBSectHuanShouPrefabInstance>(3) { null, null, null };
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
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
		Singleton<EventManager>.Instance._0024Wob<SBSectHuanShouPrefabInstance>(EventID.HuanShou_SaveChoose, OnChooseCbEnd);
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClick -= MainCtrlOnEventOnClick;
			m_mainCtrl.EventOnReplace -= MainCtrlOnEventOnRepalce;
		}
		Singleton<EventManager>.Instance._0024zob<SBSectHuanShouPrefabInstance>(EventID.HuanShou_SaveChoose, OnChooseCbEnd);
		base.ClearAllContextAndRes();
	}

	private void MainCtrlOnEventOnClick(HuanShouSaveItemUIController p1)
	{
		if (p1.m_info == null)
		{
			Debug.LogError("HuanShouSaveItemUIController , ctrl.m_info is null");
			return;
		}
		SBSectHuanShouSnapshotInstanceInfo p2 = new SBSectHuanShouSnapshotInstanceInfo(p1.m_info);
		HuanShouInfoUITask.StartSnapUITask(m_currIntent, p2);
	}

	private void MainCtrlOnEventOnRepalce(HuanShouSaveItemUIController p1)
	{
		if (!GameStaticVar.gamePlayer._0024EEe(p1.Index, out var _) || !SBSectHomeUIUtil.IsInReward())
		{
			Debug.LogError("In MainCtrlOnEventOnRepalce, on state is not ");
			return;
		}
		if (HuanShouUtils.GetValidPrefabLst().Count == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HuanShouTip11);
			return;
		}
		m_clickSlotIndex = p1.Index;
		HuanShouListUITask.StartUITask(m_currIntent, HuanShouListUITask.E_HuanShouType.Save);
	}

	private void OnChooseCbEnd(SBSectHuanShouPrefabInstance p1)
	{
		int num = m_tuplesInfo.FindIndex((SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance) => sBSectHuanShouPrefabInstance != null && sBSectHuanShouPrefabInstance._0024mic() == p1._0024mic());
		if (num >= 0)
		{
			m_tuplesInfo.set_Item(num, (SBSectHuanShouPrefabInstance)null);
		}
		m_tuplesInfo.set_Item(m_clickSlotIndex, p1);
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
			SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = m_playerContext.GamePlayer._0024Mee(i);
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
				m_snapshotInfos.set_Item(j, sBSectHuanShouPrefabInstance._0024nic());
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.UpdatePanel(m_snapshotInfos);
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void OnSaveCb(UIControllerBase p1)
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

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void ChooseNetTask()
	{
		m_mainCtrl.GetSlotIds();
		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>();
		for (int i = 0; i < m_tuplesInfo.Count; i++)
		{
			if (m_tuplesInfo.get_Item(i) != null)
			{
				KeyValuePair<int, int> item = new KeyValuePair<int, int>(i, m_tuplesInfo.get_Item(i)._0024mic());
				list.Add(item);
			}
			else
			{
				KeyValuePair<int, int> item2 = new KeyValuePair<int, int>(i, -1);
				list.Add(item2);
			}
		}
		BSectHuanShouSaveSnapshotNetTask bSectHuanShouSaveSnapshotNetTask = new BSectHuanShouSaveSnapshotNetTask(list);
		bSectHuanShouSaveSnapshotNetTask.EventOnStop += (Task p1) =>
		{
			BSectHuanShouSaveSnapshotNetTask bSectHuanShouSaveSnapshotNetTask2 = p1 as BSectHuanShouSaveSnapshotNetTask;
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
