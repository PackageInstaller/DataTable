using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class DelegateSoulScrollQuickUseUITask(string p1) : UITask(p1)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "DelegateSoulScrollQuickUseUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MountainsAndRiversPrefab_ABS/QuickUseUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DelegateSoulScrollQuickUseUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DelegateSoulScrollQuickUseUIController"),
			m_ctrlName = "DelegateSoulScrollQuickUseUIController"
		}
	};

	private const string m_itemIdParamName = "itemId";

	private DelegateSoulScrollQuickUseUIController m_mainCtrl;

	private int m_defaultItemId;

	private bool m_isUsing;

	private List<int> m_itemIds = new List<int>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static DelegateSoulScrollQuickUseUITask StartUITask(UIIntent p1, int p2 = 0)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(DelegateSoulScrollQuickUseUITask).Name);
		uIIntentReturnable.SetParam("itemId", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is DelegateSoulScrollQuickUseUITask result))
		{
			Debug.LogError("start DelegateSoulScrollQuickUseUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeParams(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeParams(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as DelegateSoulScrollQuickUseUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_bgButton", OnCloseButtonClicked);
			m_mainCtrl.SetButtonClickListener("m_oneKeyButton", OnOneKeyButtonClicked);
			m_mainCtrl.actionOnItemUseButtonClicked = OnItemUseButtonClicked;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnItemUseButtonClicked = null;
		}
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		RefreshItemIds();
		m_mainCtrl.UpdateView(m_itemIds);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: true));
		}
	}

	private void AnalyzeParams(UIIntentCustom p1)
	{
		m_defaultItemId = p1?.GetStructParam<int>("itemId") ?? 0;
	}

	private void RefreshItemIds()
	{
		m_itemIds.Clear();
		m_itemIds.AddRange(DelegateSoulScrollQuickUseUtility.GetQuickUseItemIds());
	}

	private void OnCloseButtonClicked(UIControllerBase p1)
	{
		Close();
	}

	private void OnOneKeyButtonClicked(UIControllerBase p1)
	{
		if (m_isUsing)
		{
			return;
		}
		List<int> list = new List<int>();
		int num = 0;
		foreach (int itemId in m_itemIds)
		{
			if (DelegateSoulScrollQuickUseUtility.CanQuickOpen(itemId, out var _, out var p3))
			{
				list.Add(itemId);
			}
			else if (num == 0)
			{
				num = p3;
			}
		}
		if (list.Count == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_QuickUseScrollNoTip);
		}
		else
		{
			UseItemList(list, 0, new List<int>(), new List<int>());
		}
	}

	private void OnItemUseButtonClicked(int p1)
	{
		if (!m_isUsing)
		{
			if (!DelegateSoulScrollQuickUseUtility.CanQuickOpen(p1, out var _, out var p3))
			{
				CommonUtility.ShowErrorCodeStringInfo(p3);
				return;
			}
			List<int> list = new List<int>();
			list.Add(p1);
			UseItemList(list, 0, new List<int>(), new List<int>());
		}
	}

	private void UseItemList(List<int> p1, int p2, List<int> p3, List<int> p4)
	{
		if (p2 >= p1.Count)
		{
			m_isUsing = false;
			StartUpdatePipeLine();
			ShowOpenSuccessMessage(p3, p4);
			return;
		}
		int itemId = p1.get_Item(p2);
		if (!DelegateSoulScrollQuickUseUtility.TryGetMissionIdByItemId(itemId, out var missionId))
		{
			m_isUsing = false;
			CommonUtility.ShowErrorCodeStringInfo(3101);
			StartUpdatePipeLine();
			return;
		}
		m_isUsing = true;
		ItemUseNetTask itemUseNetTask = new ItemUseNetTask(itemId, ItemType.ItemType_Item, 1);
		itemUseNetTask.EventOnStop += (Task task) =>
		{
			ItemUseNetTask itemUseNetTask2 = task as ItemUseNetTask;
			if (itemUseNetTask2 == null || itemUseNetTask2.Result != 0)
			{
				m_isUsing = false;
				CommonUtility.ShowErrorCodeStringInfo(itemUseNetTask2?.Result ?? (-99));
				StartUpdatePipeLine();
			}
			else
			{
				p3.Add(itemId);
				p4.Add(missionId);
				UseItemList(p1, p2 + 1, p3, p4);
			}
		};
		itemUseNetTask.Start();
	}

	private void ShowOpenSuccessMessage(List<int> p1, List<int> p2)
	{
		if (p1.Count == 0 || p2.Count == 0)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (int item in p1)
		{
			list.Add(DelegateSoulScrollQuickUseUtility.GetItemName(item));
		}
		string p3 = string.Format(StringTableId.StringTableId_QuickUseScrollUseTip.GetString(), string.Join("、", list.ToArray()));
		int targetMissionId = p2.get_Item(0);
		MessageBox.Show(p3, () =>
		{
			JumpToMission(targetMissionId);
		}, null);
	}

	private void JumpToMission(int p1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (configDataDelegateMissionInfo != null)
		{
			DelegateDispatchUITask.StartTask((CurrentIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null, configDataDelegateMissionInfo.District, p1);
			Close();
		}
	}

	private void Close()
	{
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Pause();
		});
	}
}
