using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TurnTable0B1GetRewardUITask(string p1) : TurnTableGetRewardUITask(typeof(TurnTable0B1GetRewardUITask).Name)
{
	protected readonly LayerDesc[] m_layerDescs = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TurnTable0B1GetRewardUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivtyPrefab_ABS/CatWishRewardUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	protected readonly UIControllerDesc[] m_ctrlDess = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TurnTable0B1GetRewardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TurnTableGetRewardUIController"),
			m_ctrlName = "TurnTableGetRewardUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescs;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDess;

	public new static void StartTask(string p1, List<BagItem> p2, Action p3 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(TurnTable0B1GetRewardUITask).Name);
		uIIntentCustom.SetParam("UIState", p1);
		uIIntentCustom.SetParam("ItemList", p2);
		uIIntentCustom.SetParam("OnClose", p3);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}
}
