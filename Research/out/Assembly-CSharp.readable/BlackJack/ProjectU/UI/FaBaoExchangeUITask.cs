using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FaBaoExchangeUITask(string p1) : UITask(typeof(FaBaoExchangeUITask).Name)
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

	public static void StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(FaBaoExchangeUITask).Name);
		_ = UIManager.Instance.StartUITask(p2) is FaBaoExchangeUITask;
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.UpdatePanel();
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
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

	protected void OnCancelClick(UIControllerBase p1)
	{
		Stop();
	}

	private void StartUnlockNetTask(Dictionary<int, int> p1)
	{
		FaBaoExchangeNetTask faBaoExchangeNetTask = new FaBaoExchangeNetTask(p1);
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
				int p2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_FaBaoLinbaoMaterialId);
				BagItem item = new BagItem(ItemType.ItemType_Material, p2, num);
				ShowRewardUITask.StartUITask(new List<BagItem> { item });
				Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
				Stop();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(faBaoExchangeNetTask2.Result);
			}
		};
		faBaoExchangeNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}
}
