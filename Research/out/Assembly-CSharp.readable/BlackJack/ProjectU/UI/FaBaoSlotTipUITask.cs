using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FaBaoSlotTipUITask(string p1) : UITask(typeof(FaBaoSlotTipUITask).Name)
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
			FaBaoSoulType p;
			return m_faBaoActor._0024UOC(m_soulSlotId, out p);
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FaBaoSlotTipUITask StartUITask(int p1, FaBaoActor p2, GameObject p3, UIIntent p4)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p4, typeof(FaBaoSlotTipUITask).Name);
		uIIntentReturnable.SetParam("SlotId", p1);
		uIIntentReturnable.SetParam("FaBaoActor", p2);
		uIIntentReturnable.SetParam("ObjPos", p3);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as FaBaoSlotTipUITask;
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
			m_mainCtrl = m_uiCtrlArray[0] as FaBaoSlotTipUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBG", OnCloseCb);
			m_mainCtrl.SetButtonClickListener("m_buttonImage", OnUnderBtnCb);
			m_mainCtrl.SetButtonClickListener("m_unLockBtn", OnUnderBtnCb);
			m_mainCtrl.EventWeaponShowMat += MainCtrl_OnPathCb;
			Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventWeaponShowMat -= MainCtrl_OnPathCb;
			Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true), p2: true, (UIProcess p1, bool p2) =>
			{
				m_mainCtrl.ResetScrollRect();
			});
			m_mainCtrl.RefreshPos(m_objForPos, 1);
		}
		m_mainCtrl.ResetScrollRect();
		m_mainCtrl.UpdatePanel(m_soulSlotId, m_faBaoActor);
	}

	private void OnCloseCb(UIControllerBase p1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void OnUnderBtnCb(UIControllerBase p1)
	{
		switch (m_mainCtrl.CurUIState)
		{
		case FaBaoSlotTipUIController.UIState.UnLock:
			StartUnlockNetTask(m_faBaoActor._0024qOC(), m_soulSlotId);
			break;
		case FaBaoSlotTipUIController.UIState.LevelUp:
			StartLevelUpNetTask(m_faBaoActor._0024qOC(), m_soulSlotId);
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

	private void MainCtrl_OnPathCb(ItemType p1, int p2, int p3)
	{
		UIIntent p4 = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
		ItemGetApproachUITask.StartUITask(p1, p2, p4, p3, OnPathGotoCb);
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

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_faBaoActor = uIIntentCustom.GetClassParam<FaBaoActor>("FaBaoActor");
			m_soulSlotId = uIIntentCustom.GetStructParam<int>("SlotId");
			m_objForPos = uIIntentCustom.GetClassParam<GameObject>("ObjPos");
		}
	}

	private void StartUnlockNetTask(int p1, int p2)
	{
		int p3 = 0;
		bool flag = m_playerContext.GamePlayer._0024ATD(p1, p2, out p3);
		if (p3 == 13013)
		{
			ShowLackItem();
			return;
		}
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
			return;
		}
		FaBaoSoulSlotUnlockNetTask faBaoSoulSlotUnlockNetTask = new FaBaoSoulSlotUnlockNetTask(p1, p2);
		faBaoSoulSlotUnlockNetTask.EventOnStop += (Task task) =>
		{
			FaBaoSoulSlotUnlockNetTask faBaoSoulSlotUnlockNetTask2 = task as FaBaoSoulSlotUnlockNetTask;
			if (faBaoSoulSlotUnlockNetTask2.Result == 0)
			{
				StartUpdatePipeLine();
				Singleton<EventManager>.Instance._0024cOb(EventID.FaBao_SlotUnLock, p1, p2);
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
			if (m_playerContext.GamePlayer._0024tud(unlockNeedItem.ItemType, unlockNeedItem.ItemId) < unlockNeedItem.Count)
			{
				MainCtrl_OnPathCb(unlockNeedItem.ItemType, unlockNeedItem.ItemId, unlockNeedItem.Count);
				return true;
			}
		}
		return false;
	}

	private void StartLevelUpNetTask(int p1, int p2)
	{
		int p3 = 0;
		bool flag = m_playerContext.GamePlayer._0024bTD(p1, p2, out p3);
		if (p3 == 13013)
		{
			ShowLackItem();
			return;
		}
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
			return;
		}
		FaBaoSoulSlotLevelUpNetTask faBaoSoulSlotLevelUpNetTask = new FaBaoSoulSlotLevelUpNetTask(p1, p2);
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
				Singleton<EventManager>.Instance._0024cOb(EventID.FaBao_SlotUnLock, p1, p2);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(faBaoSoulSlotLevelUpNetTask2.Result);
			}
		};
		faBaoSoulSlotLevelUpNetTask.Start();
	}
}
