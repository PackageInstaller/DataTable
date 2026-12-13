using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FaBaoSlotTipUITask(string _1) : UITask(typeof(FaBaoSlotTipUITask).Name)
{
	private FaBaoSlotTipUIController m_mainCtrl;

	private int m_soulSlotId;

	private FaBaoActor m_faBaoActor;

	private GameObject m_objForPos;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FaBaoSlotTipUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MainInterfacePanel.Prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FaBaoSlotTipUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaBaoSlotTipUIController"),
			m_ctrlName = "FaBaoSlotTipUIController"
		}
	};

	private FaBaoSoulSlotInfo SoulSlotInfo
	{
		get
		{
			FaBaoSoulType ;
			return m_faBaoActor._0024ZjC(m_soulSlotId, out );
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FaBaoSlotTipUITask StartUITask(int _1, FaBaoActor _1, GameObject _1, UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FaBaoSlotTipUITask).Name);
		uIIntentReturnable.SetParam("SlotId", _1);
		uIIntentReturnable.SetParam("FaBaoActor", _1);
		uIIntentReturnable.SetParam("ObjPos", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as FaBaoSlotTipUITask;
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
			m_mainCtrl = m_uiCtrlArray[0] as FaBaoSlotTipUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBG", OnCloseCb);
			m_mainCtrl.SetButtonClickListener("m_buttonImage", OnUnderBtnCb);
			m_mainCtrl.SetButtonClickListener("m_unLockBtn", OnUnderBtnCb);
			m_mainCtrl.EventWeaponShowMat += MainCtrl_OnPathCb;
			Singleton<EventManager>.Instance._0024MNb(EventID.Bag_ItemChange, OnItemChangeCb);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventWeaponShowMat -= MainCtrl_OnPathCb;
			Singleton<EventManager>.Instance._0024pNb(EventID.Bag_ItemChange, OnItemChangeCb);
		}
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true), _1: true, delegate
			{
				m_mainCtrl.ResetScrollRect();
			});
			m_mainCtrl.RefreshPos(m_objForPos, 1);
		}
		m_mainCtrl.ResetScrollRect();
		m_mainCtrl.UpdatePanel(m_soulSlotId, m_faBaoActor);
	}

	private void OnCloseCb(UIControllerBase _1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void OnUnderBtnCb(UIControllerBase _1)
	{
		switch (m_mainCtrl.CurUIState)
		{
		case FaBaoSlotTipUIController.UIState.UnLock:
			StartUnlockNetTask(m_faBaoActor._0024vjC(), m_soulSlotId);
			break;
		case FaBaoSlotTipUIController.UIState.LevelUp:
			StartLevelUpNetTask(m_faBaoActor._0024vjC(), m_soulSlotId);
			break;
		case FaBaoSlotTipUIController.UIState.Add:
		case FaBaoSlotTipUIController.UIState.Change:
			StartSoulChange();
			break;
		}
	}

	private void StartSoulChange()
	{
		Pause();
		FaBaoSoulChangeUITask.StartUITask(SoulSlotInfo, m_faBaoActor, m_currIntent);
	}

	private void MainCtrl_OnPathCb(ItemType _1, int _1, int _1)
	{
		UIIntent uIIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
		ItemGetApproachUITask.StartUITask(_1, _1, uIIntent, _1, OnPathGotoCb);
	}

	private void OnPathGotoCb()
	{
		Stop();
		UIIntent uIIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
		if (uIIntent != null)
		{
			UIUtility.StopUITask(uIIntent.TargetTaskName);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_faBaoActor = uIIntentCustom.GetClassParam<FaBaoActor>("FaBaoActor");
			m_soulSlotId = uIIntentCustom.GetStructParam<int>("SlotId");
			m_objForPos = uIIntentCustom.GetClassParam<GameObject>("ObjPos");
		}
	}

	private void StartUnlockNetTask(int _1, int _1)
	{
		int _2 = 0;
		bool flag = m_playerContext.GamePlayer._0024InD(_1, _1, out _2);
		if (_2 == 13013)
		{
			ShowLackItem();
			return;
		}
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		FaBaoSoulSlotUnlockNetTask faBaoSoulSlotUnlockNetTask = new FaBaoSoulSlotUnlockNetTask(_1, _1);
		faBaoSoulSlotUnlockNetTask.EventOnStop += (Task task) =>
		{
			FaBaoSoulSlotUnlockNetTask faBaoSoulSlotUnlockNetTask2 = task as FaBaoSoulSlotUnlockNetTask;
			if (faBaoSoulSlotUnlockNetTask2.Result == 0)
			{
				StartUpdatePipeLine();
				Singleton<EventManager>.Instance._0024SNb(EventID.FaBao_SlotUnLock, _1, _1);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(faBaoSoulSlotUnlockNetTask2.Result);
			}
		};
		faBaoSoulSlotUnlockNetTask.Start();
	}

	public bool ShowLackItem()
	{
		ConfigDataFaBaoSoulSlotExtInfo getUnlockSlotExtInfo = m_mainCtrl.GetUnlockSlotExtInfo;
		if (getUnlockSlotExtInfo == null)
		{
			Debug.LogError("in ShowMat, mat is null !");
			return false;
		}
		foreach (ItemInfo unlockNeedItem in getUnlockSlotExtInfo.UnlockNeedItems)
		{
			if (m_playerContext.GamePlayer._0024nOd(unlockNeedItem.ItemType, unlockNeedItem.ItemId) < unlockNeedItem.Count)
			{
				MainCtrl_OnPathCb(unlockNeedItem.ItemType, unlockNeedItem.ItemId, unlockNeedItem.Count);
				return true;
			}
		}
		return false;
	}

	private void StartLevelUpNetTask(int _1, int _1)
	{
		int _2 = 0;
		bool flag = m_playerContext.GamePlayer._0024jnD(_1, _1, out _2);
		if (_2 == 13013)
		{
			ShowLackItem();
			return;
		}
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		FaBaoSoulSlotLevelUpNetTask faBaoSoulSlotLevelUpNetTask = new FaBaoSoulSlotLevelUpNetTask(_1, _1);
		faBaoSoulSlotLevelUpNetTask.EventOnStop += (Task task) =>
		{
			FaBaoSoulSlotLevelUpNetTask faBaoSoulSlotLevelUpNetTask2 = task as FaBaoSoulSlotLevelUpNetTask;
			if (faBaoSoulSlotLevelUpNetTask2.Result == 0)
			{
				if (m_mainCtrl.NextSoulSlotExtInfo != null)
				{
					StartUpdatePipeLine();
				}
				else
				{
					Stop();
				}
				Singleton<EventManager>.Instance._0024SNb(EventID.FaBao_SlotUnLock, _1, _1);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(faBaoSoulSlotLevelUpNetTask2.Result);
			}
		};
		faBaoSoulSlotLevelUpNetTask.Start();
	}
}
