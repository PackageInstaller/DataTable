using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HuanShouPrayAddTimeUITask(string _1) : UITask(typeof(HuanShouPrayAddTimeUITask).Name)
{
	private const string ParamKey_EventOnChallengeCountAdd = "EventOnChallengeCountAdd";

	private const string ParamKey_ItemFuncType = "ItemFuncType";

	private HuanShouPrayAddTimeUIController m_mainCtrl;

	private ItemFunType m_itemFunType;

	private ConfigDataItemInfo m_itemInfo;

	private int m_itemCount;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanShouPrayAddTimeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouAddTimePanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouPrayAddTimeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouPrayAddTimeUIController"),
			m_ctrlName = "HuanShouPrayAddTimeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnChallengeCountAdd;

	public static HuanShouPrayAddTimeUITask StartUITask(UIIntent _1, ItemFunType _1, Action _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HuanShouPrayAddTimeUITask).Name);
		uIIntentReturnable.SetParam("EventOnChallengeCountAdd", _1);
		uIIntentReturnable.SetParam("ItemFuncType", _1);
		HuanShouPrayAddTimeUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as HuanShouPrayAddTimeUITask;
		if (obj == null)
		{
			Debug.LogError("start HuanShouPrayAddTimeUITask failed.");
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
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_useButton", null);
		}
		EventOnChallengeCountAdd = null;
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as HuanShouPrayAddTimeUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_useButton", OnUseItemButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			List<BagItem> list = new List<BagItem>();
			list.AddRange(GameStaticVar.gamePlayer._0024ptd<BagItem>(m_itemFunType));
			if (list.Count > 0)
			{
				m_itemInfo = list.get_Item(0).ItemConfig;
			}
			else
			{
				foreach (KeyValuePair<int, ConfigDataItemInfo> item in ConfigDataLoader.Instance.GetAllConfigDataItemInfo())
				{
					if (item.Value.FunType == m_itemFunType)
					{
						m_itemInfo = item.Value;
						break;
					}
				}
			}
		}
		m_itemCount = ((m_itemInfo != null) ? GameStaticVar.gamePlayer._0024Qtd(m_itemInfo.ID, m_itemInfo.ItemType) : 0);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_itemInfo, m_itemCount);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("JiuRuTowerAddChallengeTimeUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnUseItemButtonClick(UIControllerBase _1)
	{
		if (m_itemCount == 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(GetItemNotEnoughTipStrTableId(m_itemFunType)));
			return;
		}
		ItemUseNetTask itemUseNetTask = new ItemUseNetTask(m_itemInfo.ID, m_itemInfo.ItemType, 1);
		itemUseNetTask.EventOnStop += (Task task) =>
		{
			ItemUseNetTask itemUseNetTask2 = task as ItemUseNetTask;
			if (itemUseNetTask2 != null && itemUseNetTask2.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(GetAddTimeSuccessStrTableId(m_itemFunType));
				OnBackButtonClick(null);
				if (EventOnChallengeCountAdd != null)
				{
					EventOnChallengeCountAdd();
				}
			}
			else if (itemUseNetTask2 != null)
			{
				CommonUtility.ShowErrorCodeStringInfo(itemUseNetTask2.Result);
			}
		};
		itemUseNetTask.Start();
	}

	private StringTableId GetItemNotEnoughTipStrTableId(ItemFunType _1)
	{
		return _1 switch
		{
			ItemFunType.ItemFunType_AddCliqueChallengeSweep => StringTableId.StringTableId_JianghuSweepAddItemNotEnoughTip, 
			ItemFunType.ItemFunType_AddCliqueChallengeCollectTimes => StringTableId.StringTableId_JianghuCollectAddItemNotEnoughTip, 
			_ => StringTableId.StringTableId_None, 
		};
	}

	private StringTableId GetAddTimeSuccessStrTableId(ItemFunType _1)
	{
		return _1 switch
		{
			ItemFunType.ItemFunType_AddCliqueChallengeSweep => StringTableId.StringTableId_JianghuSweepAddTimeTip, 
			ItemFunType.ItemFunType_AddCliqueChallengeCollectTimes => StringTableId.StringTableId_JianghuCollectAddTimeTip, 
			_ => StringTableId.StringTableId_None, 
		};
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			EventOnChallengeCountAdd = null;
			EventOnChallengeCountAdd += uIIntentCustom.GetClassParam<Action>("EventOnChallengeCountAdd");
			m_itemFunType = uIIntentCustom.GetStructParam<ItemFunType>("ItemFuncType");
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
