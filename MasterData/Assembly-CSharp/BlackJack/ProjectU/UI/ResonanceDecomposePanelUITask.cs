using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ResonanceDecomposePanelUITask(string _1) : UITask(typeof(ResonanceDecomposePanelUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		RefreshItemList
	}

	private ResonanceDecomposePanelUIController m_mainCtrl;

	private List<BagItem> m_selectItemList = new List<BagItem>();

	private List<BagItem> m_itemList = new List<BagItem>();

	private int m_pieceItemId;

	private int m_pieceCount;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ResonanceDecomposePanelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroWuNeiPrefab_ABS/ResonancePieceExchageUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ResonanceDecomposePanelUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ResonanceDecomposePanelUIController"),
			m_ctrlName = "ResonanceDecomposePanelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ResonanceDecomposePanelUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ResonanceDecomposePanelUITask).Name);
		ResonanceDecomposePanelUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as ResonanceDecomposePanelUITask;
		if (obj == null)
		{
			Debug.LogError("start ResonanceDecomposePanelUITask failed.");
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
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_allSelectButton", null);
			m_mainCtrl.SetButtonClickListener("m_decomposeButton", null);
			m_mainCtrl.EventOnItemClick -= OnItemClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ResonanceDecomposePanelUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_allSelectButton", OnAllSelectButtonClick);
			m_mainCtrl.SetButtonClickListener("m_decomposeButton", OnDecomposeButtonClick);
			m_mainCtrl.EventOnItemClick += OnItemClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshItemList))
		{
			m_pieceItemId = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ResonanceMaterialItemId);
			m_itemList.Clear();
			m_selectItemList.Clear();
			foreach (BagItem item in m_playerContext.GamePlayer._0024kOd<BagItem>(BagType.BagType_Item))
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(BagItemHelper._0024kKB(item), out var );
				foreach (BagItem item2 in )
				{
					if (item2.m_itemId == m_pieceItemId)
					{
						m_itemList.Add(item);
						break;
					}
				}
			}
			m_itemList.Sort(SortBagItems);
		}
		m_pieceCount = 0;
		foreach (BagItem selectItem in m_selectItemList)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(BagItemHelper._0024kKB(selectItem), out var _2);
			foreach (BagItem item3 in _2)
			{
				if (item3.m_itemId == m_pieceItemId)
				{
					m_pieceCount += item3.m_count * selectItem.m_count;
				}
			}
		}
	}

	private int SortBagItems(BagItem _1, BagItem _1)
	{
		Rarity itemRarity = UIUtility.GetItemRarity(_1.m_itemId, _1.m_type);
		int num = UIUtility.GetItemRarity(_1.m_itemId, _1.m_type) - itemRarity;
		int result = _1.m_itemId - _1.m_itemId;
		int num2 = 0;
		if (num != 0)
		{
			return num;
		}
		return result;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_itemList, m_selectItemList, m_pieceItemId, m_pieceCount, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshItemList));
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("ResonanceDecomposePanelUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("ResonanceDecomposePanelUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_RecycleReconanceMaterial);
	}

	private void OnDecomposeButtonClick(UIControllerBase _1)
	{
		Debug.Log("ResonanceDecomposePanelUITask.OnDecomposeButtonClick");
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SmeltDeCompose))
		{
			return;
		}
		DecomposeNetTask decomposeNetTask = new DecomposeNetTask(m_selectItemList);
		decomposeNetTask.EventOnStop += (Task task) =>
		{
			if (task is DecomposeNetTask { IsNetworkError: false } decomposeNetTask2)
			{
				if (decomposeNetTask2.Result == 0)
				{
					if (decomposeNetTask2.RewardItems != null && decomposeNetTask2.RewardItems.Count > 0)
					{
						ShowRewardUITask.StartUITask(decomposeNetTask2.RewardItems);
					}
					EnablePipelineStateMask(PipeLineStateMaskType.RefreshItemList);
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(decomposeNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		decomposeNetTask.Start();
	}

	private void OnAllSelectButtonClick(UIControllerBase _1)
	{
		Debug.Log("ResonanceDecomposePanelUITask.OnAllSelectButtonClick");
		if (m_selectItemList.Count == m_itemList.Count)
		{
			return;
		}
		foreach (BagItem item in m_itemList)
		{
			if (!m_selectItemList.Contains(item))
			{
				m_selectItemList.Add(item);
			}
		}
		StartUpdatePipeLine();
	}

	private void OnItemClick(BagItem _1)
	{
		Debug.Log("ResonanceDecomposePanelUITask.OnItemClick");
		if (m_selectItemList.Contains(_1))
		{
			m_selectItemList.Remove(_1);
		}
		else
		{
			m_selectItemList.Add(_1);
		}
		StartUpdatePipeLine();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}
}
