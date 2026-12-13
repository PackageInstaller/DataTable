using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RiftYongBingPanelUITask(string _1) : UITask(typeof(RiftYongBingPanelUITask).Name)
{
	private static string ParamKey_Pivot = "Pivot";

	private static string ParamKey_PosObj = "PosObj";

	private RiftYongBingPanelUIController m_mainCtrl;

	private Vector2 m_pivot;

	private GameObject m_posObj;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "RiftYongBingPanelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/RiftPrefab_ABS/RiftYongBingPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "RiftYongBingPanelUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RiftYongBingPanelUIController"),
			m_ctrlName = "RiftYongBingPanelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool HasYongBingPool(int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			return false;
		}
		if (IsYongBingPool(configDataBattleSceneInfo.AttackStaticActorPoolId))
		{
			return true;
		}
		return false;
	}

	private static bool IsYongBingPool(int _1, int _1 = 5)
	{
		if (_1 < 0)
		{
			return false;
		}
		ConfigDataStaticActorPoolInfo configDataStaticActorPoolInfo = ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(_1);
		if (configDataStaticActorPoolInfo == null)
		{
			return false;
		}
		if (configDataStaticActorPoolInfo.PoolType == StaticActorPoolType.StaticActorPoolType_Mercenary || configDataStaticActorPoolInfo.PoolType == StaticActorPoolType.StaticActorPoolType_RiftLevelMercenary || configDataStaticActorPoolInfo.PoolType == StaticActorPoolType.StaticActorPoolType_SwordCompetitionMercenary)
		{
			return true;
		}
		if (configDataStaticActorPoolInfo.PoolType == StaticActorPoolType.StaticActorPoolType_Union)
		{
			foreach (int filterParam in configDataStaticActorPoolInfo.FilterParams)
			{
				if (IsYongBingPool(filterParam, _1 - 1))
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	public static RiftYongBingPanelUITask StartUITask(Vector2 _1, GameObject _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(RiftYongBingPanelUITask).Name);
		uIIntentCustom.SetParam(ParamKey_Pivot, _1);
		uIIntentCustom.SetParam(ParamKey_PosObj, _1);
		RiftYongBingPanelUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as RiftYongBingPanelUITask;
		if (obj == null)
		{
			Debug.LogError("start RiftYongBingPanelUITask failed.");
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
			m_mainCtrl = m_uiCtrlArray[0] as RiftYongBingPanelUIController;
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

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel(m_pivot, m_posObj);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("RiftUnrealSeaUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_pivot = uIIntentCustom.GetStructParam<Vector2>(ParamKey_Pivot);
			m_posObj = uIIntentCustom.GetClassParam<GameObject>(ParamKey_PosObj);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
