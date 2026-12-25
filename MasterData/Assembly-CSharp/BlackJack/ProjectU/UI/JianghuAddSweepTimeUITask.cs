using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JianghuAddSweepTimeUITask(string p1) : UITask(typeof(JianghuAddSweepTimeUITask).Name)
{
	private const string ParamKey_EventOnChallengeCountAdd = "EventOnChallengeCountAdd";

	private const string ParamKey_ItemFuncType = "ItemFuncType";

	private JianghuAddSweepTimeUIController m_mainCtrl;

	private ItemFunType m_itemFunType;

	private ConfigDataItemInfo m_itemInfo;

	private int m_itemCount;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JianghuAddSweepTimeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiangHu_ABS/JianghuTipUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JianghuAddSweepTimeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JianghuAddSweepTimeUIController"),
			m_ctrlName = "JianghuAddSweepTimeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnChallengeCountAdd;

	public static JianghuAddSweepTimeUITask StartUITask(UIIntent p1, ItemFunType p2, Action p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(JianghuAddSweepTimeUITask).Name);
		uIIntentReturnable.SetParam("EventOnChallengeCountAdd", p3);
		uIIntentReturnable.SetParam("ItemFuncType", p2);
		JianghuAddSweepTimeUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as JianghuAddSweepTimeUITask;
		if (obj == null)
		{
			Debug.LogError("start JianghuAddSweepTimeUITask failed.");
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
			m_mainCtrl = m_uiCtrlArray[0] as JianghuAddSweepTimeUIController;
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
			list.AddRange(GameStaticVar.gamePlayer._0024rud<BagItem>(m_itemFunType));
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
		m_itemCount = ((m_itemInfo != null) ? GameStaticVar.gamePlayer._0024Sud(m_itemInfo.ID, m_itemInfo.ItemType) : 0);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.m_nameStateCtrl.SetToUIStateExtra((m_itemFunType == ItemFunType.ItemFunType_AddCliqueChallengeSweep) ? "Sweep" : "Collect");
		m_mainCtrl.UpdatePanel(m_itemInfo, m_itemCount);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuTowerAddChallengeTimeUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnUseItemButtonClick(UIControllerBase p1)
	{
		if (m_itemCount == 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(GetItemNotEnoughTipStrTableId(m_itemFunType)));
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

	private StringTableId GetItemNotEnoughTipStrTableId(ItemFunType p1)
	{
		return p1 switch
		{
			ItemFunType.ItemFunType_AddCliqueChallengeSweep => StringTableId.StringTableId_JianghuSweepAddItemNotEnoughTip, 
			ItemFunType.ItemFunType_AddCliqueChallengeCollectTimes => StringTableId.StringTableId_JianghuCollectAddItemNotEnoughTip, 
			_ => StringTableId.StringTableId_None, 
		};
	}

	private StringTableId GetAddTimeSuccessStrTableId(ItemFunType p1)
	{
		return p1 switch
		{
			ItemFunType.ItemFunType_AddCliqueChallengeSweep => StringTableId.StringTableId_JianghuSweepAddTimeTip, 
			ItemFunType.ItemFunType_AddCliqueChallengeCollectTimes => StringTableId.StringTableId_JianghuCollectAddTimeTip, 
			_ => StringTableId.StringTableId_None, 
		};
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
