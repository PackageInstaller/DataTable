using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class CommonRankRewardUITask(string _1) : UITask(typeof(CommonRankRewardUITask).Name)
{
	private static string ParamKey_GroupId = "GroupId";

	private int m_groupId;

	private CommonRankRewardUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CommonRankRewardUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BaiJieWenDaoPrefab_ABS/BaiJieWenDaoRewardUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CommonRankRewardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CommonRankRewardUIController"),
			m_ctrlName = "CommonRankRewardUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CommonRankRewardUITask StartUITask(int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CommonRankRewardUITask).Name);
		uIIntentCustom.SetParam(ParamKey_GroupId, _1);
		CommonRankRewardUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as CommonRankRewardUITask;
		if (obj == null)
		{
			Debug.LogError("start CommonRankRewardUITask failed.");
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
			m_mainCtrl.SetButtonClickListener("m_backBgButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CommonRankRewardUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBgButton", OnBackButtonClick);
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
			m_mainCtrl.UpdatePanel(m_groupId);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true), _1: true, delegate
			{
				m_mainCtrl.SetRewardScrollRect();
			});
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("CommonRankRewardUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_groupId = uIIntentCustom.GetStructParam<int>(ParamKey_GroupId);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
