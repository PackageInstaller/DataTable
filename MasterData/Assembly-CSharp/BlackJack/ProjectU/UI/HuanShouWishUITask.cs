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

public class HuanShouWishUITask(string _1) : UITask(typeof(HuanShouWishUITask).Name)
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

	public static HuanShouWishUITask StartUITask(UIIntent _1, Action _1 = null)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou, out _2))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou);
			return null;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_HuanShouWish, _1: false))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HuanShouWishUITask).Name);
		HuanShouWishUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as HuanShouWishUITask;
		if (obj == null)
		{
			Debug.LogError("start HuanShouWishUITask failed.");
		}
		return obj;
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("HuanShouWishUITask.OnBackButtonClick");
		Pause();
		ReturnPrevUITask();
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("HuanShouHangUpUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou);
	}

	private void OnRrayItemClick(int _1)
	{
		Debug.Log("HuanShouWishUITask.OnRrayItemClick");
		if (GameStaticVar.gamePlayer._0024zXD(_1))
		{
			if (m_selectPrayId != _1)
			{
				m_selectPrayId = _1;
				StartUpdatePipeLine();
			}
		}
		else
		{
			ConfigDataSBSectHuanShouPrayPointInfo configDataSBSectHuanShouPrayPointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouPrayPointInfo(_1);
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_HuanShouPrayPointLockTip), configDataSBSectHuanShouPrayPointInfo.UnlockSectLevel));
		}
	}

	private void OnPrayButtonClick(UIControllerBase _1)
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
				PlayUIProcess(m_mainCtrl.GetSweepResultUIProcess(), _1: true, delegate
				{
					ShowRewardUITask.StartUITask(prayTask.ItemList);
					StartUpdatePipeLine();
				});
			}
		};
		huanShouPrayNetTask.Start();
	}

	private void OnPrayPreviewItemClick(ItemInfo _1, GameObject _1)
	{
		Debug.Log("HuanShouWishUITask.OnPrayPreviewItemClick");
		CommonItemIconUIController.ShowDefaultItemClickDesc(_1.ItemType, _1.ItemId, _1);
	}

	private void OnAddTimeButtonClick(UIControllerBase _1)
	{
		Debug.Log("HuanShouWishUITask.OnAddTimeButtonClick");
		HuanShouPrayAddTimeUITask.StartUITask(m_currIntent, ItemFunType.ItemFunType_AddAbysslChallengeSweepNum, () =>
		{
			StartUpdatePipeLine();
		});
	}

	private void OnHangUpButtonClick(UIControllerBase _1)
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}
}
