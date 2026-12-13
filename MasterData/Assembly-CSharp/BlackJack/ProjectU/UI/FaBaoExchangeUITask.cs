using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FaBaoExchangeUITask(string _1) : UITask(typeof(FaBaoExchangeUITask).Name)
{
	private FaBaoExchangeUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = " FaBaoExchangeUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MagicWeaponUIPrefabPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = " FaBaoExchangeUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaBaoExchangeUIController"),
			m_ctrlName = "FaBaoExchangeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FaBaoExchangeUITask).Name);
		_ = UIManager.Instance.StartUITask(uIIntentReturnable) is FaBaoExchangeUITask;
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
			m_mainCtrl = m_uiCtrlArray[0] as FaBaoExchangeUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_cancelButton", OnCancelClick);
			m_mainCtrl.SetButtonClickListener("m_useButton", OnConfirmButtonClick);
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnCancelClick);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.UpdatePanel();
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		GameObjectPool<FaBaoExchangeItemUICtrl> itemLst = m_mainCtrl.m_itemLst;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (FaBaoExchangeItemUICtrl item in itemLst.GetList())
		{
			if (item.m_count > 0 && item.gameObject.activeSelf)
			{
				dictionary.Add(item.m_itemConf.ID, item.m_count);
			}
		}
		if (dictionary.Count == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_FaBaoExchangeTip);
		}
		else
		{
			StartUnlockNetTask(dictionary);
		}
	}

	protected void OnCancelClick(UIControllerBase _1)
	{
		Stop();
	}

	private void StartUnlockNetTask(Dictionary<int, int> _1)
	{
		FaBaoExchangeNetTask faBaoExchangeNetTask = new FaBaoExchangeNetTask(_1);
		faBaoExchangeNetTask.EventOnStop += (Task task) =>
		{
			FaBaoExchangeNetTask faBaoExchangeNetTask2 = task as FaBaoExchangeNetTask;
			if (faBaoExchangeNetTask2.Result == 0)
			{
				Dictionary<int, int> faBaoDic = faBaoExchangeNetTask2.m_faBaoDic;
				int num = 0;
				foreach (KeyValuePair<int, int> item2 in faBaoDic)
				{
					ConfigDataFaBaoLinbaoFragmentExchangeInfo configDataFaBaoLinbaoFragmentExchangeInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoFragmentExchangeInfo(item2.Key);
					num += configDataFaBaoLinbaoFragmentExchangeInfo.ExchangeNum * item2.Value;
				}
				int num2 = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_FaBaoLinbaoMaterialId);
				BagItem item = new BagItem(ItemType.ItemType_Material, num2, num);
				ShowRewardUITask.StartUITask(new List<BagItem> { item });
				Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
				Stop();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(faBaoExchangeNetTask2.Result);
			}
		};
		faBaoExchangeNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}
}
