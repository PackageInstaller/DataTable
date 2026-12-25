using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class CatBlindBoxUITask(string p1) : UITask(p1)
{
	private int m_pinballSlotMachineId;

	private PrizePoolManager m_prizePoolManager;

	private CatBlindBoxMainUIController m_mainCtrl;

	private CatBlindBoxRewardPreviewUIController m_rewardPreviewCtrl;

	private CatBlindBoxRewardRecordUIController m_rewardRecordCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_layerName = "CatBlindBoxMainLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CatBoxPrefab_ABS/CatBoxMainUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CatBlindBoxRewardPreviewLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CatBoxPrefab_ABS/CatDescUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CatBlindBoxRewardRecordLayer",
			m_layerResPath = ConstDefine.m_activityCatDiceRecordUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CatBlindBoxMainLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CatBlindBoxMainUIController"),
			m_ctrlName = "CatBlindBoxMainUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CatBlindBoxRewardPreviewLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CatBlindBoxRewardPreviewUIController"),
			m_ctrlName = "CatBlindBoxRewardPreviewUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CatBlindBoxRewardRecordLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CatBlindBoxRewardRecordUIController"),
			m_ctrlName = "CatBlindBoxRewardRecordUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CatBlindBoxUITask StartUITask(int p1, UIIntent p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(CatBlindBoxUITask).Name);
		uIIntentReturnable.SetParam("pinballSlotMachineId", p1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as CatBlindBoxUITask;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!(CurrentIntent is UIIntentCustom uIIntentCustom))
		{
			Debug.LogError("CurrentIntent is not UIIntentCustom");
			return;
		}
		m_pinballSlotMachineId = uIIntentCustom.GetStructParam<int>("pinballSlotMachineId");
		m_prizePoolManager = new PrizePoolManager(m_pinballSlotMachineId);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, ConfigDataPrizeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPrizeInfo())
		{
			foreach (ItemInfo item2 in item.Value.PrizeItem)
			{
				string itemIcon = UIUtility.GetItemIcon(item2.ItemId, item2.ItemType);
				if (!string.IsNullOrEmpty(itemIcon))
				{
					list.Add(itemIcon);
				}
			}
		}
		return list;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as CatBlindBoxMainUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnClose = OnClose;
			m_mainCtrl.ActionOnDrawCard = OnDraw;
			m_mainCtrl.ActionOnRewardPreview = OnRewardPreviewBtnClick;
			m_mainCtrl.ActionOnRewardRecord = OnRewardRecordBtnClick;
			m_mainCtrl.ActionOnSwitchRewardPool = OnRewardPoolChange;
			m_mainCtrl.ActionOnCostItemClick = OnCostItemClick;
		}
		m_rewardPreviewCtrl = m_uiCtrlArray[1] as CatBlindBoxRewardPreviewUIController;
		if (m_rewardPreviewCtrl != null)
		{
			m_rewardPreviewCtrl.ActionOnRewardPreviewClose = OnRewardPreviewClose;
			m_rewardPreviewCtrl.ActionOnRewardPreviewNavigate = OnRewardPreviewBtnClick;
		}
		m_rewardRecordCtrl = m_uiCtrlArray[2] as CatBlindBoxRewardRecordUIController;
		if (m_rewardRecordCtrl != null)
		{
			m_rewardRecordCtrl.ActionOnRewardRecordClose = OnRewardRecordClose;
		}
	}

	protected override void UpdateView()
	{
		if (m_prizePoolManager.HasValidPool)
		{
			PlayUIProcess(m_mainCtrl.GetShowProcess(m_prizePoolManager, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume));
		}
	}

	protected override void PostUpdateView()
	{
		if (!m_prizePoolManager.HasValidPool)
		{
			Debug.LogError("m_prizePoolManager have no valid pool!");
			Stop();
		}
	}

	private void OnClose()
	{
		m_mainCtrl.Close(() =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnDraw(int p1)
	{
		if (!GameStaticVar.gamePlayer.CanDrawFromPinBallSlotMachine(m_prizePoolManager.PinballSlotMachineId, p1, m_prizePoolManager.CurrentPoolInfo.PoolId, out var p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			return;
		}
		bool nextPoolUnlock = m_prizePoolManager.CurrentPoolInfo.NextPoolUnlock;
		CatBlindBoxDrawPrizeNetTask drawNetTask = new CatBlindBoxDrawPrizeNetTask(m_prizePoolManager.PinballSlotMachineId, m_prizePoolManager.CurrentPoolInfo.PoolId, p1);
		drawNetTask.EventOnStop += (Task task) =>
		{
			if (drawNetTask.Result == 0)
			{
				List<BagItem> splitItemsByDrawHistory = m_prizePoolManager.CurrentPoolInfo.GetSplitItemsByDrawHistory(p1);
				CommonUIStateEffectProcess drawProcess = m_mainCtrl.GetDrawProcess(splitItemsByDrawHistory);
				PlayUIProcess(drawProcess, p2: true, (UIProcess uIProcess, bool flag) =>
				{
					if (flag)
					{
						m_prizePoolManager.UpdateRemainAmount(m_prizePoolManager.CurrentPoolInfo.PoolId);
						ShowRewardUITask.StartUITask(drawNetTask.RewardItems, p2: false, () =>
						{
							if (!nextPoolUnlock && m_prizePoolManager.CurrentPoolInfo.NextPoolUnlock)
							{
								TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CatBoxPrizePoolUnlock);
							}
							PlayUIProcess(m_mainCtrl.GetShowProcess(m_prizePoolManager, p2: false));
						});
					}
				});
			}
			else
			{
				TipWindowUITask.ShowTipWindow(drawNetTask.Result, TipWindowUITask.TipType.Normal);
			}
		};
		drawNetTask.Start();
	}

	private void OnRewardPreviewBtnClick(int p1, NavigateType p2)
	{
		PrizePoolInfo navigatePoolInfo = m_prizePoolManager.GetNavigatePoolInfo(p1, p2);
		if (navigatePoolInfo == null)
		{
			return;
		}
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			if (SceneManager.Instance.PushLayer(m_layerArray[1]))
			{
				m_rewardPreviewCtrl.Show(navigatePoolInfo);
			}
		}
		else
		{
			m_rewardPreviewCtrl.Switch(navigatePoolInfo);
		}
	}

	private void OnRewardPreviewClose()
	{
		m_rewardPreviewCtrl.Close(() =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[1]);
		});
	}

	private void OnRewardRecordBtnClick(int p1, NavigateType p2)
	{
		PrizePoolInfo navigatePoolInfo = m_prizePoolManager.GetNavigatePoolInfo(p1, p2);
		if (navigatePoolInfo == null)
		{
			return;
		}
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			if (SceneManager.Instance.PushLayer(m_layerArray[2]))
			{
				m_rewardRecordCtrl.Show(navigatePoolInfo);
			}
		}
		else
		{
			m_rewardRecordCtrl.Switch(navigatePoolInfo);
		}
	}

	private void OnRewardRecordClose()
	{
		m_rewardRecordCtrl.Close(() =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[2]);
		});
	}

	private void OnRewardPoolChange(int p1)
	{
		if (m_prizePoolManager.ChangeCurrentPrizePool(p1))
		{
			PlayUIProcess(m_mainCtrl.GetSwitchProcess(m_prizePoolManager));
			return;
		}
		Debug.LogError("Can not switch to pool:", p1);
	}

	private void OnCostItemClick(int p1)
	{
		ItemGetApproachUITask.StartUITask(ItemType.ItemType_Item, p1, CurrentIntent, -1, Pause);
	}
}
