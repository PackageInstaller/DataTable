using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiHandbookUITask(string p1) : UITask(p1)
{
	private const string ParamEntryId = "EntryId";

	private int m_entryId;

	private TaiWuXiShuaiHandbookKey m_selectedKey;

	private bool m_showGmAllItems;

	private TaiWuXiShuaiHandbookUIController m_mainCtrl;

	private readonly List<TaiWuXiShuaiHandbookDisplayItem> m_allItems = new List<TaiWuXiShuaiHandbookDisplayItem>();

	private readonly List<TaiWuXSHandBookInfo> m_rewardInfos = new List<TaiWuXSHandBookInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TaiWuXiShuaiHandbookLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72TaiWuTuJianUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TaiWuXiShuaiHandbookLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TaiWuXiShuaiHandbookUIController"),
			m_ctrlName = "TaiWuXiShuaiHandbookUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static TaiWuXiShuaiHandbookUITask StartUITask(int p1, UIIntent p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(TaiWuXiShuaiHandbookUITask).Name);
		uIIntentReturnable.SetParam("EntryId", p1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as TaiWuXiShuaiHandbookUITask;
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
		if (CurrentIntent is UIIntentCustom uIIntentCustom)
		{
			int structParam = uIIntentCustom.GetStructParam<int>("EntryId");
			m_selectedKey = default;
			if (m_currPipeLineCtx.m_isInitPipeLine)
			{
				m_showGmAllItems = false;
			}
			m_entryId = structParam;
			RefreshRuntimeData();
			EnsureSelection();
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = ((m_uiCtrlArray.Length != 0) ? (m_uiCtrlArray[0] as TaiWuXiShuaiHandbookUIController) : null);
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackClick);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainClick);
			m_mainCtrl.SetButtonClickListener("m_gmSwitchButton", OnGmSwitchClick);
			m_mainCtrl.SetButtonClickListener("m_gmAddButton", OnGmAddClick);
			m_mainCtrl.ActionOnHandbookItemClick = OnHandbookItemClick;
			m_mainCtrl.ActionOnRewardClick = OnRewardItemClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl == null)
		{
			return;
		}
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			UIProcess uIProcess = m_mainCtrl.CreateShowPanelState(p1: true);
			if (uIProcess != null)
			{
				PlayUIProcess(uIProcess);
			}
		}
		RefreshController(flag);
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_explainButton", null);
			m_mainCtrl.SetButtonClickListener("m_gmSwitchButton", null);
			m_mainCtrl.SetButtonClickListener("m_gmAddButton", null);
			m_mainCtrl.ActionOnHandbookItemClick = null;
			m_mainCtrl.ActionOnRewardClick = null;
		}
		base.ClearAllContextAndRes();
		m_mainCtrl = null;
	}

	private void OnBackClick(UIControllerBase p1)
	{
		UIProcess uIProcess = ((m_mainCtrl == null) ? null : m_mainCtrl.CreateShowPanelState(p1: false));
		if (uIProcess == null)
		{
			ReturnPrevUITask();
			Pause();
			return;
		}
		PlayUIProcess(uIProcess, p2: true, (UIProcess uIProcess2, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnExplainClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_TaiWuXiShuai);
	}

	private void OnGmSwitchClick(UIControllerBase p1)
	{
		m_showGmAllItems = !m_showGmAllItems;
		RefreshRuntimeData();
		EnsureSelection();
		RefreshController(p1: true);
	}

	private void OnGmAddClick(UIControllerBase p1)
	{
		TaiWuXiShuaiHandbookDisplayItem selectedItem = GetSelectedItem();
		if (selectedItem == null)
		{
			TipWindowUITask.ShowTipWindow("请选择促织");
		}
		else if (TaiWuXiShuaiJarUITask.IsHandbookItemOwned(m_entryId, selectedItem))
		{
			TipWindowUITask.ShowTipWindow("当前促织已拥有");
		}
		else if (!TaiWuXiShuaiJarUITask.SendGmAddHandbookCricket(m_entryId, selectedItem, OnGmAddFinished))
		{
			TipWindowUITask.ShowTipWindow("GM添加促织参数错误");
		}
	}

	private void OnHandbookItemClick(TaiWuXiShuaiHandbookDisplayItem p1, GameObject p2)
	{
		if (p1 != null)
		{
			m_selectedKey = p1.Key;
			RefreshController(p1: false);
		}
	}

	private void OnRewardItemClick(TaiWuXSHandBookInfo p1, GameObject p2)
	{
		if (p1 != null)
		{
			if (TaiWuXiShuaiViewDataUtility.GetHandbookRewardState(m_entryId, p1) == TaiWuXiShuaiHandbookRewardState.CanReceive)
			{
				ReceiveReward(p1);
			}
			else
			{
				ShowRewardItemDesc(p1);
			}
		}
	}

	private void ReceiveReward(TaiWuXSHandBookInfo p1)
	{
		if (!GameStaticVar.gamePlayer._0024gge(m_entryId, p1.XiShuaiNum, out var p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			RefreshRuntimeData();
			EnsureSelection();
			RefreshController(p1: false);
		}
		else
		{
			new TaiWuXiShuaiHandbookRewardReceiveNetTask(m_entryId, p1.XiShuaiNum).Send(OnRewardReceiveFinished);
		}
	}

	private void OnRewardReceiveFinished(TaiWuXiShuaiHandbookRewardReceiveNetTask p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(p1.Result, TipWindowUITask.TipType.Normal);
			}
			EnsureSelection();
			RefreshController(p1: false);
			if (p1.Result == 0 && p1.Rewards != null && p1.Rewards.Count > 0)
			{
				ShowRewardUITask.StartUITask(p1.Rewards);
			}
		}
	}

	private static void ShowRewardItemDesc(TaiWuXSHandBookInfo p1)
	{
		if (p1.DropId > 0)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(p1.DropId, out var p2);
			if (p2 != null && p2.Count > 0 && p2.get_Item(0) != null)
			{
				PreviewRewardUITask.StartUITask(null, p2);
			}
		}
	}

	private void RefreshRuntimeData()
	{
		m_allItems.Clear();
		m_allItems.AddRange(m_showGmAllItems ? TaiWuXiShuaiViewDataUtility.BuildAllHandbookDisplayItems(m_entryId) : TaiWuXiShuaiViewDataUtility.BuildHandbookDisplayItems(m_entryId));
		m_rewardInfos.Clear();
		m_rewardInfos.AddRange(GetRewardInfos());
	}

	private void RefreshController(bool p1)
	{
		m_mainCtrl?.UpdatePanel(m_entryId, m_allItems, m_rewardInfos, m_selectedKey, p1);
	}

	private void EnsureSelection()
	{
		if (m_allItems.Count <= 0)
		{
			m_selectedKey = default;
		}
		else if (!m_allItems.Any((TaiWuXiShuaiHandbookDisplayItem p1) => p1.Key.Equals(m_selectedKey)))
		{
			m_selectedKey = m_allItems.get_Item(0).Key;
		}
	}

	private TaiWuXiShuaiHandbookDisplayItem GetSelectedItem()
	{
		for (int i = 0; i < m_allItems.Count; i++)
		{
			if (m_allItems.get_Item(i).Key.Equals(m_selectedKey))
			{
				return m_allItems.get_Item(i);
			}
		}
		if (m_allItems.Count <= 0)
		{
			return null;
		}
		return m_allItems.get_Item(0);
	}

	private void OnGmAddFinished(int p1)
	{
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
			return;
		}
		TipWindowUITask.ShowTipWindow("GM添加促织成功");
		RefreshRuntimeData();
		EnsureSelection();
		RefreshController(p1: false);
	}

	private List<TaiWuXSHandBookInfo> GetRewardInfos()
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(m_entryId);
		if (configDataTaiWuXiShuaiEntryInfo?.HandbookRewards != null)
		{
			return configDataTaiWuXiShuaiEntryInfo.HandbookRewards.OrderBy((TaiWuXSHandBookInfo p1) => p1.XiShuaiNum).ToList();
		}
		return new List<TaiWuXSHandBookInfo>();
	}
}
