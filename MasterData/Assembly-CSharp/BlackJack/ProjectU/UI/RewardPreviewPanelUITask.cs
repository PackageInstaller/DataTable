using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RewardPreviewPanelUITask(string _1) : UITask(_1)
{
	private RewardPreviewPanelUIController m_mainCtrl;

	private List<ItemInfo> m_itemInfoList;

	private List<ItemInfo> m_randomItemInfoList;

	private GameObject m_positionObj;

	private const string ParamKey_ItemInfoList = "ItemInfoList";

	private const string ParamKey_RandomItemInfoList = "RandomItemInfoList";

	private const string ParamKey_PositionObj = "PositionObj";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "RewardPreviewPanelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/JiuRuTa/RewardsPreviewUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "RewardPreviewPanelUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RewardPreviewPanelUIController"),
			m_ctrlName = "RewardPreviewPanelUIController"
		}
	};

	public static string TaskName = "RewardPreviewPanelUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(List<ItemInfo> _1, List<ItemInfo> _1, GameObject _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, TaskName);
		uIIntentReturnable.SetParam("ItemInfoList", _1);
		uIIntentReturnable.SetParam("RandomItemInfoList", _1);
		uIIntentReturnable.SetParam("PositionObj", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is RewardPreviewPanelUITask))
		{
			Debug.LogError("RewardPreviewPanelUITask.StartUITask start fail");
		}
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
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", null);
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as RewardPreviewPanelUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (ItemInfo itemInfo in m_itemInfoList)
		{
			string itemIcon = UIUtility.GetItemIcon(itemInfo.ItemId, itemInfo.ItemType);
			list.Add(itemIcon);
		}
		return list;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_itemInfoList, m_randomItemInfoList, m_positionObj);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	protected void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("RewardPreviewPanelUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	protected virtual void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_positionObj = uIIntentCustom.GetClassParam<GameObject>("PositionObj");
			m_itemInfoList = uIIntentCustom.GetClassParam<List<ItemInfo>>("ItemInfoList");
			m_randomItemInfoList = uIIntentCustom.GetClassParam<List<ItemInfo>>("RandomItemInfoList");
			uIIntentCustom.SetParam("ItemInfoList", null);
		}
	}
}
