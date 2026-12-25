using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class AdventureEventSweepUITask(string p1) : UITask(typeof(AdventureEventSweepUITask).Name)
{
	private List<RandomEvent> m_randownEventList = new List<RandomEvent>();

	private List<AdventureEventSweepItemUIController> m_selectedRandomEventList = new List<AdventureEventSweepItemUIController>();

	private AdventureEventSweepUIController m_mainCtrl;

	private AdventureEventSweepResultUIController m_resultCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "AdventureEventSweepUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/WorldEventMissionSweepUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "AdventureEventSweepResultUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/WorldEventSweepResultUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "AdventureEventSweepUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.AdventureEventSweepUIController"),
			m_ctrlName = "AdventureEventSweepUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "AdventureEventSweepResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.AdventureEventSweepResultUIController"),
			m_ctrlName = "AdventureEventSweepResultUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static AdventureEventSweepUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(AdventureEventSweepUITask).Name);
		AdventureEventSweepUITask obj = UIManager.Instance.StartUITask(p2, p2: true) as AdventureEventSweepUITask;
		if (obj == null)
		{
			Debug.LogError("start AdventureEventSweepUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			AdventureEventSweepUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnSweepEventClick = (Action<AdventureEventSweepItemUIController>)Delegate.Remove(mainCtrl.EventOnSweepEventClick, new Action<AdventureEventSweepItemUIController>(OnEventItemClicked));
			m_mainCtrl.CleanComponent();
		}
		if (m_resultCtrl != null)
		{
			m_resultCtrl.CleanComponent();
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as AdventureEventSweepUIController;
			m_resultCtrl = m_uiCtrlArray[1] as AdventureEventSweepResultUIController;
		}
		if (m_mainCtrl != null)
		{
			AdventureEventSweepUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnSweepEventClick = (Action<AdventureEventSweepItemUIController>)Delegate.Combine(mainCtrl.EventOnSweepEventClick, new Action<AdventureEventSweepItemUIController>(OnEventItemClicked));
			m_mainCtrl.SetButtonClickListener("m_infoImage", OnDescButtonClicked);
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnCloseButtonClicked);
			m_mainCtrl.SetButtonClickListener("m_cancellButton", OnCloseButtonClicked);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnComfirmButtonClicked);
		}
		if (m_resultCtrl != null)
		{
			m_resultCtrl.SetButtonClickListener("m_blackBGButton", OnRewardCompletedButtonClicked);
			m_resultCtrl.SetButtonClickListener("m_againButton", OnRewardCompletedButtonClicked);
			m_resultCtrl.SetButtonClickListener("m_infoImage", OnDescButtonClicked);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_randownEventList.Clear();
		m_randownEventList = AdventureEventSweepUtils.GetSweepList();
		m_randownEventList.Sort((RandomEvent p1, RandomEvent p2) => (int)(p1.ExpiredTime - p2.ExpiredTime));
		m_selectedRandomEventList.Clear();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (m_randownEventList == null || m_randownEventList.Count <= 0)
			{
				StopUITask();
			}
			else
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			}
		}
		m_selectedRandomEventList = m_mainCtrl.UpdateEvents(m_randownEventList);
		m_mainCtrl.UpdateEnegryCount(UpdateEnegryCount());
		m_mainCtrl.UpdateButtons(m_selectedRandomEventList.Count > 0);
		if (m_randownEventList == null || m_randownEventList.Count <= 0)
		{
			OnCloseButtonClicked(null);
		}
	}

	private void OnCloseButtonClicked(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			StopUITask();
		});
	}

	private void StopUITask()
	{
		Pause();
		ReturnPrevUITask();
	}

	private void OnDescButtonClicked(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SweepFortuitousWayPoint);
	}

	private void OnEventItemClicked(AdventureEventSweepItemUIController p1)
	{
		if (p1 != null)
		{
			if (m_selectedRandomEventList.Contains(p1))
			{
				p1.SetSelected(p1: false);
				m_selectedRandomEventList.Remove(p1);
			}
			else
			{
				p1.SetSelected(p1: true);
				m_selectedRandomEventList.Add(p1);
			}
			m_mainCtrl.UpdateEnegryCount(UpdateEnegryCount());
			m_mainCtrl.UpdateButtons(m_selectedRandomEventList.Count > 0);
		}
	}

	private void OnComfirmButtonClicked(UIControllerBase p1)
	{
		if (m_selectedRandomEventList == null || m_selectedRandomEventList.Count <= 0)
		{
			return;
		}
		int p2 = 0;
		Dictionary<int, int> param = AdventureEventSweepUtils.GetSweepAdventureNetParam(m_selectedRandomEventList);
		if (GameStaticVar.gamePlayer._0024oXD(param, out p2))
		{
			string text = AdventureEventSweepUtils.CheckAdventureWayPointEventBagFull(m_selectedRandomEventList);
			if (text != string.Empty)
			{
				MessageBox.Show(text, () =>
				{
					NiLunZhiHuangIsFull(param);
				}, null, MessageBoxType.Normal, p5: true);
			}
			else
			{
				NiLunZhiHuangIsFull(param);
			}
		}
		else if (p2 == 2005)
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			BuyEnergyUITask.StartUITask();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			StartUpdatePipeLine();
		}
	}

	private void NiLunZhiHuangIsFull(Dictionary<int, int> p1)
	{
		if (AdventureEventSweepUtils.IsNiLunZhiHuangFull())
		{
			bool flag = false;
			foreach (AdventureEventSweepItemUIController selectedRandomEvent in m_selectedRandomEventList)
			{
				if (AdventureEventSweepUtils.isShiLunZhiYuTask(selectedRandomEvent.Config))
				{
					MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_AdventureEventSweepItemFull), () =>
					{
						SendNetTask(p1);
					}, null, MessageBoxType.Normal, p5: true);
					flag = true;
					break;
				}
			}
			if (flag)
			{
				return;
			}
		}
		SendNetTask(p1);
	}

	private void SendNetTask(Dictionary<int, int> p1)
	{
		AdventureEventSweepNetTask adventureEventSweepNetTask = new AdventureEventSweepNetTask(p1);
		int preLevel = GameStaticVar.gamePlayer._0024wjD();
		int preExp = GameStaticVar.gamePlayer._0024xjD();
		adventureEventSweepNetTask.EventOnStop += (Task task) =>
		{
			AdventureEventSweepNetTask adventureEventSweepNetTask2 = task as AdventureEventSweepNetTask;
			if (adventureEventSweepNetTask2 != null && adventureEventSweepNetTask2.Result == 0)
			{
				int p2 = GameStaticVar.gamePlayer._0024wjD();
				int p3 = GameStaticVar.gamePlayer._0024xjD();
				OnGetReward(adventureEventSweepNetTask2.Rewards, preLevel, preExp, p2, p3);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(adventureEventSweepNetTask2.Result);
			}
		};
		adventureEventSweepNetTask.Start();
	}

	private void OnGetReward(List<BagItem> p1, int p2, int p3, int p4, int p5)
	{
		p1?.Sort(SortBagItems);
		m_resultCtrl.UpdateRewards(p1, p2, p3, p4, p5);
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		PlayUIProcess(m_resultCtrl.GetShowOrCloseUIProcess(p1: true), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			m_resultCtrl.UpdateLevelExp(p2, p3, p4, p5);
		});
	}

	private void OnRewardCompletedButtonClicked(UIControllerBase p1)
	{
		PlayUIProcess(m_resultCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (m_layerArray[1].State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(m_layerArray[1]);
			}
			OnCloseButtonClicked(null);
			if (WorldMapTask.IsActive && GameStaticVar.gamePlayer._0024QED().Count > 0)
			{
				WorldMapUITask.Instance.ShowAdventureEvtList();
			}
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
	}

	private int SortBagItems(BagItem p1, BagItem p2)
	{
		Rarity itemRarity = UIUtility.GetItemRarity(p1.m_itemId, p1.m_type);
		Rarity itemRarity2 = UIUtility.GetItemRarity(p2.m_itemId, p2.m_type);
		int num = ((p1.ItemConfig != null) ? p1.ItemConfig.RewardSortIndex : 0);
		int num2 = ((p2.ItemConfig != null) ? p2.ItemConfig.RewardSortIndex : 0);
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		IRewardItem rewardItem = p1 as IRewardItem;
		IRewardItem rewardItem2 = p2 as IRewardItem;
		if (rewardItem != null && rewardItem.RwdState == RewardItemWithTagUIController.ERewardState.ExtraReward)
		{
			num4 = (int)rewardItem.RwdState;
		}
		if (rewardItem2 != null && rewardItem2.RwdState == RewardItemWithTagUIController.ERewardState.ExtraReward)
		{
			num5 = (int)rewardItem2.RwdState;
		}
		int num6 = num2 - num;
		int num7 = itemRarity2 - itemRarity;
		int result = p1.m_itemId - p2.m_itemId;
		num3 = num4 - num5;
		int num8 = 0;
		if (num3 != 0)
		{
			return num3;
		}
		if (num6 != 0)
		{
			return num6;
		}
		if (num7 != 0)
		{
			return num7;
		}
		return result;
	}

	private int UpdateEnegryCount()
	{
		int num = 0;
		foreach (AdventureEventSweepItemUIController selectedRandomEvent in m_selectedRandomEventList)
		{
			num += selectedRandomEvent.Config.EnergySuccess;
		}
		return num;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
