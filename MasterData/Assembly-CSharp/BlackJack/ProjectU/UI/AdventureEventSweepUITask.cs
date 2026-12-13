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

public class AdventureEventSweepUITask(string _1) : UITask(typeof(AdventureEventSweepUITask).Name)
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

	public static AdventureEventSweepUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(AdventureEventSweepUITask).Name);
		AdventureEventSweepUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as AdventureEventSweepUITask;
		if (obj == null)
		{
			Debug.LogError("start AdventureEventSweepUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
		m_randownEventList.Sort((RandomEvent randomEvent, RandomEvent randomEvent2) => (int)(randomEvent.ExpiredTime - randomEvent2.ExpiredTime));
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
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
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

	private void OnCloseButtonClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			StopUITask();
		});
	}

	private void StopUITask()
	{
		Pause();
		ReturnPrevUITask();
	}

	private void OnDescButtonClicked(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SweepFortuitousWayPoint);
	}

	private void OnEventItemClicked(AdventureEventSweepItemUIController _1)
	{
		if (_1 != null)
		{
			if (m_selectedRandomEventList.Contains(_1))
			{
				_1.SetSelected(_1: false);
				m_selectedRandomEventList.Remove(_1);
			}
			else
			{
				_1.SetSelected(_1: true);
				m_selectedRandomEventList.Add(_1);
			}
			m_mainCtrl.UpdateEnegryCount(UpdateEnegryCount());
			m_mainCtrl.UpdateButtons(m_selectedRandomEventList.Count > 0);
		}
	}

	private void OnComfirmButtonClicked(UIControllerBase _1)
	{
		if (m_selectedRandomEventList == null || m_selectedRandomEventList.Count <= 0)
		{
			return;
		}
		int _2 = 0;
		Dictionary<int, int> param = AdventureEventSweepUtils.GetSweepAdventureNetParam(m_selectedRandomEventList);
		if (GameStaticVar.gamePlayer._0024mWD(param, out _2))
		{
			string text = AdventureEventSweepUtils.CheckAdventureWayPointEventBagFull(m_selectedRandomEventList);
			if (text != string.Empty)
			{
				MessageBox.Show(text, () =>
				{
					NiLunZhiHuangIsFull(param);
				}, null, MessageBoxType.Normal, _1: true);
			}
			else
			{
				NiLunZhiHuangIsFull(param);
			}
		}
		else if (_2 == 2005)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			BuyEnergyUITask.StartUITask();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			StartUpdatePipeLine();
		}
	}

	private void NiLunZhiHuangIsFull(Dictionary<int, int> _1)
	{
		if (AdventureEventSweepUtils.IsNiLunZhiHuangFull())
		{
			bool flag = false;
			foreach (AdventureEventSweepItemUIController selectedRandomEvent in m_selectedRandomEventList)
			{
				if (AdventureEventSweepUtils.isShiLunZhiYuTask(selectedRandomEvent.Config))
				{
					MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_AdventureEventSweepItemFull), () =>
					{
						SendNetTask(_1);
					}, null, MessageBoxType.Normal, _1: true);
					flag = true;
					break;
				}
			}
			if (flag)
			{
				return;
			}
		}
		SendNetTask(_1);
	}

	private void SendNetTask(Dictionary<int, int> _1)
	{
		AdventureEventSweepNetTask adventureEventSweepNetTask = new AdventureEventSweepNetTask(_1);
		int preLevel = GameStaticVar.gamePlayer._0024uiD();
		int preExp = GameStaticVar.gamePlayer._0024viD();
		adventureEventSweepNetTask.EventOnStop += (Task task) =>
		{
			AdventureEventSweepNetTask adventureEventSweepNetTask2 = task as AdventureEventSweepNetTask;
			if (adventureEventSweepNetTask2 != null && adventureEventSweepNetTask2.Result == 0)
			{
				int num = GameStaticVar.gamePlayer._0024uiD();
				int num2 = GameStaticVar.gamePlayer._0024viD();
				OnGetReward(adventureEventSweepNetTask2.Rewards, preLevel, preExp, num, num2);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(adventureEventSweepNetTask2.Result);
			}
		};
		adventureEventSweepNetTask.Start();
	}

	private void OnGetReward(List<BagItem> _1, int _1, int _1, int _1, int _1)
	{
		_1?.Sort(SortBagItems);
		m_resultCtrl.UpdateRewards(_1, _1, _1, _1, _1);
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		PlayUIProcess(m_resultCtrl.GetShowOrCloseUIProcess(_1: true), _1: true, delegate
		{
			m_resultCtrl.UpdateLevelExp(_1, _1, _1, _1);
		});
	}

	private void OnRewardCompletedButtonClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_resultCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			if (m_layerArray[1].State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(m_layerArray[1]);
			}
			OnCloseButtonClicked(null);
			if (WorldMapTask.IsActive && GameStaticVar.gamePlayer._0024ODD().Count > 0)
			{
				WorldMapUITask.Instance.ShowAdventureEvtList();
			}
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
	}

	private int SortBagItems(BagItem _1, BagItem _1)
	{
		Rarity itemRarity = UIUtility.GetItemRarity(_1.m_itemId, _1.m_type);
		Rarity itemRarity2 = UIUtility.GetItemRarity(_1.m_itemId, _1.m_type);
		int num = ((_1.ItemConfig != null) ? _1.ItemConfig.RewardSortIndex : 0);
		int num2 = ((_1.ItemConfig != null) ? _1.ItemConfig.RewardSortIndex : 0);
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		IRewardItem rewardItem = _1 as IRewardItem;
		IRewardItem rewardItem2 = _1 as IRewardItem;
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
		int result = _1.m_itemId - _1.m_itemId;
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
