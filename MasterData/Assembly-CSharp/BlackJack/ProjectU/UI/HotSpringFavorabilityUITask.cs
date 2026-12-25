using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HotSpringFavorabilityUITask(string p1) : UITask(typeof(HotSpringFavorabilityUITask).Name)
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

	private List<int> CharIdList => GameStaticVar.gamePlayer._0024vde().TotalRoleList;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HotSpringFavorabilityUITask StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(HotSpringFavorabilityUITask).Name);
		HotSpringGameSceneTask.ShowScene(null);
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2) as HotSpringFavorabilityUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.GlobalFingerClick, OnFingerClick);
		base.OnPause();
	}

	protected override void OnStop()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.GlobalFingerClick, OnFingerClick);
		HotSpringGameSceneTask.HideScene(p1: true);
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
		Singleton<EventManager>.Instance._0024wob(EventID.HotSpringGameRewardUpgrade, RefreshActorRewardUI);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		Singleton<EventManager>.Instance._0024Yob(EventID.HotSpringGameRewardUpgrade, RefreshActorRewardUI);
	}

	protected override void UpdateView()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			RefreshActorRewardUI();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
		m_isBlockInput = false;
		m_isLoadedScene = false;
		Singleton<EventManager>.Instance._0024wob(EventID.GlobalFingerClick, OnFingerClick);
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

	private void OnBackBtnClick(UIControllerBase p1)
	{
		HandleReturn(p1: true);
	}

	private void HandleReturn(bool p1)
	{
		Action p2 = () =>
		{
			HotSpringGameSceneTask.HideScene(p1);
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(FestivalSpUITask).Name);
			if (uITaskBase != null)
			{
				((FestivalSpUITask)uITaskBase).SetSceneActive(p1: true);
			}
			ReturnPrevUITask();
			if (p1)
			{
				Stop();
			}
			else
			{
				Pause();
			}
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		};
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(p2);
	}

	private void SetLocalPosByWorldPos(RectTransform p1, Vector3 p2, Camera p3)
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransform component = p1.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
		Vector3 position = p3.WorldToViewportPoint(p2);
		position.z = component.anchoredPosition3D.z;
		Vector3 position2 = uiSceneGroup1Camera.ViewportToWorldPoint(position);
		p1.position = position2;
		p1.localScale = Vector3.one;
	}

	private void SpawnHeartUIForAllActors()
	{
		m_mainCtrl.m_heartPool.Deactive();
		foreach (int charId in CharIdList)
		{
			SpawnHeartUIForActor(charId);
		}
	}

	private void SpawnHeartUIForActor(int p1)
	{
		HotSpringGameActor actor = HotSpringGameSceneTask.Instance.GetActor(p1);
		if (!actor)
		{
			Debug.LogError($"actor is null charId:{p1}");
			return;
		}
		int num = 0;
		num = GameStaticVar.gamePlayer._0024gYd(p1)?.Feeling ?? 0;
		bool p2 = false;
		HotSpringFavorabilityHeartUI hotSpringFavorabilityHeartUI = m_mainCtrl.m_heartPool.Allocate(out p2);
		if (p2 && (bool)hotSpringFavorabilityHeartUI.m_btn)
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
		hotSpringFavorabilityHeartUI.RefreshUI(num, p1);
		Transform heatUIRoot = actor.HeatUIRoot;
		SetLocalPosByWorldPos(hotSpringFavorabilityHeartUI.transform as RectTransform, heatUIRoot.transform.position, HotSpringGameSceneTask.Instance.m_mainCamera);
	}

	private void RefreshActorRewardUI()
	{
		m_mainCtrl.m_rewardPool.Deactive();
		foreach (int charId in CharIdList)
		{
			if (!GameStaticVar.gamePlayer._0024xde(charId, 0, out var p) && !GameStaticVar.gamePlayer._0024xde(charId, 1, out p) && !GameStaticVar.gamePlayer._0024xde(charId, 2, out p))
			{
				continue;
			}
			HotSpringGameActor actor = HotSpringGameSceneTask.Instance.GetActor(charId);
			if (!actor)
			{
				Debug.LogError($"actor is null charId:{charId}");
				break;
			}
			bool p2 = false;
			HotSpringFavorabilityRewardUI rewardUI = m_mainCtrl.m_rewardPool.Allocate(out p2);
			if (p2 && (bool)rewardUI.m_btn)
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

	private void OnRewardBtnClick(int p1, List<BagItem> p2)
	{
		bool flag = GameStaticVar.gamePlayer._0024xde(p1, 0, out var p3);
		bool flag2 = GameStaticVar.gamePlayer._0024xde(p1, 1, out p3);
		bool flag3 = GameStaticVar.gamePlayer._0024xde(p1, 2, out p3);
		if (flag)
		{
			OnGetRewardNetTask(p1, 0, p2);
		}
		else if (flag2)
		{
			OnGetRewardNetTask(p1, 1, p2);
		}
		else if (flag3)
		{
			OnGetRewardNetTask(p1, 2, p2);
		}
		else if (!p2.IsNullOrEmpty())
		{
			m_isBlockInput = true;
			ShowRewardUITask.StartUITask(p2, p2: false, () =>
			{
				m_isBlockInput = false;
				HotSpringGameUtil.UpdateRedPoint();
				StartUpdatePipeLine();
			});
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
		}
	}

	private void OnGetRewardNetTask(int p1, int p2, List<BagItem> p3)
	{
		new HotSpringGetRoleFeelingRewardNetwork(p1, p2).Send((HotSpringGetRoleFeelingRewardNetwork hotSpringGetRoleFeelingRewardNetwork) =>
		{
			if (hotSpringGetRoleFeelingRewardNetwork.Result == 0)
			{
				if (p3 == null)
				{
					p3 = new List<BagItem>();
				}
				p3.AddRange(hotSpringGetRoleFeelingRewardNetwork.Rewards);
				OnRewardBtnClick(p1, p3);
			}
		});
	}

	private void OnLoadEnd()
	{
		HotSpringGameSceneTask.Instance.SetActive(p1: true);
		HotSpringGameSceneTask.Instance.RefreshActors(CharIdList);
		SpawnHeartUIForAllActors();
		RefreshActorRewardUI();
	}

	public static Vector3 GetCurrentTouchPosition()
	{
		return Input.mousePosition;
	}
}
