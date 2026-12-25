using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class StarCrystalBoxItemTipUITask(string p1) : UITask(typeof(StarCrystalBoxItemTipUITask).Name)
{
	private StarCrystalBoxItemTipUIController m_mainCtrl;

	private readonly LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "StarCrystalBoxItemTipUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GodWeaponPrefab_ABS/GodWeaponItemDetailPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_controllers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "StarCrystalBoxItemTipUILayer",
			m_attachPath = "./",
			m_ctrlName = "StarCrystalBoxItemTipUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.StarCrystalBoxItemTipUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	public static void StartUITask(int p1, UIIntent p2 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(StarCrystalBoxItemTipUITask).Name);
		uIIntentReturnable.SetParam("itemid", p1);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as StarCrystalBoxItemTipUIController;
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_useBtn", OnUseBtnClick);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateProcess(p1: true));
		}
		m_mainCtrl.UpdateView((m_currIntent as UIIntentCustom).GetStructParam<int>("itemid"));
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				ReturnPrevUITask();
				Stop();
			}
		});
	}

	private void OnUseBtnClick(UIControllerBase p1)
	{
		int structParam = (m_currIntent as UIIntentCustom).GetStructParam<int>("itemid");
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(structParam);
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || configDataItemInfo == null)
		{
			return;
		}
		BagItem bagItem = projectUPlayerContext.GamePlayer._0024liD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
		if (bagItem == null)
		{
			return;
		}
		if (configDataItemInfo.FunType == ItemFunType.ItemFunType_SelfTreasureBox)
		{
			if (bagItem.m_count > 1)
			{
				CommonSelectItemCountUITask.StartUITask(bagItem.m_count, (int p2) =>
				{
					BagGiftUITask.StartUITask(bagItem, null, BagGiftUITask.ItemUseType.Bag, null, 0, p2, 0, OnBagGiftTaskPause);
				});
			}
			else
			{
				BagGiftUITask.StartUITask(bagItem, null, BagGiftUITask.ItemUseType.Bag, null, 0, 1, 0, OnBagGiftTaskPause);
			}
		}
		else if (bagItem.m_count > 1)
		{
			CommonSelectItemCountUITask.StartUITask(bagItem.m_count, (int p2) =>
			{
				UseBoxItem(bagItem.m_itemId, p2);
			});
		}
		else
		{
			UseBoxItem(bagItem.m_itemId, 1);
		}
	}

	private void UseBoxItem(int p1, int p2)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		ItemUseNetTask netTask = new ItemUseNetTask(configDataItemInfo.ID, configDataItemInfo.ItemType, p2);
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_ItemLock, p1))
		{
			return;
		}
		netTask.EventOnStop += (Task task) =>
		{
			if (!netTask.IsNetworkError && netTask.Result == 0)
			{
				OnCloseBtnClick(null);
				if (netTask.Items != null && netTask.Items.Count > 0)
				{
					ShowRewardUITask.StartUITask(netTask.Items);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(netTask.Result);
			}
		};
		netTask.Start();
	}

	private void OnBagGiftTaskPause()
	{
		OnCloseBtnClick(null);
	}
}
