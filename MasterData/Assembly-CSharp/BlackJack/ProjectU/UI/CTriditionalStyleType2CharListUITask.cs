using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleType2CharListUITask(string _1) : UITask(typeof(CTriditionalStyleType2CharListUITask).Name)
{
	private static string ParamKey_EntryId = "EntryId";

	private CTriditionalStyleType2CharListUIController m_mainCtrl;

	private int m_entryId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CTriditionalStyleType2CharListUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BaiJieWenDaoPrefab_ABS/BaiJieWenDaoListUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CTriditionalStyleType2CharListUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CTriditionalStyleType2CharListUIController"),
			m_ctrlName = "CTriditionalStyleType2CharListUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CTriditionalStyleType2CharListUITask StartUITask(int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CTriditionalStyleType2CharListUITask).Name);
		uIIntentCustom.SetParam(ParamKey_EntryId, _1);
		CTriditionalStyleType2CharListUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as CTriditionalStyleType2CharListUITask;
		if (obj == null)
		{
			Debug.LogError("start CTriditionalStyleType2CharListUITask failed.");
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
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CTriditionalStyleType2CharListUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.UpdatePanel(m_entryId);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("CTriditionalStyleType2CharListUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
