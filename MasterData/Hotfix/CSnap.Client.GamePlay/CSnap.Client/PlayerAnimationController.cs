#define LOG_WARNING
using System.Collections.Generic;
using Animancer;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

[RequireComponent(typeof(HumanoidIKController))]
public class PlayerAnimationController : MonoBehaviour
{
	public AnimationDataSocket OwnerDataSocket;

	[Header("角色的动画状态机")]
	public HumanoidAnimationFSM humanoidAnimationFsm = new HumanoidAnimationFSM();

	[Header("旧动画资产引用")]
	public HumanoidAnimationScriptObject AnimationData;

	public SO_Anim_Human HumanAnimData;

	public SO_Anim_Ability abilityAnimData;

	[HideInInspector]
	private bool _isLocalPlayer;

	public bool isTick;

	private string humanAnimName;

	private bool _isLocalTeam;

	private string humanAnim3PName;

	private string humanSkillAnimName;

	private string overrideChaAnimName;

	private string overrideWeaponAnimName;

	private string overrideWeaponAndChaAnimName;

	private const string Anim3PSuffix = "_3P";

	public Entity OwnerEntity { get; set; }

	public World OwnerWorld { get; set; }

	public AnimancerComponent mAnimancerComponent => humanoidAnimationFsm.Parameter.AnimancerComponent;

	protected bool m_Paused { get; set; }

	public void InitBySocket(World world, Entity entity, AnimationDataSocket animationDataSocket, bool isLocalPlayer)
	{
		OwnerWorld = world;
		OwnerEntity = entity;
		OwnerDataSocket = animationDataSocket;
		humanoidAnimationFsm.Parameter.AnimDataInterface = animationDataSocket;
		_isLocalPlayer = isLocalPlayer;
	}

	public void InitHumanAnimConfig(string animName, string anim3PName, string skillAnimName, bool isLocalTeam)
	{
		_isLocalTeam = isLocalTeam;
		humanAnimName = animName;
		if (anim3PName.Equals(""))
		{
			humanAnim3PName = animName + "_3P";
		}
		else
		{
			humanAnim3PName = anim3PName;
		}
		humanSkillAnimName = skillAnimName;
	}

	public void InitOverrideAnimConfig(string _overrideChaAnimName, string _overrideWeaponAnimName, string _overrideWeaponAndChaAnimName)
	{
		overrideChaAnimName = _overrideChaAnimName;
		overrideWeaponAnimName = _overrideWeaponAnimName;
		overrideWeaponAndChaAnimName = _overrideWeaponAndChaAnimName;
	}

	public void OnStart()
	{
		GameObject owner = gameObject.transform.parent.gameObject;
		RoleAvatarInfoComponent component = OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		int avatarId = 0;
		if (component != null)
		{
			avatarId = (int)component.m_PlayerRoleId;
		}
		int playerSoundEffectIndex = AudioSetting.GetPlayerSoundEffectIndex(OwnerWorld, OwnerEntity);
		humanoidAnimationFsm.Parameter.Init(owner, OwnerWorld, OwnerEntity, avatarId, playerSoundEffectIndex);
		TryInitComponent(_isLocalPlayer);
		InitAnimation();
		humanoidAnimationFsm.Parameter.BaseLayer = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(1);
		humanoidAnimationFsm.Parameter.OverridableFullBodyMontageLayer_01 = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(2);
		humanoidAnimationFsm.Parameter.OverridableFullBodyMontageLayer_02 = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(3);
		humanoidAnimationFsm.Parameter.OverridableFullBodyMontageLayer_03 = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(4);
		humanoidAnimationFsm.Parameter.BaseLayerAdditive = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(5);
		humanoidAnimationFsm.Parameter.BaseLayerAdditive.IsAdditive = true;
		humanoidAnimationFsm.Parameter.UpperBodyLayer = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(6);
		humanoidAnimationFsm.Parameter.UpperBodyMontageLayer_01 = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(7);
		humanoidAnimationFsm.Parameter.UpperBodyMontageLayer_02 = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(8);
		humanoidAnimationFsm.Parameter.UpperBodyMontageLayer_03 = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(9);
		humanoidAnimationFsm.Parameter.UpperBodyLayerAdditive_01 = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(10);
		humanoidAnimationFsm.Parameter.UpperBodyLayerAdditive_01.IsAdditive = true;
		humanoidAnimationFsm.Parameter.UpperBodyLayerAdditive_02 = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(11);
		humanoidAnimationFsm.Parameter.UpperBodyLayerAdditive_02.IsAdditive = true;
		humanoidAnimationFsm.Parameter.UpperBodyLayerAdditive_03 = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(12);
		humanoidAnimationFsm.Parameter.UpperBodyLayerAdditive_03.IsAdditive = true;
		humanoidAnimationFsm.Parameter.FullBodyMontageLayer_01 = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(13);
		humanoidAnimationFsm.Parameter.FullBodyMontageLayer_02 = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(14);
		humanoidAnimationFsm.Parameter.FullBodyMontageLayer_03 = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(15);
		humanoidAnimationFsm.Parameter.FullBodyMontageAdditiveLayer_01 = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(16);
		humanoidAnimationFsm.Parameter.FullBodyMontageAdditiveLayer_01.IsAdditive = true;
		humanoidAnimationFsm.Parameter.FullBodyMontageAdditiveLayer_02 = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(17);
		humanoidAnimationFsm.Parameter.FullBodyMontageAdditiveLayer_02.IsAdditive = true;
		humanoidAnimationFsm.Parameter.FullBodyMontageAdditiveLayer_03 = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(18);
		humanoidAnimationFsm.Parameter.FullBodyMontageAdditiveLayer_03.IsAdditive = true;
		if (HumanAnimData.GetChaAnim().CharacterSpecificMask != null && HumanAnimData.GetChaAnim().CharacterSpecificAnim != null)
		{
			humanoidAnimationFsm.Parameter.CharacterSpecificMaskAdditiveLayer_01 = humanoidAnimationFsm.Parameter.AnimancerComponent.Layers.get_Item(19);
			humanoidAnimationFsm.Parameter.CharacterSpecificMaskAdditiveLayer_01.IsAdditive = true;
			humanoidAnimationFsm.Parameter.CharacterSpecificMaskAdditiveLayer_01.SetMask(HumanAnimData.GetChaAnim().CharacterSpecificMask);
			humanoidAnimationFsm.Parameter.CharacterSpecificMaskAdditiveLayer_01.Play(HumanAnimData.GetChaAnim().CharacterSpecificAnim);
		}
		humanoidAnimationFsm.Parameter.UpperBodyLayer.SetMask(HumanAnimData.GetChaAnim().UpperBodyMask);
		humanoidAnimationFsm.Parameter.UpperBodyLayerAdditive_01.SetMask(HumanAnimData.GetChaAnim().UpperBodyMask);
		humanoidAnimationFsm.Parameter.UpperBodyLayerAdditive_02.SetMask(HumanAnimData.GetChaAnim().UpperBodyMask);
		humanoidAnimationFsm.Parameter.UpperBodyLayerAdditive_03.SetMask(HumanAnimData.GetChaAnim().UpperBodyMask);
		humanoidAnimationFsm.Parameter.UpperBodyMontageLayer_01.SetMask(HumanAnimData.GetChaAnim().UpperBodyMask);
		humanoidAnimationFsm.Parameter.UpperBodyMontageLayer_02.SetMask(HumanAnimData.GetChaAnim().UpperBodyMask);
		humanoidAnimationFsm.Parameter.UpperBodyMontageLayer_03.SetMask(HumanAnimData.GetChaAnim().UpperBodyMask);
		HumanoidBaseLayerFSM humanoidBaseLayerFSM = new HumanoidBaseLayerFSM(OwnerWorld, OwnerEntity, humanoidAnimationFsm, humanoidAnimationFsm.Parameter);
		Dictionary<EHumanoidBaseLayerState, IState> states = new Dictionary<EHumanoidBaseLayerState, IState>
		{
			{
				EHumanoidBaseLayerState.BaseIdle,
				CommonObjectPool.Instance().GetOneObject<HumanoidIdleState>().Init(humanoidBaseLayerFSM)
			},
			{
				EHumanoidBaseLayerState.BaseIdleRotate,
				CommonObjectPool.Instance().GetOneObject<HumanoidIdleRotateState>().Init(humanoidBaseLayerFSM)
			},
			{
				EHumanoidBaseLayerState.BaseLocomotion,
				CommonObjectPool.Instance().GetOneObject<HumanoidLocomotionState>().Init(humanoidBaseLayerFSM)
			},
			{
				EHumanoidBaseLayerState.BaseLanding,
				CommonObjectPool.Instance().GetOneObject<HumanoidLandingState>().Init(humanoidBaseLayerFSM)
			},
			{
				EHumanoidBaseLayerState.BaseFalling,
				CommonObjectPool.Instance().GetOneObject<HumanoidFallingState>().Init(humanoidBaseLayerFSM)
			},
			{
				EHumanoidBaseLayerState.BaseRepel,
				CommonObjectPool.Instance().GetOneObject<HumanoidBaseLayerRepelState>().Init(humanoidBaseLayerFSM)
			},
			{
				EHumanoidBaseLayerState.BaseLocomotionStartState,
				CommonObjectPool.Instance().GetOneObject<HumanoidLocomotionStartState>().Init(humanoidBaseLayerFSM)
			},
			{
				EHumanoidBaseLayerState.BaseLocomotionStopState,
				CommonObjectPool.Instance().GetOneObject<HumanoidLocomotionStopState>().Init(humanoidBaseLayerFSM)
			},
			{
				EHumanoidBaseLayerState.Montage,
				CommonObjectPool.Instance().GetOneObject<HumanoidBaseLayerMontageSkillState>().Init(humanoidBaseLayerFSM)
			}
		};
		humanoidBaseLayerFSM.SetStates(states);
		HumanoidUpperBodyLayerFSM humanoidUpperBodyLayerFSM = new HumanoidUpperBodyLayerFSM(humanoidAnimationFsm, humanoidAnimationFsm.Parameter);
		Dictionary<EHumanoidUpperBodyLayerState, IState> states2 = new Dictionary<EHumanoidUpperBodyLayerState, IState>
		{
			{
				EHumanoidUpperBodyLayerState.None,
				CommonObjectPool.Instance().GetOneObject<HumanoidUpperBodyNoneState>().Init(humanoidUpperBodyLayerFSM)
			},
			{
				EHumanoidUpperBodyLayerState.ZoomAndFire,
				CommonObjectPool.Instance().GetOneObject<HumanoidUpperBodyFireAndZoomState>().Init(humanoidUpperBodyLayerFSM)
			},
			{
				EHumanoidUpperBodyLayerState.Reload,
				CommonObjectPool.Instance().GetOneObject<HumanoidUpperBodyReloadState>().Init(humanoidUpperBodyLayerFSM)
			},
			{
				EHumanoidUpperBodyLayerState.Switch,
				CommonObjectPool.Instance().GetOneObject<HumanoidUpperBodySwitchState>().Init(humanoidUpperBodyLayerFSM)
			},
			{
				EHumanoidUpperBodyLayerState.Montage,
				CommonObjectPool.Instance().GetOneObject<HumanoidUpperBodySkillState>().Init(humanoidUpperBodyLayerFSM)
			}
		};
		humanoidUpperBodyLayerFSM.SetStates(states2);
		HumanoidAdditiveUpperBodyLayerFSM humanoidAdditiveUpperBodyLayerFSM = new HumanoidAdditiveUpperBodyLayerFSM(humanoidAnimationFsm, humanoidAnimationFsm.Parameter);
		Dictionary<EHumanoidAdditiveUpperBodyLayerState, IState> states3 = new Dictionary<EHumanoidAdditiveUpperBodyLayerState, IState>
		{
			{
				EHumanoidAdditiveUpperBodyLayerState.None,
				CommonObjectPool.Instance().GetOneObject<HumanoidAdditiveUpperBodyNoneState>().Init(humanoidAdditiveUpperBodyLayerFSM)
			},
			{
				EHumanoidAdditiveUpperBodyLayerState.Rotate,
				CommonObjectPool.Instance().GetOneObject<HumanoidAdditiveUpperBodyRotateState>().Init(humanoidAdditiveUpperBodyLayerFSM)
			}
		};
		humanoidAdditiveUpperBodyLayerFSM.SetStates(states3);
		HumanoidFullBodyMontageLayerFSM humanoidFullBodyMontageLayerFSM = new HumanoidFullBodyMontageLayerFSM(humanoidAnimationFsm, humanoidAnimationFsm.Parameter);
		Dictionary<EHumanoidFullBodyMontageLayerState, IState> states4 = new Dictionary<EHumanoidFullBodyMontageLayerState, IState>
		{
			{
				EHumanoidFullBodyMontageLayerState.None,
				CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyMontageNoneState>().Init(humanoidFullBodyMontageLayerFSM)
			},
			{
				EHumanoidFullBodyMontageLayerState.Stun,
				CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyMontageStunState>().Init(humanoidFullBodyMontageLayerFSM)
			},
			{
				EHumanoidFullBodyMontageLayerState.Resurrected,
				CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyMontageResurrectedState>().Init(humanoidFullBodyMontageLayerFSM)
			},
			{
				EHumanoidFullBodyMontageLayerState.Death,
				CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyMontageDeathState>().Init(humanoidFullBodyMontageLayerFSM)
			},
			{
				EHumanoidFullBodyMontageLayerState.Montage,
				CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyMontageSkillState>().Init(humanoidFullBodyMontageLayerFSM)
			},
			{
				EHumanoidFullBodyMontageLayerState.Vault,
				CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyMontageVaultState>().Init(humanoidFullBodyMontageLayerFSM)
			}
		};
		humanoidFullBodyMontageLayerFSM.SetStates(states4);
		humanoidAnimationFsm.AddStateSyncMachine(EAnimationLayerFSMType.Base, humanoidBaseLayerFSM);
		humanoidAnimationFsm.AddStateSyncMachine(EAnimationLayerFSMType.UpperBody, humanoidUpperBodyLayerFSM);
		humanoidAnimationFsm.AddStateSyncMachine(EAnimationLayerFSMType.AdditiveUpperBody, humanoidAdditiveUpperBodyLayerFSM);
		humanoidAnimationFsm.AddStateSyncMachine(EAnimationLayerFSMType.FullBody, humanoidFullBodyMontageLayerFSM);
		humanoidAnimationFsm.Start(EAnimDataUpdateType.UpdateRole);
		isTick = true;
	}

	private void OnEnable()
	{
		AnimancerComponent component = gameObject.GetComponent<AnimancerComponent>();
		if (component != null && component.Animator != null)
		{
			component.enabled = true;
			component.Animator.applyRootMotion = false;
		}
	}

	public virtual void PauseAnimation()
	{
		if (isTick)
		{
			m_Paused = true;
			humanoidAnimationFsm.Parameter.AnimancerComponent.Playable.Speed = 0f;
			humanoidAnimationFsm.Parameter.AnimancerComponent.Animator.speed = 0f;
		}
	}

	public virtual void ResumeAnimation()
	{
		if (isTick)
		{
			m_Paused = false;
			humanoidAnimationFsm.Parameter.AnimancerComponent.Playable.Speed = 1f;
			humanoidAnimationFsm.Parameter.AnimancerComponent.Animator.speed = 1f;
			humanoidAnimationFsm.UpdateAnimationData(EAnimDataUpdateType.UpdateRole, EAnimURO.LOD0_AlwaysUpdate, isFirstTime: true);
			humanoidAnimationFsm.MonoUpdateAnimationData(0f, isFirstTime: true);
		}
	}

	private void RefreshTimeScale(float timeScale = -1f)
	{
		if (timeScale < 0f)
		{
			timeScale = humanoidAnimationFsm.Parameter.AnimDataInterface.GetAnimTimeScale();
		}
		humanoidAnimationFsm.Parameter.AnimTimeScale = timeScale;
		humanoidAnimationFsm.Parameter.AnimancerComponent.Playable.Speed = humanoidAnimationFsm.Parameter.AnimTimeScale;
	}

	public void OnStop()
	{
		isTick = false;
		Clear();
	}

	private void Clear()
	{
		ShutDown();
	}

	public void ShutDown()
	{
		humanoidAnimationFsm.ShutDown();
	}

	private void TryInitComponent(bool isLocalPlayer)
	{
		AnimancerComponent component = gameObject.GetComponent<AnimancerComponent>();
		component.enabled = true;
		if (component != null && component.Animator != null)
		{
			component.Animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
		}
		humanoidAnimationFsm.Parameter.AnimancerComponent = component;
		BoneLeanController boneLeanController = gameObject.GetComponent<BoneLeanController>();
		if (boneLeanController == null)
		{
			boneLeanController = gameObject.AddComponent<BoneLeanController>();
			Debug.LogError($"{gameObject}身上未找到boneLeanController，请检查prefab！");
		}
		humanoidAnimationFsm.BoneLeanController = boneLeanController;
		HumanoidIKController component2 = gameObject.GetComponent<HumanoidIKController>();
		if (component2 != null)
		{
			component2.enabled = false;
		}
		if (!(component == null))
		{
			_ = component2 == null;
		}
	}

	private void OnDestroy()
	{
		isTick = false;
	}

	public void OnMonoUpdate(float deltaTime, bool lowUpdateRateEnabled = false)
	{
		if (!isTick || m_Paused)
		{
			return;
		}
		if (lowUpdateRateEnabled)
		{
			RefreshTimeScale(1f);
			humanoidAnimationFsm.Parameter.AnimancerComponent.Playable.PauseGraph();
			if (deltaTime > 0f)
			{
				OnUpdateFsm(deltaTime);
				humanoidAnimationFsm.Parameter.AnimancerComponent.Evaluate(deltaTime);
			}
		}
		else
		{
			RefreshTimeScale();
			humanoidAnimationFsm.Parameter.AnimancerComponent.Playable.UnpauseGraph();
			OnUpdateFsm(deltaTime);
		}
	}

	private void OnUpdateFsm(float deltaTime)
	{
		humanoidAnimationFsm.Update(deltaTime);
		bool boneLearnEnabled = true;
		if (OwnerEntity.GetEntityActor<IEntityActor>() is IDepthTest depthTest)
		{
			boneLearnEnabled = depthTest.DepthTestResult;
		}
		humanoidAnimationFsm.BoneLeanController?.OnMonoUpdate(deltaTime, boneLearnEnabled);
	}

	public void MonoUpdateAnimationJob(float deltaTime, EAnimDataUpdateType animDataUpdateType, EAnimURO eAnimURO = EAnimURO.LOD0_AlwaysUpdate)
	{
		if (isTick && !m_Paused)
		{
			humanoidAnimationFsm.MonoUpdateAnimationJob(deltaTime, animDataUpdateType, eAnimURO);
		}
	}

	private void InitAnimation()
	{
		AnimationData = AssetFacade4Battle.LoadAsset<HumanoidAnimationScriptObject>("SO_PlayerAnimationData");
		humanoidAnimationFsm.Parameter.AnimationData = AnimationData;
		humanoidAnimationFsm.Parameter.bUseLowLevelAnim = false;
		if (_isLocalTeam)
		{
			HumanAnimData = AssetFacade4Battle.LoadAsset<SO_Anim_Human>(humanAnimName);
		}
		else
		{
			HumanAnimData = AssetFacade4Battle.LoadAsset<SO_Anim_Human>(humanAnim3PName);
			if (HumanAnimData == null)
			{
				HumanAnimData = AssetFacade4Battle.LoadAsset<SO_Anim_Human>(humanAnimName);
			}
			else
			{
				humanoidAnimationFsm.Parameter.bUseLowLevelAnim = true;
			}
		}
		abilityAnimData = AssetFacade4Battle.LoadAsset<SO_Anim_Ability>(humanSkillAnimName);
		SO_Anim_Human sO_Anim_Human = ScriptableObject.CreateInstance<SO_Anim_Human>();
		sO_Anim_Human.roleCommonAnimConfig = ScriptableObject.CreateInstance<SO_Anim_RoleCommon>();
		sO_Anim_Human.Anims.ChaAnim.UpperBodyMask = HumanAnimData.Anims.ChaAnim.UpperBodyMask;
		if (!string.IsNullOrEmpty(overrideWeaponAnimName) || !string.IsNullOrEmpty(overrideChaAnimName) || !string.IsNullOrEmpty(overrideWeaponAndChaAnimName))
		{
			if (!string.IsNullOrEmpty(overrideChaAnimName))
			{
				SO_Anim_Character sO_Anim_Character = AssetFacade4Battle.LoadAsset<SO_Anim_Character>(overrideChaAnimName);
				if (sO_Anim_Character != null)
				{
					AnimInfoUtil.CopyChaAnim(sO_Anim_Character.Anims, ref sO_Anim_Human.Anims.ChaAnim);
				}
			}
			if (!string.IsNullOrEmpty(overrideWeaponAnimName))
			{
				SO_Anim_Weapon sO_Anim_Weapon = AssetFacade4Battle.LoadAsset<SO_Anim_Weapon>(overrideWeaponAnimName);
				if (sO_Anim_Weapon != null)
				{
					AnimInfoUtil.CopyWeaponAnim(sO_Anim_Weapon.Anims, ref sO_Anim_Human.Anims.WeaponAnim);
				}
			}
			if (!string.IsNullOrEmpty(overrideWeaponAndChaAnimName))
			{
				SO_Anim_WeaponAndCha sO_Anim_WeaponAndCha = AssetFacade4Battle.LoadAsset<SO_Anim_WeaponAndCha>(overrideWeaponAndChaAnimName);
				if (sO_Anim_WeaponAndCha != null)
				{
					AnimInfoUtil.CopyWeaponAndChaAnim(sO_Anim_WeaponAndCha.Anims, ref sO_Anim_Human.Anims.WeaponAndChaAnim);
				}
			}
		}
		AnimInfoUtil.CopySORoleCommonAnim(HumanAnimData.roleCommonAnimConfig, sO_Anim_Human.roleCommonAnimConfig);
		AnimInfoUtil.CopyChaAnim(HumanAnimData.GetChaAnim(), ref sO_Anim_Human.Anims.ChaAnim);
		AnimInfoUtil.CopyWeaponAnim(HumanAnimData.GetWeaponAnim(), ref sO_Anim_Human.Anims.WeaponAnim);
		AnimInfoUtil.CopyWeaponAndChaAnim(HumanAnimData.GetWeaponAndChaAnim(), ref sO_Anim_Human.Anims.WeaponAndChaAnim);
		HumanAnimData = sO_Anim_Human;
		humanoidAnimationFsm.Parameter.HumanAnimData = HumanAnimData;
		humanoidAnimationFsm.Parameter.AbilityAnimData = abilityAnimData;
		if (HumanAnimData != null && HumanAnimData.roleCommonAnimConfig != null)
		{
			humanoidAnimationFsm.Parameter.Config = HumanAnimData.roleCommonAnimConfig.ControllerConfig;
		}
	}

	public byte PlayMontage(MontageInfo montageInfo)
	{
		if (!isTick)
		{
			return 0;
		}
		if (!humanoidAnimationFsm.Parameter.bIsDead)
		{
			return humanoidAnimationFsm.PlayMontage(montageInfo.AbilityName, montageInfo.OverrideAnimLayer, montageInfo.Speed, montageInfo.AbilityId);
		}
		Log.Warning($"[PlayerAnimationController]{humanoidAnimationFsm.Parameter.Owner} try play montage {montageInfo.AbilityName} failed,entity is dead");
		return 0;
	}

	public string GetCurrentMontageNameByLayer(ERoleAnimLayer OverrideAnimLayer)
	{
		return humanoidAnimationFsm.GetCurrentMontageNameByLayer(OverrideAnimLayer);
	}

	public void ClearLayerState()
	{
		if (isTick)
		{
			humanoidAnimationFsm.ClearLayerState();
		}
	}

	public void OnWeaponFire(ECurrentFrameShotType weaponFireType)
	{
		if (isTick)
		{
			humanoidAnimationFsm.OnWeaponFire(weaponFireType);
		}
	}

	public void OnRespawn()
	{
		if (isTick)
		{
			humanoidAnimationFsm.OnRespawn();
		}
	}

	public void OnEnterJump()
	{
		if (isTick)
		{
			humanoidAnimationFsm.OnEnterJump();
		}
	}
}
