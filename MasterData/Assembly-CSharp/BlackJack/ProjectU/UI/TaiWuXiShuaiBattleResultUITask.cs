using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiBattleResultUITask(string _1) : UITask(_1)
{
	private const string ParamFlow = "Flow";

	private const string ParamOnClosed = "OnClosed";

	private const string BattleResultPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72TaiWuWinUIPrefab.prefab";

	private bool m_isClosing;

	private Action m_onClosed;

	private TaiWuXiShuaiDuelFlowContext m_flow;

	private TaiWuXiShuaiBattleResultUICtrl m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TaiWuXiShuaiBattleResultLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72TaiWuWinUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TaiWuXiShuaiBattleResultLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TaiWuXiShuaiBattleResultUICtrl"),
			m_ctrlName = "TaiWuXiShuaiBattleResultUICtrl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static TaiWuXiShuaiBattleResultUITask StartUITask(TaiWuXiShuaiDuelFlowContext _1, Action _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(TaiWuXiShuaiBattleResultUITask).Name);
		uIIntentCustom.SetParam("Flow", _1);
		uIIntentCustom.SetParam("OnClosed", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as TaiWuXiShuaiBattleResultUITask;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UIIntentCustom uIIntentCustom = CurrentIntent as UIIntentCustom;
		m_flow = uIIntentCustom?.GetClassParam<TaiWuXiShuaiDuelFlowContext>("Flow");
		m_onClosed = uIIntentCustom?.GetClassParam<Action>("OnClosed");
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		TaiWuXiShuaiBattleSettlementResult taiWuXiShuaiBattleSettlementResult = m_flow?.BattleCalcResult?.SettlementResult;
		if (taiWuXiShuaiBattleSettlementResult != null && taiWuXiShuaiBattleSettlementResult.IsWin && m_flow != null && m_flow.IsFirstPass && m_flow.Rewards != null)
		{
			foreach (BagItem reward in m_flow.Rewards)
			{
				if (reward != null)
				{
					CollectSprite(m_assets, UIUtility.GetItemIcon(reward.m_itemId, reward.m_type));
				}
			}
		}
		return m_assets;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as TaiWuXiShuaiBattleResultUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnClose = OnClose;
		}
	}

	protected override void UpdateView()
	{
		m_isClosing = false;
		m_mainCtrl?.Show(m_flow);
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnClose = null;
		}
		m_isClosing = false;
		m_onClosed = null;
		base.ClearAllContextAndRes();
	}

	private void OnClose()
	{
		if (!m_isClosing)
		{
			m_isClosing = true;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.PlayClose(OnCloseFinished);
			}
			else
			{
				OnCloseFinished();
			}
		}
	}

	private void OnCloseFinished()
	{
		Action onClosed = m_onClosed;
		m_onClosed = null;
		Stop();
		onClosed?.Invoke();
	}
}
