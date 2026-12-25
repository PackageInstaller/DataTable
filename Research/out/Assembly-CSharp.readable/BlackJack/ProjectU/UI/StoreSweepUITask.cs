using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class StoreSweepUITask(string p1) : UITask("StoreSweepUITask")
{
	public enum SweepType
	{
		Store,
		SpiritLight
	}

	private ConfigDataStoreSweepInfo m_sweepCfg;

	private const string m_storeIdParamKey = "0";

	private const string m_sweepIdParamKey = "1";

	private const string m_sweepTypeParamKey = "2";

	private const string m_sweepActionParamKey = "3";

	private int m_storeId;

	private int m_sweepId;

	private SweepType m_sweepType;

	private Action m_onSweepAction;

	private StoreSweepUIController m_sweepUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "StoreSweepUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/StorePrefab_ABS/DreamStoreSweepUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "StoreSweepUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.StoreSweepUIController"),
			m_ctrlName = "StoreSweepUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static StoreSweepUITask StartUITask(UIIntent p1, int p2, int p3 = 0, SweepType p4 = SweepType.Store, Action p5 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, "StoreSweepUITask");
		uIIntentReturnable.SetParam("0", p2);
		uIIntentReturnable.SetParam("1", p3);
		uIIntentReturnable.SetParam("2", p4);
		uIIntentReturnable.SetParam("3", p5);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is StoreSweepUITask result))
		{
			Debug.LogError("start StoreSweepUITask error! ");
			return null;
		}
		return result;
	}

	protected void ExtractParams(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_storeId = uIIntentCustom.GetStructParam<int>("0");
			m_sweepId = uIIntentCustom.GetStructParam<int>("1");
			m_sweepType = uIIntentCustom.GetStructParam<SweepType>("2");
			m_onSweepAction = uIIntentCustom.GetClassParam<Action>("3");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ExtractParams(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		ExtractParams(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		switch (m_sweepType)
		{
		case SweepType.Store:
		{
			ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(m_storeId);
			m_sweepCfg = ConfigDataLoader.Instance.GetConfigDataStoreSweepInfo(configDataStoreInfo.SweepId);
			break;
		}
		case SweepType.SpiritLight:
			m_sweepCfg = ConfigDataLoader.Instance.GetConfigDataStoreSweepInfo(m_sweepId);
			break;
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_sweepUICtrl = m_uiCtrlArray[0] as StoreSweepUIController;
		if (m_sweepUICtrl != null)
		{
			m_sweepUICtrl.ActionOnCloseBtnClick = OnCloseBtnClick;
			m_sweepUICtrl.ActionSweepBtnClick = OnSweepBtnClick;
		}
	}

	protected override void UpdateView()
	{
		m_sweepUICtrl.ShowUI(m_sweepCfg);
	}

	private void OnCloseBtnClick()
	{
		m_sweepUICtrl.CloseUI(Pause);
	}

	private void OnSweepBtnClick(int p1)
	{
		if (m_sweepType == SweepType.SpiritLight)
		{
			onSweepSpiritLightClick();
			return;
		}
		if (!GameStaticVar.gamePlayer._0024VtD(m_storeId, out var p2))
		{
			if (p2 == 2005)
			{
				BuyEnergyUITask.StartUITask();
			}
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			return;
		}
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		StoreSweepNetTask storeSweepNetTask = new StoreSweepNetTask(m_storeId);
		storeSweepNetTask.EventOnStop += (Task task) =>
		{
			if (task is StoreSweepNetTask p3)
			{
				collection.CollectFromTaskAfterReceive(p3);
				SweepResultUITask.StartTaskStoreSweep(m_storeId, collection, null, (bool flag) =>
				{
					Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
					if (State == TaskState.Running)
					{
						Stop();
					}
				});
			}
		};
		storeSweepNetTask.Start();
	}

	private void onSweepSpiritLightClick()
	{
		if (m_onSweepAction != null)
		{
			m_onSweepAction();
			Pause();
		}
	}
}
