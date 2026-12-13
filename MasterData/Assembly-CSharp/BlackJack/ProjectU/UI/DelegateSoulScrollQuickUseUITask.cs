using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class DelegateSoulScrollQuickUseUITask(string _1) : UITask(_1)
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

	public static DelegateSoulScrollQuickUseUITask StartUITask(UIIntent _1, int _1 = 0)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(DelegateSoulScrollQuickUseUITask).Name);
		uIIntentReturnable.SetParam("itemId", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is DelegateSoulScrollQuickUseUITask result))
		{
			Debug.LogError("start DelegateSoulScrollQuickUseUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeParams(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeParams(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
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
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: true));
		}
	}

	private void AnalyzeParams(UIIntentCustom _1)
	{
		m_defaultItemId = _1?.GetStructParam<int>("itemId") ?? 0;
	}

	private void RefreshItemIds()
	{
		m_itemIds.Clear();
		m_itemIds.AddRange(DelegateSoulScrollQuickUseUtility.GetQuickUseItemIds());
	}

	private void OnCloseButtonClicked(UIControllerBase _1)
	{
		Close();
	}

	private void OnOneKeyButtonClicked(UIControllerBase _1)
	{
		if (m_isUsing)
		{
			return;
		}
		List<int> list = new List<int>();
		int num = 0;
		foreach (int itemId in m_itemIds)
		{
			if (DelegateSoulScrollQuickUseUtility.CanQuickOpen(itemId, out var _, out var _3))
			{
				list.Add(itemId);
			}
			else if (num == 0)
			{
				num = _3;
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

	private void OnItemUseButtonClicked(int _1)
	{
		if (!m_isUsing)
		{
			if (!DelegateSoulScrollQuickUseUtility.CanQuickOpen(_1, out var _, out var _3))
			{
				CommonUtility.ShowErrorCodeStringInfo(_3);
				return;
			}
			List<int> list = new List<int>();
			list.Add(_1);
			UseItemList(list, 0, new List<int>(), new List<int>());
		}
	}

	private void UseItemList(List<int> _1, int _1, List<int> _1, List<int> _1)
	{
		if (_1 >= _1.Count)
		{
			m_isUsing = false;
			StartUpdatePipeLine();
			ShowOpenSuccessMessage(_1, _1);
			return;
		}
		int itemId = _1.get_Item(_1);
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
				_1.Add(itemId);
				_1.Add(missionId);
				UseItemList(_1, _1 + 1, _1, _1);
			}
		};
		itemUseNetTask.Start();
	}

	private void ShowOpenSuccessMessage(List<int> _1, List<int> _1)
	{
		if (_1.Count == 0 || _1.Count == 0)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (int item in _1)
		{
			list.Add(DelegateSoulScrollQuickUseUtility.GetItemName(item));
		}
		string text = string.Format(StringTableId.StringTableId_QuickUseScrollUseTip.GetString(), string.Join("、", list.ToArray()));
		int targetMissionId = _1.get_Item(0);
		MessageBox.Show(text, () =>
		{
			JumpToMission(targetMissionId);
		}, null);
	}

	private void JumpToMission(int _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo != null)
		{
			DelegateDispatchUITask.StartTask((CurrentIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null, configDataDelegateMissionInfo.District, _1);
			Close();
		}
	}

	private void Close()
	{
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: false), _1: true, delegate
		{
			Pause();
		});
	}
}
