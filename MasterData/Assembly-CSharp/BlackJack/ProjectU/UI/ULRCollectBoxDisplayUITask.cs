using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ULRCollectBoxDisplayUITask(string _1) : UITask("ULRCollectBoxDisplayUITask")
{
	public const string TaskName = "ULRCollectBoxDisplayUITask";

	public const string ParamKey4BoxID = "BoxID";

	public const string ParamKey4EventOnSelectBox = "EventOnSelectBox";

	private ULRCollectBoxDisplayUIController m_mainUICtrl;

	private ULRCollectBoxUnitySceneUIController m_unitySceneUICtrl;

	private UnitySceneLayer m_unitySceneLayer;

	private Action<int> m_onSelectBox;

	private int m_boxID;

	private List<ULRBoxInfo> m_unlockBoxList = new List<ULRBoxInfo>();

	private List<string> m_resList = new List<string>();

	protected override LayerDesc[] LayerDescArray => new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "ULRCollectBoxDisplayUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CollectionPrefab_ABS/CollectionFrontPageUIPrefab.prefab",
			m_index = 0,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "ULRCollectBoxDisplayUnitySceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/DianCang01Series/Maps/DianCang01_LiHe_ABS/DianCang01_LiHe.unity",
			m_index = 1,
			m_isUILayer = false
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "ULRCollectBoxDisplayUIController",
			m_attachPath = "./",
			m_attachLayerName = "ULRCollectBoxDisplayUILayer",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ULRCollectBoxDisplayUIController")
		}
	};

	public static ULRCollectBoxDisplayUITask StartUITask(UIIntent _1 = null, int _1 = 0, Action<int> _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "ULRCollectBoxDisplayUITask");
		uIIntentReturnable.SetParam("BoxID", _1);
		uIIntentReturnable.SetParam("EventOnSelectBox", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is ULRCollectBoxDisplayUITask result))
		{
			Debug.LogError("start ULRCollectBoxDisplayUITask failure");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		RegisterEvent();
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		base.OnStop();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if ((bool)m_unitySceneUICtrl && m_unlockBoxList.Count > 0)
		{
			m_unitySceneUICtrl.Tick();
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_unlockBoxList.Clear();
		IEnumerable<ULRBoxInfo> enumerable = m_playerContext.GamePlayer._0024gYd();
		if (enumerable.Count() != 0)
		{
			m_unlockBoxList.AddRange(enumerable);
		}
	}

	protected override void OnLoadStaticResCompleted()
	{
		if (m_layerArray.Length > 1 && m_layerArray[1] != null)
		{
			m_unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
			InitUnitySceneLayerInfo(m_unitySceneLayer);
		}
		base.OnLoadStaticResCompleted();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_resList.Clear();
		foreach (ULRBoxInfo unlockBox in m_unlockBoxList)
		{
			m_resList.Add(unlockBox._0024QMb().BoxAsset);
		}
		return m_resList;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		if (m_unitySceneLayer != null)
		{
			ShowScene(_1: true, m_unitySceneLayer);
		}
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as ULRCollectBoxDisplayUIController;
		}
		RegisterEvent();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
			if (m_unitySceneUICtrl != null)
			{
				if (m_boxID != 1)
				{
					PostDelayTicksExecuteAction(() =>
					{
						m_unitySceneUICtrl.MoveBoxToFront(m_boxID);
					}, 5uL);
				}
				else
				{
					m_unitySceneUICtrl.ActiveULRBox(m_boxID);
				}
			}
		}
		ULRCollectUtils.RecordBox();
	}

	private void RegisterEvent()
	{
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.SetButtonClickListener("m_closeButton", OnCloseBtnClicked);
		}
		if (m_unitySceneUICtrl != null)
		{
			m_unitySceneUICtrl.EventOnSelectBox += OnSelectULRBox;
		}
	}

	private void UnRegisterEvent()
	{
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.SetButtonClickListener("m_closeButton", null);
		}
		if (m_unitySceneUICtrl != null)
		{
			m_unitySceneUICtrl.EventOnSelectBox -= OnSelectULRBox;
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_boxID = uIIntentCustom.GetStructParam<int>("BoxID");
			m_onSelectBox = uIIntentCustom.GetClassParam<Action<int>>("EventOnSelectBox");
		}
	}

	private void InitUnitySceneLayerInfo(UnitySceneLayer _1)
	{
		GameObject gameObject = _1.UnitySceneRootObjs.get_Item(0).gameObject;
		LayerLayoutDesc component = gameObject.GetComponent<LayerLayoutDesc>();
		_1.gameObject.AddComponent<LayerLayoutDesc>().Priority = component.Priority;
		m_unitySceneUICtrl = GameObjectUtility.AddControllerToGameObject<ULRCollectBoxUnitySceneUIController>(gameObject);
		m_unitySceneUICtrl.Initialize(m_boxID, m_unlockBoxList);
	}

	private void OnCloseBtnClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(_1: false));
		if (m_currIntent is UIIntentReturnable { PrevTaskIntent: not null } uIIntentReturnable)
		{
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(uIIntentReturnable.PrevTaskIntent.TargetTaskName);
			if (uITaskBase == null || uITaskBase.State == TaskState.Stopped)
			{
				OpenULRCollectMainUITask(m_boxID);
				return;
			}
			Stop();
			ReturnPrevUITask();
		}
	}

	private void OnSelectULRBox(int _1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Action<int> onSelectBox = m_onSelectBox;
			if (onSelectBox == null)
			{
				OpenULRCollectMainUITask(_1);
			}
			else
			{
				onSelectBox(_1);
				m_onSelectBox = null;
				Stop();
			}
		});
	}

	private void OpenULRCollectMainUITask(int _1)
	{
		ULRBoxInfo chooseBox = m_unlockBoxList.Find((ULRBoxInfo uLRBoxInfo) => uLRBoxInfo.BoxId == _1);
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			UIIntent uIIntent = m_currIntent;
			if (m_currIntent is UIIntentReturnable uIIntentReturnable)
			{
				uIIntent = uIIntentReturnable.PrevTaskIntent;
			}
			ULRCollectMainUITask.StartUITask(chooseBox, uIIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ULRCollectMainUITask));
			});
			Stop();
		});
	}
}
