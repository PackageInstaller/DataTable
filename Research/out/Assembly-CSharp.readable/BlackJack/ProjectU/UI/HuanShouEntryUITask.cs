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

public class HuanShouEntryUITask(string p1) : UITask(typeof(HuanShouEntryUITask).Name)
{
	private HuanShouEntryUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanShouEntryUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouEntryUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouEntryUIController"),
			m_ctrlName = "HuanShouEntryUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HuanShouEntryUITask StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(HuanShouEntryUITask).Name);
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2) as HuanShouEntryUITask;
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
			m_mainCtrl = m_uiCtrlArray[0] as HuanShouEntryUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnConfirmButtonClick);
			m_mainCtrl.SetButtonClickListener("m_callPalacButton", OnCallCb);
			m_mainCtrl.SetButtonClickListener("m_wishButton", OnHookCb);
			m_mainCtrl.SetButtonClickListener("m_jieJingButton", OnHuanShouJieJinCb);
			m_mainCtrl.SetButtonClickListener("m_befallButton", OnJiangShiCb);
			m_mainCtrl.SetButtonClickListener("m_befallButton", OnJiangShiCb);
			m_mainCtrl.SetButtonClickListener("m_crystalButton", OnCryStalCb);
		}
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.HuanShou_PrefabChangeBase, OnHuanShouChg);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		Singleton<EventManager>.Instance._0024zob<int>(EventID.HuanShou_PrefabChangeBase, OnHuanShouChg);
	}

	private void OnHuanShouChg(int p1)
	{
		if (State != TaskState.Running)
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			HuanShouListUITask.StartUITask(m_currIntent, HuanShouListUITask.E_HuanShouType.List, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(HuanShouListUITask));
			});
			Pause();
		});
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		HuanShouUtils.UpdateRedPoint();
		m_mainCtrl.UpdatePanel();
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void OnCallCb(UIControllerBase p1)
	{
		if (SBSectHomeUIUtil.IsOffSeason())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HuanShouTip6);
			return;
		}
		List<SBSectHuanShouPrefabInstance> list = GameStaticVar.gamePlayer._0024dEe();
		List<SBSectHuanShouPrefabInstance> list2 = ((list != null) ? list.FindAll((SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance) => sBSectHuanShouPrefabInstance != null && sBSectHuanShouPrefabInstance._0024fNe() > 0) : new List<SBSectHuanShouPrefabInstance>());
		if (SBSectHomeUIUtil.IsInReward() && list2.Count == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HuanShouTip12);
			return;
		}
		if (list2.Count == 0)
		{
			HuanShouInfoUITask.StartUITask(m_currIntent, 0);
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			HuanShouListUITask.StartUITask(m_currIntent, HuanShouListUITask.E_HuanShouType.List, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(HuanShouListUITask));
			});
			Pause();
		});
	}

	private void OnHookCb(UIControllerBase p1)
	{
		if (!SBSectHomeUIUtil.IsOnSeason())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HuanShouTip6);
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			HuanShouHangUpUITask.StartUITask(m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(HuanShouHangUpUITask));
			});
			Pause();
		});
	}

	private void OnHuanShouJieJinCb(UIControllerBase p1)
	{
		if (SBSectHomeUIUtil.IsOffSeason())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HuanShouTip6);
		}
		else
		{
			if (!HuanShouUtils.CheckJieJinCanIn(p1: true))
			{
				return;
			}
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				HuanShouJieJinUITask.StartUITask(m_currIntent, HuanShouJieJinUITask.E_JieJinUIType.JinPan, 0, HuanShouListUITask.E_HuanShouType.List, -1, () =>
				{
					Pause();
					UIUtility.UITaskLoadAllResCompleted(typeof(HuanShouJieJinUITask));
				});
			});
		}
	}

	private void OnJiangShiCb(UIControllerBase p1)
	{
		if (!SBSectHomeUIUtil.IsOffSeason() && !SBSectHomeUIUtil.IsInReward())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HuanShouTip6);
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			HuanShouSaveUITask.StartUITask(m_currIntent, () =>
			{
				Pause();
				UIUtility.UITaskLoadAllResCompleted(typeof(HuanShouSaveUITask));
			});
		});
	}

	private void OnCryStalCb(UIControllerBase p1)
	{
		if (!SBSectHomeUIUtil.IsOnSeason())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HuanShouTip6);
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			HuanShouCrystalGrowUITask.StartTask(m_currIntent, HuanShouCrystalGrowUITab.Strengthen, 0L);
			Pause();
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}
}
