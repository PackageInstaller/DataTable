using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HotSpringFavorabilityUITask(string _1) : UITask(typeof(HotSpringFavorabilityUITask).Name)
{
	private bool m_isLoadedScene;

	private HotSpringFavorabilityUIController m_mainCtrl;

	private bool m_isBlockInput;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HotSpringFavorabilityUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestival2025Prefab_ABS/SpringFestival2025FavorabilityUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HotSpringFavorabilityUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HotSpringFavorabilityUIController"),
			m_ctrlName = "HotSpringFavorabilityUIController"
		}
	};

	private List<int> CharIdList => GameStaticVar.gamePlayer._0024BxD().TotalRoleList;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HotSpringFavorabilityUITask StartUITask(UIIntent _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HotSpringFavorabilityUITask).Name);
		HotSpringGameSceneTask.ShowScene(null);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as HotSpringFavorabilityUITask;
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

	protected override void OnPause()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.GlobalFingerClick, OnFingerClick);
		base.OnPause();
	}

	protected override void OnStop()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.GlobalFingerClick, OnFingerClick);
		HotSpringGameSceneTask.HideScene(_1: true);
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as HotSpringFavorabilityUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackBtnClick);
		}
		UIUtility.SetLayerProperty(MainLayer, 100);
		Singleton<EventManager>.Instance._0024MNb(EventID.HotSpringGameRewardUpgrade, RefreshActorRewardUI);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		Singleton<EventManager>.Instance._0024pNb(EventID.HotSpringGameRewardUpgrade, RefreshActorRewardUI);
	}

	protected override void UpdateView()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			RefreshActorRewardUI();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
		m_isBlockInput = false;
		m_isLoadedScene = false;
		Singleton<EventManager>.Instance._0024MNb(EventID.GlobalFingerClick, OnFingerClick);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (!m_currPipeLineCtx.m_isRuning && !m_isLoadedScene && HotSpringGameSceneTask.Instance != null && !HotSpringGameSceneTask.m_isLoading)
		{
			m_isLoadedScene = true;
			OnLoadEnd();
		}
	}

	private void OnFingerClick()
	{
		if (m_isBlockInput)
		{
			return;
		}
		Vector3 currentTouchPosition = GetCurrentTouchPosition();
		HotSpringGameActor hotSpringGameActor = HotSpringGameSceneTask.Instance.RaycastFindActor(currentTouchPosition);
		if ((bool)hotSpringGameActor)
		{
			m_isBlockInput = true;
			HotSpringRecordUITask.StartUITask(hotSpringGameActor.m_roleInfoId, m_currIntent, null, null, () =>
			{
				m_isBlockInput = false;
			});
		}
	}

	private void OnBackBtnClick(UIControllerBase _1)
	{
		HandleReturn(_1: true);
	}

	private void HandleReturn(bool _1)
	{
		Action action = () =>
		{
			HotSpringGameSceneTask.HideScene(_1);
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(FestivalSpUITask).Name);
			if (uITaskBase != null)
			{
				((FestivalSpUITask)uITaskBase).SetSceneActive(_1: true);
			}
			ReturnPrevUITask();
			if (_1)
			{
				Stop();
			}
			else
			{
				Pause();
			}
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		};
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(action);
	}

	private void SetLocalPosByWorldPos(RectTransform _1, Vector3 _1, Camera _1)
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransform component = _1.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
		Vector3 position = _1.WorldToViewportPoint(_1);
		position.z = component.anchoredPosition3D.z;
		Vector3 position2 = uiSceneGroup1Camera.ViewportToWorldPoint(position);
		_1.position = position2;
		_1.localScale = Vector3.one;
	}

	private void SpawnHeartUIForAllActors()
	{
		m_mainCtrl.m_heartPool.Deactive();
		foreach (int charId in CharIdList)
		{
			SpawnHeartUIForActor(charId);
		}
	}

	private void SpawnHeartUIForActor(int _1)
	{
		HotSpringGameActor actor = HotSpringGameSceneTask.Instance.GetActor(_1);
		if (!actor)
		{
			Debug.LogError($"actor is null charId:{_1}");
			return;
		}
		int num = 0;
		num = GameStaticVar.gamePlayer._0024ZSd(_1)?.Feeling ?? 0;
		bool _2 = false;
		HotSpringFavorabilityHeartUI hotSpringFavorabilityHeartUI = m_mainCtrl.m_heartPool.Allocate(out _2);
		if (_2 && (bool)hotSpringFavorabilityHeartUI.m_btn)
		{
			hotSpringFavorabilityHeartUI.m_btn.OnClick.AddListener(() =>
			{
				m_isBlockInput = true;
				HotSpringRecordUITask.StartUITask(actor.m_roleInfoId, m_currIntent, null, null, () =>
				{
					m_isBlockInput = false;
				});
			});
		}
		hotSpringFavorabilityHeartUI.RefreshUI(num, _1);
		Transform heatUIRoot = actor.HeatUIRoot;
		SetLocalPosByWorldPos(hotSpringFavorabilityHeartUI.transform as RectTransform, heatUIRoot.transform.position, HotSpringGameSceneTask.Instance.m_mainCamera);
	}

	private void RefreshActorRewardUI()
	{
		m_mainCtrl.m_rewardPool.Deactive();
		foreach (int charId in CharIdList)
		{
			if (!GameStaticVar.gamePlayer._0024DxD(charId, 0, out var ) && !GameStaticVar.gamePlayer._0024DxD(charId, 1, out ) && !GameStaticVar.gamePlayer._0024DxD(charId, 2, out ))
			{
				continue;
			}
			HotSpringGameActor actor = HotSpringGameSceneTask.Instance.GetActor(charId);
			if (!actor)
			{
				Debug.LogError($"actor is null charId:{charId}");
				break;
			}
			bool _2 = false;
			HotSpringFavorabilityRewardUI rewardUI = m_mainCtrl.m_rewardPool.Allocate(out _2);
			if (_2 && (bool)rewardUI.m_btn)
			{
				rewardUI.m_btn.OnClick.AddListener(() =>
				{
					OnRewardBtnClick(rewardUI.m_charId, null);
				});
			}
			rewardUI.RefreshUI(charId);
			Transform hudRoot = actor.m_normalSceneActor.HudRoot;
			SetLocalPosByWorldPos(rewardUI.transform as RectTransform, hudRoot.transform.position, HotSpringGameSceneTask.Instance.m_mainCamera);
		}
	}

	private void OnRewardBtnClick(int _1, List<BagItem> _1)
	{
		bool flag = GameStaticVar.gamePlayer._0024DxD(_1, 0, out var _2);
		bool flag2 = GameStaticVar.gamePlayer._0024DxD(_1, 1, out _2);
		bool flag3 = GameStaticVar.gamePlayer._0024DxD(_1, 2, out _2);
		if (flag)
		{
			OnGetRewardNetTask(_1, 0, _1);
		}
		else if (flag2)
		{
			OnGetRewardNetTask(_1, 1, _1);
		}
		else if (flag3)
		{
			OnGetRewardNetTask(_1, 2, _1);
		}
		else if (!_1.IsNullOrEmpty())
		{
			m_isBlockInput = true;
			ShowRewardUITask.StartUITask(_1, _1: false, () =>
			{
				m_isBlockInput = false;
				HotSpringGameUtil.UpdateRedPoint();
				StartUpdatePipeLine();
			});
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
	}

	private void OnGetRewardNetTask(int _1, int _1, List<BagItem> _1)
	{
		new HotSpringGetRoleFeelingRewardNetwork(_1, _1).Send((HotSpringGetRoleFeelingRewardNetwork hotSpringGetRoleFeelingRewardNetwork) =>
		{
			if (hotSpringGetRoleFeelingRewardNetwork.Result == 0)
			{
				if (_1 == null)
				{
					_1 = new List<BagItem>();
				}
				_1.AddRange(hotSpringGetRoleFeelingRewardNetwork.Rewards);
				OnRewardBtnClick(_1, _1);
			}
		});
	}

	private void OnLoadEnd()
	{
		HotSpringGameSceneTask.Instance.SetActive(_1: true);
		HotSpringGameSceneTask.Instance.RefreshActors(CharIdList);
		SpawnHeartUIForAllActors();
		RefreshActorRewardUI();
	}

	public static Vector3 GetCurrentTouchPosition()
	{
		return Input.GetTouch(0).position;
	}
}
