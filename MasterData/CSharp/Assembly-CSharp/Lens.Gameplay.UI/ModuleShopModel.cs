using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cinemachine;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.Utility;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleShopModel : UIModule
{
	private const string SCENE_PREFAB_PATH = "Program/UIScene/Shop/pre_shopScene_ui_01.prefab";

	private const string SCENE_NAME = "pre_shopScene_ui_01";

	private const int FIXED_NPC_MODEL_ID = 104002;

	private const int HERO_CONFIG_ID = 101003;

	private bool m_isFirstInit = true;

	private const string DEFAULT_IDLE_ANIM = "UIStoreLoop";

	private bool bNpcModLoaded;

	private GameObject _shopSceneGo;

	private Transform npcParent;

	private GameObject m_characterGo;

	private LuaTable charactorEntity;

	private LuaTable luaUIModelMgr;

	private int m_idleTime = 20;

	private int m_timerId;

	private int m_enterAnimTimerId;

	private bool m_isClosed;

	private bool m_IsOpenCutin;

	public Action OnModelLoaded;

	private EntityHandle m_entityHandle;

	private int m_entityId;

	private PlayableAnimator m_animator;

	public Transform cameraRoot { get; protected set; }

	public GameObject PreviewSceneGo => _shopSceneGo;

	public override void Created()
	{
		luaUIModelMgr = LuaShitManager.GetTable("L_UIModelMgr");
		bNpcModLoaded = false;
		m_isClosed = false;
		OpenShopScene();
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.EnterShopMove, PlayEnterShopAnim);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.ChangeTabMove, PlayChangeTabAnim);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.TouchMove, PlayTouchAnim);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.SpecialMove, PlaySpecialAnim);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyGoodsMove, PlaBuySuccessShopAnim);
	}

	public override void OnShow()
	{
		base.OnShow();
		if (!m_isClosed)
		{
			if (_shopSceneGo != null && (bool)_shopSceneGo)
			{
				UISceneManager.SetSceneVisible();
				CommonUtil.SetObjActive(_shopSceneGo, active: true);
			}
			else
			{
				UIManager.OpenCutin(1, 10);
				m_IsOpenCutin = true;
				OpenShopScene();
			}
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		if (m_timerId != 0)
		{
			TimerMgr.instance.Stop(m_timerId);
		}
		if (_shopSceneGo != null && (bool)_shopSceneGo)
		{
			CommonUtil.SetObjActive(_shopSceneGo, active: false);
		}
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (topPage != null && topPage.config.cutoutType != 0)
		{
			ClearModel();
		}
		if (m_IsOpenCutin)
		{
			UIManager.CloseCutin(10);
			m_IsOpenCutin = false;
		}
	}

	public void ClearModel()
	{
		StoreManager.GetStore<ShopStore>().m_shopModelLoaded = false;
		if (m_enterAnimTimerId != 0)
		{
			TimerMgr.instance.Stop(m_enterAnimTimerId);
			m_enterAnimTimerId = 0;
		}
		DisposeCharactorEntity();
		LuaTable luaTable = luaUIModelMgr;
		if (luaTable != null)
		{
			luaTable.DoAction("RecycleHeroEnvironment");
		}
		LuaTable luaTable2 = luaUIModelMgr;
		if (luaTable2 != null)
		{
			luaTable2.DoAction("RecycleHeroModel");
		}
		LuaTable luaTable3 = luaUIModelMgr;
		if (luaTable3 != null)
		{
			luaTable3.DoAction("RecycleViceHeroModel");
		}
		_shopSceneGo = null;
		npcParent = null;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_isClosed = true;
		ClearModel();
		UISceneManager.SetSceneVisible();
		AzurWorld.HUDMgr?.SetAllVisible(visible: true, "pageShopUI");
		if (m_timerId != 0)
		{
			TimerMgr.instance.Stop(m_timerId);
			m_timerId = 0;
		}
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.EnterShopMove, PlayEnterShopAnim);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.ChangeTabMove, PlayChangeTabAnim);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.TouchMove, PlayTouchAnim);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.SpecialMove, PlaySpecialAnim);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyGoodsMove, PlaBuySuccessShopAnim);
	}

	public override void Destroy()
	{
		m_isClosed = true;
		ClearModel();
		base.Destroy();
	}

	private void DisposeCharactorEntity()
	{
		if (m_entityId != 0)
		{
			EntityManager.ClearUIHeroEntityByConfigId(101003, m_entityId);
			m_entityId = 0;
		}
		m_entityHandle = null;
		m_animator = null;
		bNpcModLoaded = false;
	}

	private void OpenShopScene()
	{
		if (!m_isClosed)
		{
			UISceneManager.SetSceneVisible();
			LuaTable luaTable = luaUIModelMgr;
			if (luaTable != null)
			{
				luaTable.DoAction<string, Action<GameObject>>("LoadHeroScenePrefabAsync", GetScenePath(), OnSceneLoaded);
			}
		}
	}

	private string GetScenePath()
	{
		_ = AppConfigManager.IsMobilePlatform;
		return "Program/UIScene/Shop/pre_shopScene_ui_01.prefab";
	}

	private string GetSceneName()
	{
		return "pre_shopScene_ui_01";
	}

	private void OnSceneLoaded(GameObject go)
	{
		if (m_isClosed)
		{
			LuaTable luaTable = luaUIModelMgr;
			if (luaTable != null)
			{
				luaTable.DoAction("RecycleHeroEnvironment");
			}
			return;
		}
		if (go == null)
		{
			MJLog.LogError("场景加载失败: Program/UIScene/Shop/pre_shopScene_ui_01.prefab");
			return;
		}
		_shopSceneGo = go;
		Transform transform = go.transform.Find(GetSceneName());
		ChangeBg();
		if (transform == null)
		{
			MJLog.LogError("找不到场景节点: pre_shopScene_ui_01");
			return;
		}
		npcParent = transform.Find("NpcAnimRoot/NpcModelRoot");
		cameraRoot = transform.Find("petCameraPrepare");
		if (cameraRoot != null)
		{
			int priority = (CameraManager.mainCamera.gameObject.GetComponentInChildren<CinemachineBrain>().ActiveVirtualCamera as CinemachineVirtualCamera).Priority;
			cameraRoot.GetComponentInChildren<CinemachineVirtualCamera>().Priority = priority + 10;
			cameraRoot.ActiveTrans(isActive: true);
		}
		LoadUIEntity();
	}

	private void ChangeBg()
	{
		if (ResolutionUtility.CheckSuperWidthScreen() && !(_shopSceneGo == null))
		{
			Transform transform = _shopSceneGo.transform.Find(GetSceneName());
			Transform transform2 = transform.Find("BgRoot/AnimRoot_Pre/BgFullScreen_bg_ribbon");
			Transform transform3 = transform.Find("BgRoot/AnimRoot_Pre/BgFullScreen_bg");
			if (transform2 != null && transform3 != null)
			{
				transform2.SetActive(_active: true);
				transform3.SetActive(_active: false);
			}
		}
	}

	public List<string> GetAllAnimStateNames()
	{
		List<string> list = new List<string>();
		if (m_characterGo == null)
		{
			return list;
		}
		PlayableAnimator componentInChildren = m_characterGo.GetComponentInChildren<PlayableAnimator>();
		if (componentInChildren == null || componentInChildren.defaultAnimatorController == null)
		{
			return list;
		}
		foreach (AnimatorControllerLayer layer in componentInChildren.defaultAnimatorController.layers)
		{
			if (layer?.stateMachine != null)
			{
				CollectStateNames(layer.stateMachine, list);
			}
		}
		return list;
	}

	private static void CollectStateNames(StateMachine stateMachine, List<string> list)
	{
		if (stateMachine?.states == null)
		{
			return;
		}
		foreach (State state in stateMachine.states)
		{
			if (state != null && !string.IsNullOrEmpty(state.stateName) && !list.Contains(state.stateName))
			{
				list.Add(state.stateName);
			}
		}
		if (stateMachine.subStateMachines == null)
		{
			return;
		}
		foreach (StateMachine subStateMachine in stateMachine.subStateMachines)
		{
			CollectStateNames(subStateMachine, list);
		}
	}

	public void PlayAnim(string animName)
	{
		if (m_animator != null)
		{
			m_animator.Play(animName);
			SetIdleTimeCount();
			string voiceEventByAnimName = GetVoiceEventByAnimName(animName);
			if (voiceEventByAnimName != null)
			{
				LuaShitManager.L_HeroVoiceManager.DoAction("playHeroVoice", $"Play_VO_System_101003_{voiceEventByAnimName}");
			}
		}
	}

	private string GetVoiceEventByAnimName(string animName)
	{
		return animName switch
		{
			"UIStoreGreet" => "ShopEnter", 
			"UIStoreSPLoop1" => "ShopIdle1", 
			"UIStoreSPLoop2" => "ShopIdle2", 
			"UIStoreThank" => "ShopThanks", 
			"UIStoreInteract1" => "ShopPoke1", 
			"UIStoreInteract2" => "ShopPoke2", 
			_ => null, 
		};
	}

	private void CheckAllModelsLoaded()
	{
		if (m_isClosed || !bNpcModLoaded)
		{
			return;
		}
		if (m_IsOpenCutin)
		{
			UIManager.CloseCutin(10);
			m_IsOpenCutin = false;
		}
		else
		{
			UIManager.CloseCutin();
		}
		if (m_isFirstInit)
		{
			if (m_enterAnimTimerId != 0)
			{
				TimerMgr.instance.Stop(m_enterAnimTimerId);
			}
			m_enterAnimTimerId = TimerMgr.instance.Once((float _) =>
			{
				m_enterAnimTimerId = 0;
				if (!m_isClosed)
				{
					StoreManager.GetStore<ShopStore>().m_shopModelLoaded = true;
					npcParent.transform.SetActive(_active: true);
					EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.EnterShopMove);
					AudioManager.Play("Play_SFX_System_UI_Store_Open");
					m_isFirstInit = false;
				}
			}, 0.5f);
		}
		else
		{
			StoreManager.GetStore<ShopStore>().m_shopModelLoaded = true;
			npcParent.transform.SetActive(_active: true);
			PlayAnim("UIStoreLoop");
		}
	}

	private void PlayEnterShopAnim(EShopEvent id, VarList args)
	{
		PlayAnim("UIStoreGreet");
	}

	private void PlayChangeTabAnim(EShopEvent id, VarList args)
	{
		if (bNpcModLoaded && m_entityHandle != null && CheckCanPlayAnim())
		{
			PlayAnim("UIStoreChange");
		}
	}

	private void PlayTouchAnim(EShopEvent id, VarList args)
	{
		if (bNpcModLoaded && m_entityHandle != null && !CheckIsPlayPointAnim("UIStoreThank") && !CheckIsPlayPointAnim("UIStoreInteract"))
		{
			int num = UnityEngine.Random.Range(1, 3);
			string animName = $"UIStoreInteract{num}";
			PlayAnim(animName);
		}
	}

	private void PlaySpecialAnim(EShopEvent id, VarList args)
	{
		if (bNpcModLoaded && m_entityHandle != null && CheckCanPlayAnim())
		{
			int num = UnityEngine.Random.Range(1, 3);
			string animName = $"UIStoreSPLoop{num}";
			PlayAnim(animName);
		}
	}

	private void PlaBuySuccessShopAnim(EShopEvent id, VarList args)
	{
		PlayAnim("UIStoreThank");
	}

	private void SetIdleTimeCount()
	{
		if (m_timerId != 0)
		{
			TimerMgr.instance.Stop(m_timerId);
		}
		m_timerId = TimerMgr.instance.Once((float detalTime) =>
		{
			EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.SpecialMove);
		}, m_idleTime);
	}

	private bool CheckIsPlayPointAnim(string animName)
	{
		if (m_animator.GetCurrentAnimatorStateInfo(0).name.Contains(animName))
		{
			return true;
		}
		return false;
	}

	private bool CheckCanPlayAnim()
	{
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = m_animator.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.isLooping && currentAnimatorStateInfo.name == "UIStoreLoop")
		{
			return true;
		}
		return false;
	}

	public void LoadUIEntity()
	{
		if (m_isClosed)
		{
			return;
		}
		m_entityId = EntityManager.CreateUIHeroEntity(new EntityManager.CreateUIHeroEntityData
		{
			unitId = 104002,
			heroConfigId = 101003,
			name = 101003.ToString(),
			playerId = 0L,
			entityEntranceType = EUIEntityEntranceType.Shop,
			animatorType = AnimatorControllerType.UIPreview,
			modelPath = TDUnitTable.GetModelPath(104002)
		}, (EntityHandle entityHandle) =>
		{
			if (m_isClosed || m_entityId == 0)
			{
				if (entityHandle != null && entityHandle.IsValid())
				{
					EntityManager.ClearUIHeroEntityByConfigId(101003, entityHandle.entity.data.entityId);
				}
			}
			else
			{
				m_entityHandle = entityHandle;
				SetUIEntityData();
			}
		});
	}

	public void SetUIEntityData()
	{
		if (m_isClosed || m_entityHandle == null)
		{
			return;
		}
		if (cameraRoot != null)
		{
			CinemachineVirtualCamera componentInChildren = cameraRoot.GetComponentInChildren<CinemachineVirtualCamera>();
			if (componentInChildren != null)
			{
				componentInChildren.m_Lens.FieldOfView = 17f;
			}
		}
		BiologyAvatar biologyAvatar = GameUtil.GetModComponent(typeof(BiologyAvatar), m_entityHandle.entity.data.transform.gameObject) as BiologyAvatar;
		if (biologyAvatar != null)
		{
			biologyAvatar.isSync = true;
			biologyAvatar.magicaClothActive = false;
			biologyAvatar.UsePreviewLevel(EntityManager.GetUIEntityLodLevel(EUIEntityEntranceType.Shop));
		}
		if (npcParent != null && bind != null)
		{
			CharacterAnchorFit component = npcParent.GetComponent<CharacterAnchorFit>();
			if (component != null)
			{
				RectTransform component2 = bind.GetComponent<RectTransform>("npcModelHeadRoot");
				if (component2 != null)
				{
					component.followTrans = component2;
					component.deltaFollowY = 0f;
					component.SetModelHeight(biologyAvatar.halfHeight * 2f);
				}
			}
			m_entityHandle.entity.data.transform.SetParent(npcParent.transform);
			m_entityHandle.entity.data.SetLocalScale(new Vector3(1f, 1f, 1f));
			if (ResolutionUtility.CheckSuperWidthScreen())
			{
				m_entityHandle.entity.data.SetLocalPosition(new Vector3(-0.175f, 0.12f, -1.03f));
				m_entityHandle.entity.data.SetRotation(Quaternion.Euler(new Vector3(8.18f, -1.67f, 0f)));
			}
			else if (ResolutionUtility.CheckFoldScreen())
			{
				m_entityHandle.entity.data.SetLocalPosition(new Vector3(0.17f, 0.26f, -2.05f));
				m_entityHandle.entity.data.SetRotation(Quaternion.Euler(new Vector3(8.18f, 2.39f, 0f)));
			}
			else
			{
				m_entityHandle.entity.data.SetLocalPosition(new Vector3(0.315f, 0.19f, -2.25f));
				m_entityHandle.entity.data.SetRotation(Quaternion.Euler(new Vector3(8.18f, -1.67f, 0f)));
			}
			m_animator = m_entityHandle.entity.data.animator;
			m_animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			m_animator.updateMode = PlayableAnimator.UpdateMode.Normal;
			bNpcModLoaded = true;
			npcParent.transform.SetActive(_active: false);
			CheckAllModelsLoaded();
			OnModelLoaded?.Invoke();
		}
		else
		{
			DisposeCharactorEntity();
		}
	}
}
