using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HuanShouWishUITask(string p1) : UITask(typeof(HuanShouWishUITask).Name)
{
	private int m_selectPrayId;

	private List<int> m_prayIdList = new List<int>();

	private HuanShouWishUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanShouWishUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouUnitingPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouWishUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouWishUIController"),
			m_ctrlName = "HuanShouWishUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HuanShouWishUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		int p3 = 0;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou, out p3))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou);
			return null;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_HuanShouWish, p2: false))
		{
			return null;
		}
		UIIntentReturnable p4 = new UIIntentReturnable(p1, typeof(HuanShouWishUITask).Name);
		HuanShouWishUITask obj = UIManager.Instance.StartUITask(p4, p2: true, p3: false, p2) as HuanShouWishUITask;
		if (obj == null)
		{
			Debug.LogError("start HuanShouWishUITask failed.");
		}
		return obj;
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
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_sweepButton", null);
			m_mainCtrl.SetButtonClickListener("m_exRewardButton", null);
			m_mainCtrl.SetButtonClickListener("m_addTimeButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_hangUpButton", null);
			m_mainCtrl.EventOnPrayItemClick -= OnRrayItemClick;
			m_mainCtrl.EventOnPrayPreviewItemClick -= OnPrayPreviewItemClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as HuanShouWishUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_prayButton", OnPrayButtonClick);
			m_mainCtrl.SetButtonClickListener("m_addTimeButton", OnAddTimeButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_hangUpButton", OnHangUpButtonClick);
			m_mainCtrl.EventOnPrayItemClick += OnRrayItemClick;
			m_mainCtrl.EventOnPrayPreviewItemClick += OnPrayPreviewItemClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_prayIdList.Clear();
			m_prayIdList.AddRange(ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouPrayPointInfo().Keys);
			m_selectPrayId = 0;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.ClearPanel();
		}
		m_mainCtrl.UpdatePanel(m_selectPrayId, m_prayIdList);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("HuanShouWishUITask.OnBackButtonClick");
		Pause();
		ReturnPrevUITask();
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("HuanShouHangUpUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou);
	}

	private void OnRrayItemClick(int p1)
	{
		Debug.Log("HuanShouWishUITask.OnRrayItemClick");
		if (GameStaticVar.gamePlayer._0024FEe(p1))
		{
			if (m_selectPrayId != p1)
			{
				m_selectPrayId = p1;
				StartUpdatePipeLine();
			}
		}
		else
		{
			ConfigDataSBSectHuanShouPrayPointInfo configDataSBSectHuanShouPrayPointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouPrayPointInfo(p1);
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_HuanShouPrayPointLockTip), configDataSBSectHuanShouPrayPointInfo.UnlockSectLevel));
		}
	}

	private void OnPrayButtonClick(UIControllerBase p1)
	{
		Debug.Log("HuanShouWishUITask.OnPrayButtonClick");
		if (!m_prayIdList.Contains(m_selectPrayId))
		{
			return;
		}
		HuanShouPrayNetTask huanShouPrayNetTask = new HuanShouPrayNetTask(m_selectPrayId);
		huanShouPrayNetTask.EventOnStop += (Task task) =>
		{
			HuanShouPrayNetTask prayTask = task as HuanShouPrayNetTask;
			if (prayTask != null && prayTask.Result == 0)
			{
				PlayUIProcess(m_mainCtrl.GetSweepResultUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
				{
					ShowRewardUITask.StartUITask(prayTask.ItemList);
					StartUpdatePipeLine();
				});
			}
		};
		huanShouPrayNetTask.Start();
	}

	private void OnPrayPreviewItemClick(ItemInfo p1, GameObject p2)
	{
		Debug.Log("HuanShouWishUITask.OnPrayPreviewItemClick");
		CommonItemIconUIController.ShowDefaultItemClickDesc(p1.ItemType, p1.ItemId, p2);
	}

	private void OnAddTimeButtonClick(UIControllerBase p1)
	{
		Debug.Log("HuanShouWishUITask.OnAddTimeButtonClick");
		HuanShouPrayAddTimeUITask.StartUITask(m_currIntent, ItemFunType.ItemFunType_AddAbysslChallengeSweepNum, () =>
		{
			StartUpdatePipeLine();
		});
	}

	private void OnHangUpButtonClick(UIControllerBase p1)
	{
		Debug.Log("HuanShouWishUITask.OnHangUpButtonClick");
		if (m_currIntent is UIIntentReturnable uIIntentReturnable && uIIntentReturnable.PrevTaskIntent.TargetTaskName == typeof(HuanShouHangUpUITask).Name)
		{
			OnBackButtonClick(null);
			return;
		}
		HuanShouHangUpUITask.StartUITask(m_currIntent);
		Pause();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}
}
