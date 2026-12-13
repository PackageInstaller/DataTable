using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public sealed class TreasureBoxAutoDecomposeUITask(string _1) : UITask(typeof(TreasureBoxAutoDecomposeUITask).Name)
{
	public Action ActionOnConfirmDecomposed;

	private TreasureBoxAutoDecomposeUIController m_mainUICtrl;

	private List<BagItem> m_bagTreasureBoxItems = new List<BagItem>();

	private List<ItemInfo> m_previewDecomposedItems = new List<ItemInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TreasureBoxAutoDecomposeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab01_ABS/OneClickUIPrefabPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TreasureBoxAutoDecomposeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TreasureBoxAutoDecomposeUIController"),
			m_ctrlName = "TreasureBoxAutoDecomposeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static TreasureBoxAutoDecomposeUITask StartUITask()
	{
		UIIntent uIIntent = new UIIntent(typeof(TreasureBoxAutoDecomposeUITask).Name);
		return UIManager.Instance.StartUITask(uIIntent) as TreasureBoxAutoDecomposeUITask;
	}

	public static TreasureBoxAutoDecomposeUITask TryStartUITaskFromWorldCamp()
	{
		if (GameStaticVar.gamePlayer._0024LUd(GameFunctionType.GameFunctionType_TreasureBoxAutoDecompose) || !HaveDecomposeTreasureBox())
		{
			return null;
		}
		return StartUITask();
	}

	public static bool HaveDecomposeTreasureBox()
	{
		foreach (int key in ConfigDataLoader.Instance.GetAllConfigDataTreasureBoxAutoDecomposeInfo().Keys)
		{
			if (GameStaticVar.gamePlayer._0024MOd(key, ItemType.ItemType_Item) > 0)
			{
				return true;
			}
		}
		return false;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_bagTreasureBoxItems.Clear();
		m_previewDecomposedItems.Clear();
		GameStaticVar.gamePlayer._0024NdD(out m_bagTreasureBoxItems, out var );
		foreach (ItemInfo item in )
		{
			m_previewDecomposedItems.Add(item.Clone());
		}
		m_previewDecomposedItems = BagItemHelper._0024qKB(m_previewDecomposedItems).ToList();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainUICtrl = m_uiCtrlArray[0] as TreasureBoxAutoDecomposeUIController;
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.ActionOnAutoDecomposeConfirm = OnAutoDecomposeConfirm;
		}
	}

	protected override void UpdateView()
	{
		m_mainUICtrl.ShowUI(m_bagTreasureBoxItems, m_previewDecomposedItems);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		GameStaticVar.gamePlayer._0024NUd(GameFunctionType.GameFunctionType_TreasureBoxAutoDecompose);
	}

	private void OnAutoDecomposeConfirm(bool _1)
	{
		if (!_1)
		{
			CloseUI(_1: false);
			return;
		}
		new TreasureBoxAutoDecomposeNetTask().Send((TreasureBoxAutoDecomposeNetTask treasureBoxAutoDecomposeNetTask) =>
		{
			if (treasureBoxAutoDecomposeNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask((from bagItem in BagItemHelper._0024NKB(treasureBoxAutoDecomposeNetTask.RewardItems)
					orderby ConfigDataLoader.Instance.GetConfigDataItemInfo(bagItem.m_itemId)?.RewardSortIndex ?? 0 descending
					select bagItem).ToList());
				CloseUI(_1: true);
			}
		});
	}

	private void CloseUI(bool _1)
	{
		m_mainUICtrl.CloseUI(() =>
		{
			if (_1 && ActionOnConfirmDecomposed != null)
			{
				ActionOnConfirmDecomposed();
			}
			Stop();
		});
	}
}
