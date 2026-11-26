using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Timeline;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Scenario;

public class ScenarioStage
{
	private WorldNpc actorMain;

	private bool m_cameraSwitched;

	private const string IdleState = "Idle";

	private string m_currentAnim;

	private bool m_allPartsLoaded;

	public readonly Vector3 bornPos_60001 = new Vector3(623.55f, 226.27f, -39.19f);

	public readonly Vector3 bornPos_60002 = new Vector3(50.72f, 101.03f, 39.98f);

	public readonly Quaternion bornRot_60001 = Quaternion.Euler(new Vector3(0f, 93f, 0f));

	public readonly Quaternion bornRot_60002 = Quaternion.Euler(new Vector3(0f, 49.95f, 0f));

	private const string TimelineStateConfigPath = "UI/Event/timeline_pat_stateMachine.asset";

	private const string TimelinePath = "Timeline/UI/Event/pat";

	private const string TimelineInitState = "idle";

	private TimelineModule timelineModule;

	public int SceneID
	{
		get
		{
			TDGameEventsCul data = TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetData(AzurWorld.scenarioManager.RuntimeData.ActivityID);
			if (data != null)
			{
				return data.sceneID;
			}
			return 0;
		}
	}

	public int SpawnerId
	{
		get
		{
			TDGameEventsCul data = TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetData(AzurWorld.scenarioManager.RuntimeData.ActivityID);
			if (data != null)
			{
				return data.spawner;
			}
			return 0;
		}
	}

	public bool IsReady
	{
		get
		{
			if (timelineModule == null)
			{
				if (actorMain == null)
				{
					return false;
				}
				if (!(actorMain.WorldInstance is NpcEntity npcEntity))
				{
					return false;
				}
				if (!npcEntity.IsValid() || !m_allPartsLoaded)
				{
					return false;
				}
				return true;
			}
			return timelineModule.IsInitialized;
		}
	}

	public void Initial()
	{
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60001)
		{
			Initial_3C();
		}
		else
		{
			Initial_Timeline();
		}
		AzurWorld.Instance.SetNodeVisible("[Node-Player]", visible: false, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
		AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", visible: false, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
		AzurWorld.HUDMgr.SetAllVisible(visible: false, "ScenarioStage");
	}

	public void Destroy()
	{
		Destroy_3C();
		Destroy_Timeline();
		AzurWorld.Instance.SetNodeVisible("[Node-Player]", visible: true, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
		AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", visible: true, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
		AzurWorld.HUDMgr.SetAllVisible(visible: true, "ScenarioStage");
	}

	public void Play(string timelineState)
	{
		if (timelineModule != null)
		{
			timelineModule.Play(timelineState);
		}
		else if (actorMain?.WorldInstance is NpcEntity npcEntity)
		{
			m_currentAnim = timelineState;
			npcEntity.data.animator.CrossFade(timelineState);
		}
	}

	public string GetCurState()
	{
		if (timelineModule != null)
		{
			return timelineModule.CurState;
		}
		return m_currentAnim;
	}

	public void SetVisible(bool visible)
	{
		if (timelineModule != null)
		{
			timelineModule.SetVisible(visible, visible);
		}
	}

	private void Initial_3C()
	{
		Reset();
		CreateActor();
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitGameObjectChange);
	}

	private void Destroy_3C()
	{
		UnloadVirtualCamera();
		Reset();
	}

	private void Reset()
	{
		UnregisterStateNotify();
		if (actorMain?.WorldInstance is NpcEntity { biologyAvatar: { } biologyAvatar })
		{
			biologyAvatar.RemoveAllPartUpdateListener(OnAllPartsLoaded);
		}
		m_allPartsLoaded = false;
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitGameObjectChange);
		DestroyActor();
	}

	private void CreateActor()
	{
		if (actorMain != null)
		{
			DestroyActor();
		}
		WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
		worldUnitCreateData.worldmapId = 0;
		worldUnitCreateData.spawnerId = SpawnerId;
		worldUnitCreateData.blueprintId = 0;
		worldUnitCreateData.pos = bornPos_60001;
		worldUnitCreateData.rot = bornRot_60001;
		worldUnitCreateData.alwaysShow = true;
		actorMain = AzurWorld.worldNpcMgr.CreateDynamicNpc(worldUnitCreateData);
		_ = actorMain;
	}

	private void OnWorldUnitGameObjectChange(EWorldObjectEvent id, VarList args)
	{
		if (actorMain != null)
		{
			ulong num = args.GetUlong(0);
			bool flag = args.GetBool(2);
			if (num == actorMain.id && flag && actorMain.WorldInstance is NpcEntity npcEntity)
			{
				EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitGameObjectChange);
				OnActorCreated(npcEntity);
			}
		}
	}

	private void OnActorCreated(NpcEntity npcEntity)
	{
		npcEntity.data.characterControlProperty.applyGravity = false;
		npcEntity.data.characterControlProperty.SetFlyWaterCheck(check: false);
		if (ModelManager.EnableIk)
		{
			npcEntity.data.characterControlProperty.SetLookAtControllerEnable(isEnable: false);
			npcEntity.data.characterControlProperty.lookAtController.StopLookingTarget(0f);
			npcEntity.data.characterControlProperty.lookAtController.enabled = false;
		}
		npcEntity.characterMovement.SetCMovementLod(EcMovementLod.CloseAll);
		npcEntity.characterMovement.constrainToGround = false;
		npcEntity.characterMovement.enabled = false;
		npcEntity.data.animator.SetBool(AnimParamHash.OnGround, value: true);
		npcEntity.SetColliderActive(active: false);
		LoadVirtualCamera(npcEntity);
		npcEntity.model.agentProxy.Get<RenderBevAgent>()?.ApplyFade(1f, ERenderLayer.Timeline);
		npcEntity.biologyAvatar?.AddAllPartUpdateListener(OnAllPartsLoaded);
		SwitchToWorldAnimator(npcEntity);
	}

	private void OnAllPartsLoaded()
	{
		m_allPartsLoaded = true;
	}

	private void SwitchToWorldAnimator(NpcEntity npcEntity)
	{
		TDUnit unitConfig = npcEntity.data.unitConfig;
		if (unitConfig == null || unitConfig.animatorConfig == null)
		{
			npcEntity.data.animator.CrossFade("Idle");
			return;
		}
		int num = 1;
		if (num >= unitConfig.animatorConfig.Length)
		{
			npcEntity.data.animator.CrossFade("Idle");
			return;
		}
		string text = unitConfig.animatorConfig[num];
		if (!AzurAssets.CheckLocationValid(text))
		{
			npcEntity.data.animator.CrossFade("Idle");
			return;
		}
		long controllerHash = text.GetHashCode();
		int entityId = npcEntity.data.entityId;
		PreloadAnimatorData preloadData = new PreloadAnimatorData(text);
		AnimatorControllerManager.Store(entityId, preloadData, () =>
		{
			if (npcEntity != null && npcEntity.IsValid())
			{
				AnimatorController animatorController = AnimatorControllerManager.Get(controllerHash);
				if (animatorController == null)
				{
					npcEntity.data.animator.CrossFade("Idle");
				}
				else
				{
					npcEntity.data.animator.SetControllerHash(controllerHash);
					npcEntity.data.animator.defaultAnimatorController = animatorController;
					RegisterStateNotify(npcEntity);
					m_currentAnim = "Idle";
					npcEntity.data.animator.CrossFade("Idle");
				}
			}
		}, loadAllClip: false);
	}

	private void RegisterStateNotify(NpcEntity npcEntity)
	{
		npcEntity.data.animator.stateNotify.Add(OnStateNotify);
	}

	private void UnregisterStateNotify()
	{
		if (actorMain?.WorldInstance is NpcEntity npcEntity)
		{
			npcEntity.data.animator.stateNotify.Remove(OnStateNotify);
		}
	}

	private void OnStateNotify(int layer, StateNotifyType notifyType, string stateName)
	{
		if (layer == 0 && notifyType == StateNotifyType.Complete && !(stateName == "Idle") && stateName == m_currentAnim && actorMain?.WorldInstance is NpcEntity npcEntity)
		{
			m_currentAnim = "Idle";
			npcEntity.data.animator.CrossFade("Idle");
		}
	}

	private void LoadVirtualCamera(NpcEntity npcEntity)
	{
		if (!m_cameraSwitched)
		{
			npcEntity.data.characterControlProperty.SetLookAtControllerEnable(isEnable: false);
			CameraManager.ActivateTactics(ECameraType.Customize, CinemachineBlendDefinition.Style.EaseIn, 1);
			(CameraManager.GetTactics(ECameraType.Customize) as CustomizeCameraTacticsManager)?.SetNpcData(npcEntity.GetTransform(), new Vector3(0.03f, 1.35f, -1f), 179f, 0f, isHorizontal: true);
			m_cameraSwitched = true;
		}
	}

	private void UnloadVirtualCamera()
	{
		if (m_cameraSwitched)
		{
			if (actorMain?.WorldInstance is NpcEntity npcEntity)
			{
				npcEntity.data.characterControlProperty.SetLookAtControllerEnable(isEnable: true);
			}
			CameraManager.PlaySetBlend(CinemachineBlendDefinition.Style.Custom, 1000);
			CameraManager.DeactivateTactics(ECameraType.Customize);
			m_cameraSwitched = false;
		}
	}

	private void DestroyActor()
	{
		if (actorMain != null)
		{
			AzurWorld.worldNpcMgr.RemoveDynamicNpc(actorMain);
			actorMain = null;
		}
	}

	private void Initial_Timeline()
	{
		if (timelineModule == null || !timelineModule.IsInitialized)
		{
			_ = AzurWorld.scenarioManager.RuntimeData.ActivityID;
			timelineModule = new TimelineModule();
			timelineModule.InitTimeline(new InitLoadParams
			{
				StateConfigPath = "UI/Event/timeline_pat_stateMachine.asset",
				TimelinePath = "Timeline/UI/Event/pat",
				InitState = "idle",
				MainActor = new ActorLoadSpec
				{
					AssetType = EAssetType.Actor,
					HeroConfigId = AzurWorld.scenarioManager.RuntimeData.RoleID,
					ClothingId = AzurWorld.scenarioManager.RuntimeData.RoleID
				}
			}, () =>
			{
				timelineModule.TimelineObj.transform.position = bornPos_60002;
				timelineModule.TimelineObj.transform.rotation = bornRot_60002;
			});
		}
	}

	private void Destroy_Timeline()
	{
		timelineModule?.Destroy();
		timelineModule = null;
	}
}
