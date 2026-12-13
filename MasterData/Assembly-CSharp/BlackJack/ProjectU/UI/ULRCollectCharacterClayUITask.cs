using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ULRCollectCharacterClayUITask : UITask
{
	public const string TaskName = "ULRCollectCharacterClayUITask";

	public const string ParamKey4BoxID = "BoxID";

	private ULRCollectCharacterClayUIController m_mainUICtrl;

	private ULRCollectCharacterClayUnitySceneUIController m_unitySceneUICtrl;

	private UnitySceneLayer m_unitySceneLayer;

	private int m_boxID;

	protected override LayerDesc[] LayerDescArray => new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "ULRCollectCharacterClayUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CollectionPrefab_ABS/CollectionFigureExbitionUIPrefab.prefab",
			m_index = 0,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "ULRCollectCharacterClayUnitySceneLayer",
			m_layerResPath = "Assets/GameProject/Test/ULRCollectTest/ULRCollectCharacterClayScene.unity",
			m_index = 1,
			m_isUILayer = false
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "ULRCollectCharacterClayUIController",
			m_attachLayerName = "ULRCollectCharacterClayUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ULRCollectCharacterClayUIController")
		}
	};

	public ULRCollectCharacterClayUITask(string _1)
		: base("ULRCollectCharacterClayUITask")
	{
	}

	public static ULRCollectCharacterClayUITask StartUITask(int _1, UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "ULRCollectCharacterClayUITask");
		uIIntentReturnable.SetParam("BoxID", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is ULRCollectCharacterClayUITask result))
		{
			Debug.LogError("start ULRCollectCharacterClayUITask failure");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		if (m_unitySceneLayer != null && m_unitySceneLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_unitySceneLayer);
			UIUtility.SetLayerProperty(m_unitySceneLayer, 100);
		}
		UIUtility.SetLayerProperty(MainLayer, 100);
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as ULRCollectCharacterClayUIController;
			m_mainUICtrl.SetButtonClickListener("m_closeButton", OnCloseBtnClicked);
			m_mainUICtrl.SetButtonClickListener("m_resetButton", OnResetBtnClicked);
			m_mainUICtrl.SetButtonClickListener("m_rotationButton", OnRotationBtnClicked);
		}
		if (m_layerArray.Length > 1)
		{
			m_unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
			GameObject gameObject = m_unitySceneLayer.UnitySceneRootObjs.get_Item(0).gameObject;
			LayerLayoutDesc component = gameObject.GetComponent<LayerLayoutDesc>();
			m_unitySceneLayer.gameObject.AddComponent<LayerLayoutDesc>().Priority = component.Priority;
			m_unitySceneUICtrl = GameObjectUtility.AddControllerToGameObject<ULRCollectCharacterClayUnitySceneUIController>(gameObject);
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		string uLRClayAsset = ConfigDataLoader.Instance.GetConfigDataULRBoxOtherInfo(m_boxID).ULRClayAsset;
		if ("" != uLRClayAsset)
		{
			list.Add(uLRClayAsset);
		}
		return list;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
		}
		m_mainUICtrl.UpdateView();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if ((bool)m_unitySceneUICtrl)
		{
			m_unitySceneUICtrl.Tick();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_boxID = uIIntentCustom.GetStructParam<int>("BoxID");
		}
	}

	private void OnCloseBtnClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			if (m_currIntent is UIIntentReturnable { PrevTaskIntent: not null })
			{
				Pause();
				ReturnPrevUITask();
			}
			else
			{
				Stop();
			}
		});
	}

	private void OnResetBtnClicked(UIControllerBase _1)
	{
		m_unitySceneUICtrl.ResetRotation();
	}

	private void OnRotationBtnClicked(UIControllerBase _1)
	{
		m_unitySceneUICtrl.RotateCamera();
	}
}
