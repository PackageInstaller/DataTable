using System.Collections.Generic;
using Animancer;
using CSnap.Core;
using CustomGamePlay;
using DG.Tweening;
using FluxEnum;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class MonsterDismembermentLogicSocket : MonsterBaseLogicSocket
{
	private SkinnedMeshRendererHelper _rendererHelper;

	private FormStateMgr _formStateMgr;

	private List<StateCondition> stateConditions;

	private bool IsLoadMeshComplete;

	private GameObject TempWeaponVfx;

	private List<long> bodyPartPendingDestroyedEffectList = new List<long>();

	private List<long> bodyPartDestroyedLoopingEffectList = new List<long>();

	private long collapseEffect;

	private List<EFireColliderHardness> pendingDestroyedPartList = new List<EFireColliderHardness>();

	private static readonly EFireColliderHardness[] CollapsePartList = new EFireColliderHardness[5]
	{
		EFireColliderHardness.LeftArm,
		EFireColliderHardness.RightArm,
		EFireColliderHardness.LeftLeg,
		EFireColliderHardness.RightLeg,
		EFireColliderHardness.Head
	};

	public void OnMeshLoadComplete(MonsterMeshLoader meshloader)
	{
		if (Entity.GetComponent<MonsterInfoComponent, Game>().TypeInfo.MonsterFormMask > 0)
		{
			_rendererHelper = meshloader.AvatarMesh.GetComponent<SkinnedMeshRendererHelper>();
			if (_rendererHelper != null)
			{
				_rendererHelper.OnInit();
			}
		}
		FormStateMgrStart();
		InitializeNormalBodyPart();
		IsLoadMeshComplete = true;
	}

	protected override void OnInit()
	{
		if (Entity.GetComponent<MonsterInfoComponent>().TypeInfo.MonsterFormMask > 0)
		{
			_formStateMgr = CommonObjectPool.Instance().GetOneObject<FormStateMgr>();
			_formStateMgr.SetStates(this);
			InitializeStateConditions();
		}
		IsLoadMeshComplete = false;
	}

	protected override void OnShutDown()
	{
		IsLoadMeshComplete = false;
		if (TempWeaponVfx != null)
		{
			Object.Destroy(TempWeaponVfx);
			TempWeaponVfx = null;
		}
		if (collapseEffect > 0)
		{
			VFXUtils.DeSpawnVFX(World, collapseEffect);
			collapseEffect = -1L;
		}
		foreach (long bodyPartPendingDestroyedEffect in bodyPartPendingDestroyedEffectList)
		{
			if (bodyPartPendingDestroyedEffect > 0)
			{
				VFXUtils.DeSpawnVFX(World, bodyPartPendingDestroyedEffect);
			}
		}
		bodyPartPendingDestroyedEffectList.Clear();
		for (int i = 0; i < bodyPartDestroyedLoopingEffectList.Count; i++)
		{
			bodyPartDestroyedLoopingEffectList.get_Item(i);
			VFXUtils.DeSpawnVFX(World, bodyPartDestroyedLoopingEffectList.get_Item(i));
			bodyPartDestroyedLoopingEffectList.set_Item(i, -1L);
		}
		bodyPartDestroyedLoopingEffectList.Clear();
		pendingDestroyedPartList.Clear();
		if (_formStateMgr != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref _formStateMgr);
			_formStateMgr = null;
		}
		if (stateConditions != null)
		{
			stateConditions.Clear();
			stateConditions = null;
		}
		if (_rendererHelper != null)
		{
			_rendererHelper.OnReset();
			_rendererHelper = null;
		}
	}

	private void InitializeStateConditions()
	{
		float leftLegHealth = 0f;
		float rightLegHealth = 0f;
		float leftArmHealth = 0f;
		float rightArmHealth = 0f;
		float extraHealth = 0f;
		MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent>();
		if ((component.TypeInfo.MonsterFormMask & 0x40) != 0)
		{
			leftLegHealth = GamePlayStaticUtils.GetFinalPropertyValue(World, Entity.ID, EPropertyEnum.LeftLegHealth, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
		}
		if ((component.TypeInfo.MonsterFormMask & 0x80) != 0)
		{
			rightLegHealth = GamePlayStaticUtils.GetFinalPropertyValue(World, Entity.ID, EPropertyEnum.RightLegHealth, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
		}
		if ((component.TypeInfo.MonsterFormMask & 0x10) != 0)
		{
			leftArmHealth = GamePlayStaticUtils.GetFinalPropertyValue(World, Entity.ID, EPropertyEnum.LeftArmHealth, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
		}
		if ((component.TypeInfo.MonsterFormMask & 0x20) != 0)
		{
			rightArmHealth = GamePlayStaticUtils.GetFinalPropertyValue(World, Entity.ID, EPropertyEnum.RightArmHealth, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
		}
		if ((component.TypeInfo.MonsterFormMask & 0x100) != 0)
		{
			extraHealth = GamePlayStaticUtils.GetFinalPropertyValue(World, Entity.ID, EPropertyEnum.ExtraHealth, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
		}
		bool isCollapse_init = CheckCollapseChange();
		stateConditions = new List<StateCondition>
		{
			new StateCondition
			{
				Condition = () => extraHealth > 0f && !isCollapse_init,
				Form = MonsterForm.Extra,
				Hardness = EFireColliderHardness.Extra
			},
			new StateCondition
			{
				Condition = () => (leftLegHealth <= 0f) & isCollapse_init,
				Form = MonsterForm.Leg,
				Hardness = EFireColliderHardness.LeftLeg
			},
			new StateCondition
			{
				Condition = () => (rightLegHealth <= 0f) & isCollapse_init,
				Form = MonsterForm.Leg,
				Hardness = EFireColliderHardness.RightLeg
			},
			new StateCondition
			{
				Condition = () => (leftArmHealth <= 0f && rightArmHealth <= 0f) & isCollapse_init,
				Form = MonsterForm.NoneArm,
				Hardness = EFireColliderHardness.NoneArm
			},
			new StateCondition
			{
				Condition = () => (leftArmHealth <= 0f) & isCollapse_init,
				Form = MonsterForm.RightArm,
				Hardness = EFireColliderHardness.LeftArm
			},
			new StateCondition
			{
				Condition = () => (rightArmHealth <= 0f) & isCollapse_init,
				Form = MonsterForm.LeftArm,
				Hardness = EFireColliderHardness.RightArm
			}
		};
	}

	private void InitializeNormalBodyPart()
	{
		BodyPartTableInterface iConfigData = GameConfigManager.GetIConfigData<BodyPartTableInterface>(World);
		foreach (int normalPart in Entity.GetComponent<MonsterInfoComponent, Game>().TypeInfo.NormalPartList)
		{
			BodyPartData bodyPartConfig = iConfigData.GetBodyPartConfig(normalPart);
			if (bodyPartConfig != null)
			{
				EPropertyEnum ePropertyEnum = (EPropertyEnum)(7010 + bodyPartConfig.OffsetNum);
				if (GamePlayStaticUtils.GetFinalPropertyValue(World, Entity.ID, ePropertyEnum, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f) <= 0f)
				{
					monsterEntityActor.FindLogicSocket<MonsterHudLogicSocket>().CloseBodyPartHud(EFireColliderHardness.NormalPart, normalPart, GetBodyPartSocketName(EFireColliderHardness.NormalPart, normalPart));
					SetMonsterForm(EFireColliderHardness.NormalPart, normalPart);
				}
			}
		}
	}

	private void FormStateMgrStart()
	{
		if (_formStateMgr == null)
		{
			return;
		}
		MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent, Game>();
		bool flag = false;
		if (stateConditions != null)
		{
			for (int i = 0; i < stateConditions.Count; i++)
			{
				StateCondition stateCondition = stateConditions.get_Item(i);
				if (stateCondition.Condition() && ((uint)component.TypeInfo.MonsterFormMask & (uint)stateCondition.Hardness) != 0)
				{
					flag = true;
					_formStateMgr.Start(stateCondition.Form, stateCondition.Hardness);
					break;
				}
			}
			if ((component.TypeInfo.MonsterFormMask & 0x100) != 0 && !stateConditions.get_Item(0).Condition())
			{
				HandleDestroyedPart(EFireColliderHardness.Extra, noInstantEffect: true);
			}
		}
		if (!flag)
		{
			_formStateMgr.Start();
		}
		component.IsCollapse = CheckCollapseChange();
		if (component.IsCollapse)
		{
			OnCollapseChange(isInit: true);
			return;
		}
		EFireColliderHardness[] collapsePartList = CollapsePartList;
		foreach (EFireColliderHardness eFireColliderHardness in collapsePartList)
		{
			if (((uint)component.TypeInfo.MonsterFormMask & (uint)eFireColliderHardness) != 0 && GamePlayStaticUtils.GetFinalPropertyValue(World, Entity.ID, GetPropertyEnum(World, eFireColliderHardness), (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f) <= 0f)
			{
				HandlePartPendingDestroyedEffect(eFireColliderHardness);
			}
		}
	}

	public void RefreshOnHealthChange(EFireColliderHardness hardness, int bodyPartID, float partHealth)
	{
		if (!IsLoadMeshComplete)
		{
			return;
		}
		if (hardness == EFireColliderHardness.Extra || hardness == EFireColliderHardness.NormalPart)
		{
			DriveMonsterFormFsmByBodyPartHealth(hardness, bodyPartID, partHealth);
			return;
		}
		MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent, Game>();
		if (!component.IsCollapse)
		{
			if (hardness == EFireColliderHardness.None)
			{
				if (CheckCollapseChange())
				{
					component.IsCollapse = true;
					OnCollapseChange();
				}
			}
			else if (!(partHealth > 0f) && !pendingDestroyedPartList.Contains(hardness))
			{
				if (CheckCollapseChange())
				{
					component.IsCollapse = true;
					OnCollapseChange();
				}
				else
				{
					pendingDestroyedPartList.Add(hardness);
					HandlePartPendingDestroyedEffect(hardness);
				}
			}
		}
		else if (hardness != EFireColliderHardness.None)
		{
			DriveMonsterFormFsmByBodyPartHealth(hardness, bodyPartID, partHealth);
		}
	}

	private void DriveMonsterFormFsmByBodyPartHealth(EFireColliderHardness hardness, int bodyPartID, float partHealth)
	{
		if (hardness != EFireColliderHardness.None && partHealth <= 0f)
		{
			monsterEntityActor.FindLogicSocket<MonsterHudLogicSocket>().CloseBodyPartHud(hardness, bodyPartID, GetBodyPartSocketName(hardness, bodyPartID));
			if (hardness == EFireColliderHardness.Head)
			{
				TransformFormState(MonsterForm.None, EFireColliderHardness.Head);
			}
			else
			{
				SetMonsterForm(hardness, bodyPartID);
			}
		}
	}

	private void OnCollapseChange(bool isInit = false)
	{
		if (bodyPartPendingDestroyedEffectList.Count > 0)
		{
			foreach (long bodyPartPendingDestroyedEffect in bodyPartPendingDestroyedEffectList)
			{
				VFXUtils.DeSpawnVFX(World, bodyPartPendingDestroyedEffect);
			}
			bodyPartPendingDestroyedEffectList.Clear();
		}
		pendingDestroyedPartList.Clear();
		HandleCollapseEffect();
		MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent>();
		EFireColliderHardness[] collapsePartList;
		if (!isInit)
		{
			collapsePartList = CollapsePartList;
			foreach (EFireColliderHardness eFireColliderHardness in collapsePartList)
			{
				if (((uint)component.TypeInfo.MonsterFormMask & (uint)eFireColliderHardness) != 0)
				{
					float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(World, Entity.ID, GetPropertyEnum(World, eFireColliderHardness), (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
					DriveMonsterFormFsmByBodyPartHealth(eFireColliderHardness, 0, finalPropertyValue);
				}
			}
			return;
		}
		collapsePartList = CollapsePartList;
		foreach (EFireColliderHardness eFireColliderHardness2 in collapsePartList)
		{
			if (((uint)component.TypeInfo.MonsterFormMask & (uint)eFireColliderHardness2) != 0 && GamePlayStaticUtils.GetFinalPropertyValue(World, Entity.ID, GetPropertyEnum(World, eFireColliderHardness2), (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f) <= 0f)
			{
				HandleDestroyedPart(eFireColliderHardness2, noInstantEffect: true);
			}
		}
	}

	private bool CheckCollapseChange()
	{
		MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent>();
		if (component.IsCollapse)
		{
			return false;
		}
		if (!CheckCollapseHealthThresholds())
		{
			return false;
		}
		EFireColliderHardness[] collapsePartList = CollapsePartList;
		foreach (EFireColliderHardness eFireColliderHardness in collapsePartList)
		{
			if (((uint)component.TypeInfo.MonsterFormMask & (uint)eFireColliderHardness) != 0 && GamePlayStaticUtils.GetFinalPropertyValue(World, Entity.ID, GetPropertyEnum(World, eFireColliderHardness), (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f) <= 0f)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckCollapseHealthThresholds()
	{
		MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent>();
		if (component.BaseProperty.CollapseHealthThreshold == 0)
		{
			return true;
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(World, Entity.ID, EPropertyEnum.Health, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
		float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(World, Entity.ID, EPropertyEnum.Armor, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
		float finalPropertyValue3 = GamePlayStaticUtils.GetFinalPropertyValue(World, Entity.ID, EPropertyEnum.MaxHealth, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
		float finalPropertyValue4 = GamePlayStaticUtils.GetFinalPropertyValue(World, Entity.ID, EPropertyEnum.MaxArmor, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
		return (finalPropertyValue + finalPropertyValue2) / (finalPropertyValue3 + finalPropertyValue4) * 1000f <= (float)component.BaseProperty.CollapseHealthThreshold;
	}

	public void SetMonsterForm(EFireColliderHardness hardness, int bodyPartID = 0)
	{
		if (_formStateMgr != null)
		{
			_formStateMgr.Excute(hardness, bodyPartID);
		}
	}

	public void TransformFormState(MonsterForm form, EFireColliderHardness hardness, int bodyPartID = 0)
	{
		HandleDestroyedPart(hardness, noInstantEffect: false, bodyPartID);
		MonsterAnimationLogicSocket animationLogicSocket = EntityActor.FindLogicSocket<MonsterAnimationLogicSocket>();
		AIAnimationConfig animationConfig = animationLogicSocket.m_AnimationConfig;
		if (animationConfig == null)
		{
			return;
		}
		MotionTransition motionTransition = null;
		switch (form)
		{
		case MonsterForm.LeftArm:
			motionTransition = animationConfig.LeftArmTransition;
			break;
		case MonsterForm.RightArm:
			motionTransition = animationConfig.RightArmTransition;
			break;
		case MonsterForm.NoneArm:
			motionTransition = animationConfig.NoneArmTransition;
			break;
		case MonsterForm.Leg:
			motionTransition = animationConfig.LegTransition;
			break;
		case MonsterForm.Normal:
			motionTransition = animationConfig.ExtraTransition;
			break;
		}
		if (hardness == EFireColliderHardness.Head)
		{
			motionTransition = animationConfig.NoneHeadTransition;
		}
		if (motionTransition != null)
		{
			animationLogicSocket.StopAnimation();
			animationLogicSocket.StopMontage();
			animationLogicSocket.CleanMontageQueue();
			if (hardness == EFireColliderHardness.Head)
			{
				animationLogicSocket.PlayMontage(motionTransition, null, forceRestart: false, EAIMontageType.UpperBodyAdditive, isLoop: false, motionTransition.Clip.length + 0.1f);
			}
			else
			{
				animationLogicSocket.PlayMontage(motionTransition, null, forceRestart: false, EAIMontageType.FullBody, isLoop: false, motionTransition.Clip.length + 0.1f);
			}
			animationLogicSocket.LoadAnimationConfig(GetCurrentAnimationConfigPath(), (AIAnimationConfig o) =>
			{
				animationLogicSocket.SetFsmParameterAnimation();
			});
		}
	}

	public void HandleDestroyedPart(EFireColliderHardness hardness, bool noInstantEffect = false, int bodyPartID = 0)
	{
		int num = 0;
		BodyPartData bodyPartData = null;
		if (bodyPartID == 0)
		{
			num = GetBodyPartMaterilaIndexByEFireColliderHardness(hardness);
		}
		else
		{
			bodyPartData = GameConfigManager.GetIConfigData<BodyPartTableInterface>(World).GetBodyPartConfig(bodyPartID);
			if (bodyPartData != null)
			{
				num = bodyPartData.MaterialIndex;
			}
		}
		if (hardness != EFireColliderHardness.None)
		{
			HandlePartCollide(hardness, bodyPartID);
			EntityActor.FindLogicSocket<MonsterAvatarLoaderLogicSocket>().SetWeaponSocketVisual(hardness, active: false);
			MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent>();
			int key = (int)Mathf.Log((float)hardness, 2f);
			string socketName = string.Empty;
			if (!noInstantEffect)
			{
				if (bodyPartID <= 0)
				{
					Dictionary<int, string> bodyPartDestroyedSocketMap = component.HitConfig.BodyPartDestroyedSocketMap;
					Dictionary<int, int> bodyPartDestroyedEffectIndexMap = component.HitConfig.BodyPartDestroyedEffectIndexMap;
					if (bodyPartDestroyedSocketMap.Count > 0 && bodyPartDestroyedSocketMap.TryGetValue(key, out var value) && bodyPartDestroyedEffectIndexMap.Count > 0 && bodyPartDestroyedEffectIndexMap.TryGetValue(key, out var value2))
					{
						socketName = value;
						HandlePartEffect(value, value2);
					}
				}
				else if (bodyPartData != null)
				{
					socketName = bodyPartData.DestroySocketName;
					HandlePartEffect(bodyPartData.DestroySocketName, bodyPartData.DestroyEffectIndex);
				}
			}
			monsterEntityActor.PlayPartBreakTextInfo(socketName);
			Dictionary<int, string> bodyPartDestroyedLoopingEffectSocketMap = component.HitConfig.BodyPartDestroyedLoopingEffectSocketMap;
			Dictionary<int, int> bodyPartDestroyedLoopingEffectIndexMap = component.HitConfig.BodyPartDestroyedLoopingEffectIndexMap;
			if (bodyPartDestroyedLoopingEffectSocketMap.Count > 0 && bodyPartDestroyedLoopingEffectSocketMap.TryGetValue(key, out var value3) && bodyPartDestroyedLoopingEffectIndexMap.Count > 0 && bodyPartDestroyedLoopingEffectIndexMap.TryGetValue(key, out var value4))
			{
				long num2 = HandlePartEffect(value3, value4);
				if (num2 >= 0)
				{
					bodyPartDestroyedLoopingEffectList.Add(num2);
				}
			}
		}
		if (num > 0 && _rendererHelper != null)
		{
			_rendererHelper.ReplaceBodyMaterial(num, "Assets/GameRes/GameResMobile/Common/Vfx/Material/M_DontDraw.mat");
		}
	}

	public void HandlePartPendingDestroyedEffect(EFireColliderHardness hardness)
	{
		if (hardness == EFireColliderHardness.None)
		{
			return;
		}
		int key = (int)Mathf.Log((float)hardness, 2f);
		MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent>();
		Dictionary<int, string> bodyPartPendingDestroyedLoopingEffectSocketMap = component.HitConfig.BodyPartPendingDestroyedLoopingEffectSocketMap;
		Dictionary<int, int> bodyPartPendingDestroyedLoopingEffectIndexMap = component.HitConfig.BodyPartPendingDestroyedLoopingEffectIndexMap;
		if (bodyPartPendingDestroyedLoopingEffectSocketMap.Count > 0 && bodyPartPendingDestroyedLoopingEffectSocketMap.TryGetValue(key, out var value) && bodyPartPendingDestroyedLoopingEffectIndexMap.Count > 0 && bodyPartPendingDestroyedLoopingEffectIndexMap.TryGetValue(key, out var value2))
		{
			long num = HandlePartEffect(value, value2);
			if (num >= 0)
			{
				bodyPartPendingDestroyedEffectList.Add(num);
			}
		}
	}

	private void HandleCollapseEffect()
	{
		if (collapseEffect < 0)
		{
			MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent>();
			string collapseLoopingEffectSocket = component.HitConfig.CollapseLoopingEffectSocket;
			int collapseLoopingEffectIndex = component.HitConfig.CollapseLoopingEffectIndex;
			if (collapseLoopingEffectIndex > 0 && !string.IsNullOrEmpty(collapseLoopingEffectSocket))
			{
				collapseEffect = HandlePartEffect(collapseLoopingEffectSocket, collapseLoopingEffectIndex);
			}
		}
	}

	private long HandlePartEffect(string socketName, int effectIndex)
	{
		Transform transform = EntityActor.FindLogicSocket<MonsterAvatarLoaderLogicSocket>().FindTransformFromAvatarMesh(socketName, 1);
		if (transform != null)
		{
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = Entity.ID);
			oneObject.VFXIndexId = effectIndex;
			oneObject.Position = transform.position.ToFloat3();
			oneObject.Rotation = transform.rotation.ToQuaternion();
			oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.MonsterPartBroken,
				HintID = 0
			};
			oneObject.SocketName = socketName;
			return monsterEntityActor.AttachEffectTo(oneObject);
		}
		return -1L;
	}

	private void HandlePartCollide(EFireColliderHardness hardness, int bodyPartID = 0)
	{
		List<string> list = CollectionPool<List<string>, string>.Get();
		list.Clear();
		if (bodyPartID > 0)
		{
			BodyPartData bodyPartConfig = GameConfigManager.GetIConfigData<BodyPartTableInterface>(World).GetBodyPartConfig(bodyPartID);
			if (bodyPartConfig != null)
			{
				list.Add(bodyPartConfig.ColliderName);
			}
		}
		else
		{
			HitGroupName.TryEnumTagToName(hardness, list);
		}
		if (list.Count > 0)
		{
			foreach (string item in list)
			{
				EntityActor.FindLogicSocket<SocketAvatarColliderLogicSocket>().UnRegisterFireCollider(item);
			}
		}
		CollectionPool<List<string>, string>.Release(list);
	}

	public void HandleDestroyedExtraBodyPart()
	{
		HandlePartCollide(EFireColliderHardness.Extra);
		BaseMeshLoader baseMeshLoader = EntityActor.FindLogicSocket<MonsterAvatarLoaderLogicSocket>()?.GetWeaponLoader("Weapon_Socket_Extra");
		if (baseMeshLoader == null || !(baseMeshLoader.AvatarMesh != null) || !(EntityActor is IShaderEffectHolder shaderEffectHolder))
		{
			return;
		}
		TempWeaponVfx = Object.Instantiate(baseMeshLoader.AvatarMesh, baseMeshLoader.AvatarMesh.transform.position, baseMeshLoader.AvatarMesh.transform.rotation);
		EntityActor.FindLogicSocket<MonsterAvatarLoaderLogicSocket>().SetWeaponSocketVisual(EFireColliderHardness.Extra, active: false);
		List<Renderer> list = CollectionPool<List<Renderer>, Renderer>.Get();
		list.AddRange(TempWeaponVfx.GetComponentsInChildren<Renderer>());
		List<Material> list2 = CollectionPool<List<Material>, Material>.Get();
		foreach (Renderer item in list)
		{
			list2.AddRange(item.materials);
		}
		Material[] materials = list2.ToArray();
		CollectionPool<List<Renderer>, Renderer>.Release(list);
		CollectionPool<List<Material>, Material>.Release(list2);
		shaderEffectHolder.OuterSetShaderEffect(new FOuterSetShaderEffectData
		{
			AutoRelease = true,
			Delay = 0f,
			Duration = 0.5f,
			EffectType = EffectType.Dissolve
		}, materials);
		TempWeaponVfx.transform.DOLocalMoveY(0.1f, 0.5f).onComplete = () =>
		{
			Object.Destroy(TempWeaponVfx);
			TempWeaponVfx = null;
		};
	}

	private int GetBodyPartMaterilaIndexByEFireColliderHardness(EFireColliderHardness hardness)
	{
		int result = -1;
		switch (hardness)
		{
		case EFireColliderHardness.LeftArm:
			result = 2;
			break;
		case EFireColliderHardness.RightArm:
			result = 4;
			break;
		case EFireColliderHardness.LeftLeg:
			result = 1;
			break;
		case EFireColliderHardness.RightLeg:
			result = 3;
			break;
		case EFireColliderHardness.Head:
			result = 5;
			break;
		}
		return result;
	}

	public bool ApplyBodyPartHitEffect(ApplyDamageInfo damageInfo)
	{
		MonsterAnimationLogicSocket monsterAnimationLogicSocket = EntityActor.FindLogicSocket<MonsterAnimationLogicSocket>();
		if (monsterAnimationLogicSocket == null)
		{
			return false;
		}
		if (damageInfo.HitBodyPartID > 0)
		{
			ShowBodyPartHud(EFireColliderHardness.NormalPart, damageInfo.HitBodyPartID);
			return true;
		}
		AIAnimationConfig animationConfig = monsterAnimationLogicSocket.m_AnimationConfig;
		if (animationConfig == null || animationConfig.BodyPartAnimationClips.Count <= 0)
		{
			return false;
		}
		if (TryGetHitPartHitAnimInfo(damageInfo, animationConfig, out var hitPartHitAnimInfo))
		{
			PlayHitAnimation(monsterAnimationLogicSocket, hitPartHitAnimInfo);
			ShowBodyPartHud(hitPartHitAnimInfo.hardness);
			ApplyHitEffect(GetMaterialsForHitEffect(hitPartHitAnimInfo.hardness));
			return true;
		}
		return false;
	}

	private void PlayHitAnimation(MonsterAnimationLogicSocket animationLogicSocket, BodyPartHitAnim hitPartHitAnimInfo)
	{
		if (hitPartHitAnimInfo.Clip != null)
		{
			animationLogicSocket.HitTransition.Clip = hitPartHitAnimInfo.Clip;
			animationLogicSocket.PlayMontage(animationLogicSocket.HitTransition, hitPartHitAnimInfo.HitAvatarMask, forceRestart: false, EAIMontageType.UpperBodyAdditive, isLoop: false, animationLogicSocket.HitTransition.Length);
		}
	}

	private void ShowBodyPartHud(EFireColliderHardness hardness, int bodyPartID = 0)
	{
		EntityActor.FindLogicSocket<MonsterHudLogicSocket>().ShowBodyPartHud(hardness, bodyPartID, GetBodyPartSocketName(hardness, bodyPartID));
	}

	private void ApplyHitEffect(Material[] materials)
	{
		if (materials != null && EntityActor is IShaderEffectHolder shaderEffectHolder)
		{
			FOuterSetShaderEffectData outerSetData = new FOuterSetShaderEffectData
			{
				EffectType = EffectType.Attacked,
				Delay = 0f,
				Duration = 0.5f,
				AutoRelease = true
			};
			shaderEffectHolder.OuterSetShaderEffect(outerSetData, materials);
		}
	}

	private Material[] GetMaterialsForHitEffect(EFireColliderHardness hardness)
	{
		if (hardness != EFireColliderHardness.Extra)
		{
			int bodyPartMaterilaIndexByEFireColliderHardness = GetBodyPartMaterilaIndexByEFireColliderHardness(hardness);
			if (bodyPartMaterilaIndexByEFireColliderHardness > 0 && _rendererHelper != null && _rendererHelper.TryGetBodyPartMaterial(bodyPartMaterilaIndexByEFireColliderHardness, out var materials))
			{
				return materials.ToArray();
			}
		}
		else
		{
			BaseMeshLoader weaponLoader = EntityActor.FindLogicSocket<MonsterAvatarLoaderLogicSocket>().GetWeaponLoader("Weapon_Socket_Extra");
			if (weaponLoader != null)
			{
				return weaponLoader.AllMaterialArray;
			}
		}
		return null;
	}

	private bool TryGetHitPartHitAnimInfo(ApplyDamageInfo damageInfo, AIAnimationConfig animationConfig, out BodyPartHitAnim hitPartHitAnimInfo)
	{
		hitPartHitAnimInfo = default;
		if (animationConfig.BodyPartAnimationClips.Count <= 0)
		{
			return false;
		}
		foreach (BodyPartHitAnim bodyPartAnimationClip in animationConfig.BodyPartAnimationClips)
		{
			if (((uint)damageInfo.HitTypeMask & (uint)bodyPartAnimationClip.hardness) != 0)
			{
				hitPartHitAnimInfo = bodyPartAnimationClip;
				return true;
			}
		}
		return false;
	}

	public string GetBodyPartSocketName(EFireColliderHardness hardness, int bodyPartId)
	{
		switch (hardness)
		{
		case EFireColliderHardness.LeftArm:
			return "Bip001 L UpperArm";
		case EFireColliderHardness.RightArm:
			return "Bip001 R UpperArm";
		case EFireColliderHardness.Extra:
			return "Weapon_Socket_Extra";
		case EFireColliderHardness.LeftLeg:
			return "Bip001 L Thigh";
		case EFireColliderHardness.RightLeg:
			return "Bip001 R Thigh";
		case EFireColliderHardness.Head:
			return "Head";
		default:
			if (bodyPartId > 0)
			{
				BodyPartData bodyPartConfig = GameConfigManager.GetIConfigData<BodyPartTableInterface>(World).GetBodyPartConfig(bodyPartId);
				if (bodyPartConfig != null)
				{
					return bodyPartConfig.ColliderName;
				}
			}
			return string.Empty;
		}
	}

	public string GetCurrentAnimationConfigPath()
	{
		MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent, Game>();
		MonsterForm monsterForm = MonsterForm.Normal;
		if (_formStateMgr != null)
		{
			monsterForm = _formStateMgr.GetMonstarForm();
		}
		return monsterForm switch
		{
			MonsterForm.LeftArm => component.TypeInfo.LeftArmAnimationConfigPath, 
			MonsterForm.RightArm => component.TypeInfo.RightArmAnimationConfigPath, 
			MonsterForm.NoneArm => component.TypeInfo.NoneArmAnimationConfigPath, 
			MonsterForm.Leg => component.TypeInfo.LegAnimationConfigPath, 
			MonsterForm.Extra => component.TypeInfo.ExtraAnimationConfigPath, 
			_ => component.TypeInfo.AnimationConfigPath, 
		};
	}

	private static EPropertyEnum GetPropertyEnum(World _world, EFireColliderHardness hardness, int normalPartID = 0)
	{
		switch (hardness)
		{
		case EFireColliderHardness.LeftArm:
			return EPropertyEnum.LeftArmHealth;
		case EFireColliderHardness.RightArm:
			return EPropertyEnum.RightArmHealth;
		case EFireColliderHardness.LeftLeg:
			return EPropertyEnum.LeftLegHealth;
		case EFireColliderHardness.RightLeg:
			return EPropertyEnum.RightLegHealth;
		case EFireColliderHardness.Extra:
			return EPropertyEnum.ExtraHealth;
		case EFireColliderHardness.Head:
			return EPropertyEnum.HeadHealth;
		case EFireColliderHardness.NormalPart:
		{
			BodyPartData bodyPartConfig = GameConfigManager.GetIConfigData<BodyPartTableInterface>(_world).GetBodyPartConfig(normalPartID);
			if (bodyPartConfig != null)
			{
				return (EPropertyEnum)(7010 + bodyPartConfig.OffsetNum);
			}
			return EPropertyEnum.None;
		}
		default:
			return EPropertyEnum.None;
		}
	}

	public void SetAvatarHeight()
	{
		(EntityActor as MonsterEntityActor4Client).InitSceneCapsuleCollider();
	}
}
