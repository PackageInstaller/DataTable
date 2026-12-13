using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FaBaoSoulChangeUITask(string _1) : UITask(typeof(FaBaoSoulChangeUITask).Name)
{
	private FaBaoSoulChangeUIController m_mainCtrl;

	private List<FaBaoLinbaoHandBookInfo> m_bagItems = new List<FaBaoLinbaoHandBookInfo>();

	private FaBaoActor m_faBaoActor;

	private FaBaoSoulSlotInfo m_soulSlotInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FaBaoSoulChangeUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MagicWeaponChangeContractPrefab.Prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FaBaoSoulChangeUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaBaoSoulChangeUIController"),
			m_ctrlName = "FaBaoSoulChangeUIController"
		}
	};

	private ConfigDataFaBaoSoulSlotInfo SoulInfo => ConfigDataLoader.Instance.GetConfigDataFaBaoSoulSlotInfo(m_soulSlotInfo.SlotId);

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FaBaoSoulChangeUITask StartUITask(FaBaoSoulSlotInfo _1, FaBaoActor _1, UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FaBaoSoulChangeUITask).Name);
		uIIntentReturnable.SetParam("FaBaoSoulSlotInfo", _1);
		uIIntentReturnable.SetParam("FaBaoActor", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as FaBaoSoulChangeUITask;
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
		_ = m_mainCtrl != null;
		base.OnStop();
	}

	protected override void OnPause()
	{
		m_mainCtrl.CleanCache();
		base.OnPause();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FaBaoSoulChangeUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseCb);
			m_mainCtrl.SetButtonClickListener("m_changeButton", OnSureCb);
			m_mainCtrl.SetButtonClickListener("m_takeOffButton", OnUnEquipCb);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_bagItems.Clear();
		List<FaBaoLinbaoHandBookInfo> list = GameStaticVar.gamePlayer._0024LnD().ToList();
		if (list.Count <= 0)
		{
			return;
		}
		foreach (FaBaoLinbaoHandBookInfo item in list)
		{
			if (item.LinbaoId != m_soulSlotInfo.LinbaoId)
			{
				ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(item.LinbaoId);
				if (SoulInfo.LinboExtInfo.LinbaoType.Count == 0 || SoulInfo.LinboExtInfo.LinbaoType.Contains(configDataFaBaoLinbaoInfo.LinbaoType))
				{
					m_bagItems.Add(item);
				}
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.UpdatePanel(m_bagItems, m_faBaoActor, m_soulSlotInfo);
	}

	private void OnCloseCb(UIControllerBase _1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void OnSureCb(UIControllerBase _1)
	{
		AddOrChgLinBao();
		Pause();
	}

	protected void OnUnEquipCb(UIControllerBase _1)
	{
		StartSoulSlotLinbaoEquipNetTask(m_faBaoActor._0024vjC(), m_soulSlotInfo.SlotId, 0, () =>
		{
			Stop();
			Singleton<EventManager>.Instance._0024SNb(EventID.FaBao_SlotLinBaoChg, m_faBaoActor._0024vjC(), m_soulSlotInfo.SlotId);
		});
	}

	private void AddOrChgLinBao()
	{
		if (m_mainCtrl.m_curBagItem == null)
		{
			return;
		}
		int linbaoId = m_mainCtrl.m_curBagItem.LinbaoId;
		int linBaoBookId = m_mainCtrl.m_curBagItem.LinbaoHandBookId;
		int slotId = m_soulSlotInfo.SlotId;
		if (m_mainCtrl.m_curBagItem.FaBaoId != 0)
		{
			IFaBaoActor faBaoActor = m_playerContext.GamePlayer._0024GnD(m_mainCtrl.m_curBagItem.FaBaoId);
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = null;
			foreach (int soulSlot in faBaoActor._0024AKd().SoulSlots)
			{
				FaBaoSoulSlotInfo faBaoSoulSlotInfo2 = faBaoActor._0024ZjC(soulSlot, out var _);
				if (faBaoSoulSlotInfo2.LinbaoId == linbaoId)
				{
					faBaoSoulSlotInfo = faBaoSoulSlotInfo2;
					break;
				}
			}
			StartSoulSlotLinbaoEquipNetTask(faBaoActor._0024vjC(), faBaoSoulSlotInfo.SlotId, 0, () =>
			{
				StartSoulSlotLinbaoEquipNetTask(m_faBaoActor._0024vjC(), slotId, linBaoBookId, () =>
				{
					Stop();
					Singleton<EventManager>.Instance._0024SNb(EventID.FaBao_SlotLinBaoChg, m_faBaoActor._0024vjC(), m_soulSlotInfo.SlotId);
				});
			});
		}
		else
		{
			StartSoulSlotLinbaoEquipNetTask(m_faBaoActor._0024vjC(), m_soulSlotInfo.SlotId, linBaoBookId, () =>
			{
				Stop();
				Singleton<EventManager>.Instance._0024SNb(EventID.FaBao_SlotLinBaoChg, m_faBaoActor._0024vjC(), m_soulSlotInfo.SlotId);
			});
		}
	}

	protected void StartSoulSlotLinbaoEquipNetTask(int _1, int _1, int _1, Action _1)
	{
		FaBaoSoulSlotLinbaoEquipNetTask faBaoSoulSlotLinbaoEquipNetTask = new FaBaoSoulSlotLinbaoEquipNetTask(_1, _1, _1);
		faBaoSoulSlotLinbaoEquipNetTask.EventOnStop += (Task task) =>
		{
			FaBaoSoulSlotLinbaoEquipNetTask faBaoSoulSlotLinbaoEquipNetTask2 = task as FaBaoSoulSlotLinbaoEquipNetTask;
			if (faBaoSoulSlotLinbaoEquipNetTask2.Result == 0)
			{
				_ = _1;
				_1();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(faBaoSoulSlotLinbaoEquipNetTask2.Result);
			}
		};
		faBaoSoulSlotLinbaoEquipNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_faBaoActor = uIIntentCustom.GetClassParam<FaBaoActor>("FaBaoActor");
			m_soulSlotInfo = uIIntentCustom.GetClassParam<FaBaoSoulSlotInfo>("FaBaoSoulSlotInfo");
		}
	}
}
