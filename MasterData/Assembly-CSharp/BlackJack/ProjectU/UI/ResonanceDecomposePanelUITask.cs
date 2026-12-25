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

public class ResonanceDecomposePanelUITask(string p1) : UITask(typeof(ResonanceDecomposePanelUITask).Name)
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

	public static ResonanceDecomposePanelUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(ResonanceDecomposePanelUITask).Name);
		ResonanceDecomposePanelUITask obj = UIManager.Instance.StartUITask(p2) as ResonanceDecomposePanelUITask;
		if (obj == null)
		{
			Debug.LogError("start ResonanceDecomposePanelUITask failed.");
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
			foreach (BagItem item in m_playerContext.GamePlayer._0024qud<BagItem>(BagType.BagType_Item))
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(BagItemHelper._0024RmB(item), out var p);
				foreach (BagItem item2 in p)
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
			CommonLogicUtil.ConvertDropIdToBagItemBase(BagItemHelper._0024RmB(selectItem), out var p2);
			foreach (BagItem item3 in p2)
			{
				if (item3.m_itemId == m_pieceItemId)
				{
					m_pieceCount += item3.m_count * selectItem.m_count;
				}
			}
		}
	}

	private int SortBagItems(BagItem p1, BagItem p2)
	{
		Rarity itemRarity = UIUtility.GetItemRarity(p1.m_itemId, p1.m_type);
		int num = UIUtility.GetItemRarity(p2.m_itemId, p2.m_type) - itemRarity;
		int result = p1.m_itemId - p2.m_itemId;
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("ResonanceDecomposePanelUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("ResonanceDecomposePanelUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_RecycleReconanceMaterial);
	}

	private void OnDecomposeButtonClick(UIControllerBase p1)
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

	private void OnAllSelectButtonClick(UIControllerBase p1)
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

	private void OnItemClick(BagItem p1)
	{
		Debug.Log("ResonanceDecomposePanelUITask.OnItemClick");
		if (m_selectItemList.Contains(p1))
		{
			m_selectItemList.Remove(p1);
		}
		else
		{
			m_selectItemList.Add(p1);
		}
		StartUpdatePipeLine();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}
}
