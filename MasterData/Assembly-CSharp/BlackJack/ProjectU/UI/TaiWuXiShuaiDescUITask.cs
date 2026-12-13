using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiDescUITask(string _1) : UITask(_1)
{
	private const string ParamCricket = "Cricket";

	private const string ParamAnchorObject = "AnchorObject";

	private TaiWuXiShuaiCricketInfo m_cricket;

	private GameObject m_anchorObject;

	private TaiWuXiShuaiDescUICtrl m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TaiWuXiShuaiDescLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72XiShuaiChooseDescUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TaiWuXiShuaiDescLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TaiWuXiShuaiDescUICtrl"),
			m_ctrlName = "TaiWuXiShuaiDescUICtrl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static TaiWuXiShuaiDescUITask StartUITask(TaiWuXiShuaiCricketInfo _1, GameObject _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(TaiWuXiShuaiDescUITask).Name);
		uIIntentCustom.SetParam("Cricket", _1);
		uIIntentCustom.SetParam("AnchorObject", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as TaiWuXiShuaiDescUITask;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (CurrentIntent is UIIntentCustom uIIntentCustom)
		{
			m_cricket = uIIntentCustom.GetClassParam<TaiWuXiShuaiCricketInfo>("Cricket");
			m_anchorObject = uIIntentCustom.GetClassParam<GameObject>("AnchorObject");
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as TaiWuXiShuaiDescUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnClose = OnClose;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl?.Show(m_cricket, m_anchorObject);
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnClose = null;
			m_mainCtrl.DeSpawnSpine();
		}
		m_anchorObject = null;
		base.ClearAllContextAndRes();
	}

	protected override void ClearContextOnPause()
	{
		base.ClearContextOnPause();
		m_mainCtrl?.DeSpawnSpine();
	}

	private void OnClose()
	{
		Pause();
	}
}
