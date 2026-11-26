using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.Modules.BigWorld.UIEffect;
using Lens.Gameplay.Story;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class SpecialStateBehavior : SkillBehaviorBase
{
	private ConfigSpecialStateBehaviorData m_data;

	private EntityHandle m_entity;

	private int m_entityId;

	private AliveData m_aliveData;

	private SpecialStateBehaviorData.SpecialState m_spcialState;

	private List<ulong> m_toRemoveElements = new List<ulong>(1);

	private SpecialStateBehaviorData.ESpecialStateBehaviorType m_specialStateType;

	private EBattlePropertyType m_battlePropertyType = EBattlePropertyType.InterruptionLevel;

	private int intParam;

	private int intParam1;

	private ConfigMyCurve m_gravityCurve;

	private MyFloat m_currentTime = 0;

	private MyFloat m_gravityValue = 0;

	private Vector3 m_gravityV3 = Vector3.up;

	private int m_guideId;

	private int m_storyId;

	private int worldMapId;

	private int monsterIdx;

	private bool useMonsterRotation;

	private Vector3 position;

	private Vector3 eulerAngle;

	private int centerType;

	private int m_forceId = -1;

	private SpecialStateBehaviorData.BindBoneInfo xBindBoneInfo;

	private SpecialStateBehaviorData.BindBoneInfo yBindBoneInfo;

	private SpecialStateBehaviorData.BindBoneInfo zBindBoneInfo;

	private List<float> m_lookAtAngles;

	private int m_appliedHideUIMask;

	private string m_hiddenBattle2DUIPageName;

	private Dictionary<string, int> m_hiddenBattle2DUIModuleLayers;

	private const string BossHpSubModuleName = "moduleBossHpList";

	private int m_collisionType;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override string behaviorName { get; set; } = "SpecialStateBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_entityId = entity.entity.data.entityId;
		m_data = data.ReadAs<ConfigSpecialStateBehaviorData>();
		m_aliveData = entity.entity.data as AliveData;
		m_spcialState = m_data.specialState;
		m_toRemoveElements.Clear();
		m_specialStateType = SpecialStateBehaviorData.ESpecialStateBehaviorType.Immune;
		m_specialStateType = m_data.specialStateType;
		m_battlePropertyType = m_data.battlePropertyType;
		intParam1 = m_data.intParam1;
		intParam = m_data.intParam;
		m_gravityCurve = m_data.gravityCurve;
		m_guideId = m_data.guideId;
		m_storyId = m_data.storyId;
		worldMapId = m_data.worldMapId;
		monsterIdx = m_data.monsterIdx;
		useMonsterRotation = m_data.useMonsterRotation;
		position = m_data.position;
		eulerAngle = m_data.eulerAngle;
		centerType = m_data.centerType;
		m_forceId = -1;
		m_appliedHideUIMask = 0;
		m_hiddenBattle2DUIPageName = null;
		m_hiddenBattle2DUIModuleLayers?.Clear();
		if (m_data.useOverrideLookIKAngle)
		{
			if (m_lookAtAngles.IsNull())
			{
				m_lookAtAngles = new List<float>();
			}
			else
			{
				m_lookAtAngles.Clear();
			}
			m_lookAtAngles.AddRange(m_data.lookatIKAngle);
		}
		else if (m_lookAtAngles != null)
		{
			m_lookAtAngles.Clear();
			m_lookAtAngles = null;
		}
		xBindBoneInfo = m_data.xBindBoneInfo.ToBindBoneInfo();
		yBindBoneInfo = m_data.yBindBoneInfo.ToBindBoneInfo();
		zBindBoneInfo = m_data.zBindBoneInfo.ToBindBoneInfo();
	}

	public override void Start()
	{
		base.Start();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.Immune)
		{
			m_toRemoveElements.Clear();
			if (m_spcialState.HasFlag(SpecialStateBehaviorData.SpecialState.ImmInterrupt))
			{
				ConfigObject element = SkillConfigManager.GetElement(10099);
				int originalSkillId = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetOriginalSkillId(skillId);
				IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
				element2.SetExecutor(m_entity, m_entity, m_entity);
				element2?.Parse(element, new SkillSourceStruct(originalSkillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeSkillIndex, m_data.behaviorIndex)), CreateRelatedVerifyInfo(refreshBattleIndex: false));
				element2.RemoveWhenSwitchClient = true;
				entity.Execute(element2);
				m_toRemoveElements.Add(element2.uniqueId);
			}
			if (m_spcialState.HasFlag(SpecialStateBehaviorData.SpecialState.ImmControl))
			{
				ConfigObject element3 = SkillConfigManager.GetElement(10098);
				int originalSkillId2 = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetOriginalSkillId(skillId);
				IElement element4 = ElementRuntimeTypeMap.ParseToElement(element3);
				element4.SetExecutor(m_entity, m_entity, m_entity);
				element4?.Parse(element3, new SkillSourceStruct(originalSkillId2, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeSkillIndex, m_data.behaviorIndex)), CreateRelatedVerifyInfo(refreshBattleIndex: false));
				element4.RemoveWhenSwitchClient = true;
				entity.Execute(element4);
				m_toRemoveElements.Add(element4.uniqueId);
			}
			if (m_spcialState.HasFlag(SpecialStateBehaviorData.SpecialState.ImmAnyDamage))
			{
				ConfigObject element5 = SkillConfigManager.GetElement(10097);
				int originalSkillId3 = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetOriginalSkillId(skillId);
				IElement element6 = ElementRuntimeTypeMap.ParseToElement(element5);
				element6.SetExecutor(m_entity, m_entity, m_entity);
				element6?.Parse(element5, new SkillSourceStruct(originalSkillId3, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeSkillIndex, m_data.behaviorIndex)), CreateRelatedVerifyInfo(refreshBattleIndex: false));
				element6.RemoveWhenSwitchClient = true;
				entity.Execute(element6);
				m_toRemoveElements.Add(element6.uniqueId);
			}
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.InjectElement)
		{
			ConfigObject element7 = SkillConfigManager.GetElement(intParam);
			int originalSkillId4 = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetOriginalSkillId(skillId);
			IElement element8 = ElementRuntimeTypeMap.ParseToElement(element7);
			element8.SetExecutor(m_entity, m_entity, m_entity);
			element8?.Parse(element7, new SkillSourceStruct(originalSkillId4, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeSkillIndex, m_data.behaviorIndex)), CreateRelatedVerifyInfo(refreshBattleIndex: false));
			element8.RemoveWhenSwitchClient = true;
			entity.Execute(element8);
			m_toRemoveElements.Add(element8.uniqueId);
			_ = element8.elementId;
			_ = 700000;
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ChangeProperty)
		{
			if (m_aliveData.aliveProperty.TryGetValueNoRef((int)m_battlePropertyType, out var battlePropertyData) && !battlePropertyData.isReadOnly)
			{
				if (m_data.boolParam)
				{
					m_forceId = m_aliveData.aliveProperty.AddBattlePropertyForceValue((int)m_battlePropertyType, intParam);
				}
				else
				{
					battlePropertyData.SetDynamicExtraChangeValue(battlePropertyData.dynamicExtraChangeValue.GetValue() + (float)intParam, 0);
				}
			}
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.IgnoreGravity)
		{
			m_aliveData.controlProperty.SetCanUseGravity(canUseGravity: false);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ChangeGravity)
		{
			m_currentTime = 0;
			m_aliveData.controlProperty.SetCanUseGravity(m_data.boolParam);
			m_gravityValue = m_data.floatParam;
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.IgnoreCollision)
		{
			m_aliveData.SetPierce(value: true);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.FinishFinalKillEffect)
		{
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.FinalKillTimeLineOver);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.PauseGroundConstraint)
		{
			m_aliveData.controlProperty.SetCanUseGravity(canUseGravity: false);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.HideModel)
		{
			entity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.SpecialStateBehavior, EEffectHiddenType.ModelHidden);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ChangeEffectActive)
		{
			List<string> list = AzurCollectionPool<List<string>, string>.Get();
			list.AddRange(m_data.stringParam.Split('|'));
			List<string> list2 = AzurCollectionPool<List<string>, string>.Get();
			PresentationUtility.SyncSetPrefabEffectActive(m_entity, m_data.boolParam, list, list2);
			AzurCollectionPool<List<string>, string>.Release(list);
			AzurCollectionPool<List<string>, string>.Release(list2);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.IgnoreAirWall)
		{
			m_collisionType = m_aliveData.collisionType;
			m_aliveData.SetCollisionType(8192);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.IgnoreObstacle)
		{
			m_collisionType = m_aliveData.collisionType;
			m_aliveData.SetCollisionType(16384);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.OpenHeadIK)
		{
			EntityHandle behaviorTreeTarget = m_aliveData.aiProperty.behaviorTreeTarget;
			if (behaviorTreeTarget != null)
			{
				m_aliveData.characterControlProperty.SetLookAtIkAngle(m_lookAtAngles);
				m_aliveData.characterControlProperty.SetLookAtIkPoint(behaviorTreeTarget, behaviorTreeTarget.GetEntity<AliveEntity>().data.unitConfig.lookAtIkPoint);
			}
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ShowSkillProcessBar)
		{
			SkillUIEventProcess.SkillUIEventInfo skillUIEventInfo = ClassManager.Get<SkillUIEventProcess.SkillUIEventInfo>();
			skillUIEventInfo.entityId = m_entityId;
			skillUIEventInfo.eventType = SkillUIEventProcess.ESkillUIEventType.ShowSkillProcessBar;
			skillUIEventInfo.curSkillId = ((ISkillBehavior)this).skillId;
			skillUIEventInfo.process = 1f;
			VarList varList = VarList.Get();
			varList.AddObject(skillUIEventInfo);
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.SkillUIRefreshEvent, varList);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ModifyBindPoint)
		{
			RefreshBulletBindBoneInfo();
			ModifyBindBoneInfo modifyBindBoneInfo = new ModifyBindBoneInfo
			{
				xBindBoneInfo = xBindBoneInfo,
				yBindBoneInfo = yBindBoneInfo,
				zBindBoneInfo = zBindBoneInfo,
				exitBlendTime = m_data.exitBlendTime,
				bindBoneName = m_data.bindBoneName,
				modifyBindBoneType = m_data.modifyBindBoneType,
				target = m_aliveData.lockTarget
			};
			entity.model.ModifyBindPoint(modifyBindBoneInfo);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ChangeMeshActive)
		{
			List<string> list3 = AzurCollectionPool<List<string>, string>.Get();
			List<string> list4 = AzurCollectionPool<List<string>, string>.Get();
			list4.AddRange(m_data.stringParam.Split('|'));
			PresentationUtility.SyncSetPrefabEffectActive(m_entity, m_data.boolParam, list3, list4);
			AzurCollectionPool<List<string>, string>.Release(list3);
			AzurCollectionPool<List<string>, string>.Release(list4);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.IgnoreCameraShake)
		{
			CameraManager.ignoreCameraShake = true;
			CameraManager.GetTactics().StopShakeCamera();
		}
		else
		{
			if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.TriggerGuideById)
			{
				TriggerGuideEventArgs e = ClassManager.Get<TriggerGuideEventArgs>();
				e.guideId = m_guideId;
				ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
				ClassManager.Free(e);
				if (m_guideId != 30009)
				{
					return;
				}
				{
					foreach (EntityHandle allPet in EntityManager.GetAllPets())
					{
						allPet.GetEntity<AliveEntity>().data.aliveProperty.SetSp(allPet.GetEntity<AliveEntity>().data.aliveProperty.maxSp, fromServer: true);
					}
					return;
				}
			}
			if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.TriggerForceBreak)
			{
				float v = ((m_aliveData.aliveProperty.preBreakThreshold - 1f <= 0f) ? 1f : (m_aliveData.aliveProperty.preBreakThreshold - 1f));
				if (WeakBreakSystem.UseLocalBreakLogic)
				{
					m_aliveData.aliveProperty.SetWeaknessPoint(v, force: true);
					DamageService.SyncBreakData(m_entity);
				}
				else if (Singleton<DPSRecordManager>.isInstanced && (DPSRecordManager.GetIsRecording() || DPSRecordManager.outputConsole) && (0xD044806 & (1L << (int)m_aliveData.entityType)) > 0)
				{
					_ = m_aliveData.aliveProperty.weaknessPoint;
				}
				m_aliveData.aliveProperty.SetForceBreak(forceBreak: true);
			}
			else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ForceChangeMainHero)
			{
				if (!CameraManager.IsCurrentCamera(ECameraType.UltimateSkill))
				{
					AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchFormationMainControlIndex(intParam, isForce: true, m_data.boolParam, m_data.boolParam, ESwitchSource.Battle);
				}
			}
			else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ClearCounterActionData)
			{
				entity.Transmit(ETransmitType.ClearCACounter, null);
			}
			else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ModifyCounterActionThreshold)
			{
				float counterActionThreshold = m_aliveData.aiProperty.counterActionThreshold + m_data.floatParam;
				m_aliveData.aiProperty.SetCounterActionThreshold(counterActionThreshold);
			}
			else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ForceOpenSlide)
			{
				m_aliveData.moveProperty.SetForceOpenSlide(_openSlide: true);
			}
			else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ModifyAiCAValueKeepDuration)
			{
				int aiCAValueKeepDuration = m_aliveData.aiProperty.aiCAValueKeepDuration + m_data.intParam;
				m_aliveData.aiProperty.SetAiCAValueKeepDuration(aiCAValueKeepDuration);
			}
			else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.RelieveWaterAreaRestrictions)
			{
				m_aliveData.controlProperty.SetRelieveWaterAreaRestrictions(relieve: true);
			}
			else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.TriggerStoryById)
			{
				StoryCallPlayParam storyCallPlayParam = new StoryCallPlayParam();
				if (centerType == 1)
				{
					EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(FightObjType.FOMonster, worldMapId);
					if (enemyGroupUnit != null)
					{
						Entity entity2 = enemyGroupUnit.GetEnemyUnitByEnemyIndex(monsterIdx)?.monsterEntity?.entity;
						if (entity2 != null)
						{
							storyCallPlayParam.playPosition = entity2.transform.position;
							if (useMonsterRotation)
							{
								storyCallPlayParam.playRotation = entity2.transform.rotation;
							}
							else
							{
								storyCallPlayParam.playRotation = enemyGroupUnit.GroupRotation;
							}
						}
						else
						{
							storyCallPlayParam.playPosition = enemyGroupUnit.GroupCenter;
							storyCallPlayParam.playRotation = enemyGroupUnit.GroupRotation;
						}
					}
				}
				else if (centerType == 2)
				{
					storyCallPlayParam.playPosition = position;
					storyCallPlayParam.playRotation = Quaternion.Euler(eulerAngle);
				}
				AzurWorld.StoryMgr.PlayStory(m_storyId, null, isContinuous: false, null, null, null, storyCallPlayParam);
			}
			else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.PlaySolveEffectEx)
			{
				if (entity is MountEntity mountEntity)
				{
					mountEntity.PlaySolveEffectEx((float)(endFrame - startFrame) * TimeManager.fixedDeltaTime, 0f, show: false);
				}
			}
			else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.SwapCancel)
			{
				SpecialStateBehaviorData.SwapCancelPointType swapCancelPointType = (SpecialStateBehaviorData.SwapCancelPointType)intParam;
				m_aliveData.SetCanSwapCancel(swapCancelPointType == SpecialStateBehaviorData.SwapCancelPointType.FullCycle || swapCancelPointType == SpecialStateBehaviorData.SwapCancelPointType.StartPoint);
			}
			else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.HideUI)
			{
				ApplyHideUI(show: false);
			}
		}
	}

	private void ApplyHideUI(bool show)
	{
		if (show)
		{
			if (m_appliedHideUIMask != 0)
			{
				if ((m_appliedHideUIMask & 1) != 0)
				{
					(Lens.Gameplay.Modules.BigWorld.UI.UIManager.GetBlock<BattleHeadInfo3DBlock>() as BattleHeadInfo3DBlock)?.head_root?.gameObject.SetActive(value: true);
					CommonBoolEventArgs e = ClassManager.Get<CommonBoolEventArgs>();
					e.boolArg = false;
					ExternalManager.DispatchEvent(EExternalEventType.HideBossHPBar, e);
					ClassManager.Free(e);
				}
				if ((m_appliedHideUIMask & 2) != 0)
				{
					Lens.Gameplay.Modules.BigWorld.UI.UIManager.SetDamageTextState(showState: true);
				}
				if ((m_appliedHideUIMask & 4) != 0)
				{
					SetBattle2DUIVisible(show: true);
				}
				m_appliedHideUIMask = 0;
			}
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || m_entityId != controllingEntity.entity.data.entityId || m_appliedHideUIMask != 0)
		{
			return;
		}
		int num = intParam;
		if (num != 0)
		{
			if ((num & 1) != 0)
			{
				(Lens.Gameplay.Modules.BigWorld.UI.UIManager.GetBlock<BattleHeadInfo3DBlock>() as BattleHeadInfo3DBlock)?.head_root?.gameObject.SetActive(value: false);
				CommonBoolEventArgs e2 = ClassManager.Get<CommonBoolEventArgs>();
				e2.boolArg = true;
				ExternalManager.DispatchEvent(EExternalEventType.HideBossHPBar, e2);
				ClassManager.Free(e2);
			}
			if ((num & 2) != 0)
			{
				Lens.Gameplay.Modules.BigWorld.UI.UIManager.SetDamageTextState(showState: false);
			}
			if ((num & 4) != 0)
			{
				SetBattle2DUIVisible(show: false);
			}
			m_appliedHideUIMask = num;
		}
	}

	private static void SetLayerWithChildrenIncludeInactive(GameObject obj, int layer)
	{
		Transform[] componentsInChildren = obj.GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = layer;
		}
	}

	private void SetBattle2DUIVisible(bool show)
	{
		if (show)
		{
			if (string.IsNullOrEmpty(m_hiddenBattle2DUIPageName) || m_hiddenBattle2DUIModuleLayers == null || m_hiddenBattle2DUIModuleLayers.Count == 0)
			{
				m_hiddenBattle2DUIPageName = null;
				m_hiddenBattle2DUIModuleLayers?.Clear();
				return;
			}
			UIModulesCtrl uIModulesCtrl = global::Azur.Gameplay.UI.UIManager.GetPage(m_hiddenBattle2DUIPageName)?.moduleCtrl;
			if (uIModulesCtrl != null)
			{
				foreach (KeyValuePair<string, int> hiddenBattle2DUIModuleLayer in m_hiddenBattle2DUIModuleLayers)
				{
					UISubModule subModule = uIModulesCtrl.GetSubModule(hiddenBattle2DUIModuleLayer.Key);
					if (subModule?.obj != null)
					{
						SetLayerWithChildrenIncludeInactive(subModule.obj, hiddenBattle2DUIModuleLayer.Value);
					}
				}
			}
			m_hiddenBattle2DUIPageName = null;
			m_hiddenBattle2DUIModuleLayers.Clear();
			return;
		}
		ScriptablePageMode scriptablePageMode = global::Azur.Gameplay.UI.UIManager.GetGroup(EUIGroup.Stack)?.showedTop;
		UIModulesCtrl uIModulesCtrl2 = scriptablePageMode?.page?.moduleCtrl;
		if (uIModulesCtrl2?.curModules == null || !scriptablePageMode.page.isShowed)
		{
			return;
		}
		m_hiddenBattle2DUIPageName = scriptablePageMode.name;
		if (m_hiddenBattle2DUIModuleLayers == null)
		{
			m_hiddenBattle2DUIModuleLayers = new Dictionary<string, int>(32);
		}
		m_hiddenBattle2DUIModuleLayers.Clear();
		foreach (KeyValuePair<string, UISubModule> curModule in uIModulesCtrl2.curModules)
		{
			if (!(curModule.Key == "moduleBossHpList"))
			{
				GameObject gameObject = curModule.Value?.obj;
				if (!(gameObject == null) && gameObject.activeSelf && gameObject.layer != 13)
				{
					m_hiddenBattle2DUIModuleLayers.set_Item(curModule.Key, gameObject.layer);
					SetLayerWithChildrenIncludeInactive(gameObject, 13);
				}
			}
		}
	}

	private void RefreshBulletBindBoneInfo()
	{
		if (SkillUtility.IsKiboNestCoopScaleChange(skillId, out var _, m_entity))
		{
			xBindBoneInfo.maxAngle = 90f;
			yBindBoneInfo.maxAngle = 90f;
			zBindBoneInfo.maxAngle = 90f;
			xBindBoneInfo.minAngle = -90f;
			yBindBoneInfo.minAngle = -90f;
			zBindBoneInfo.minAngle = -90f;
		}
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ChangeGravity)
		{
			m_currentTime += (MyFloat)TimeManager.fixedDeltaTime;
			m_gravityV3.y = m_gravityValue * m_gravityCurve.Evaluate(m_currentTime);
			m_entity.GetEntity<AliveEntity>().data.characterControlProperty.SetGravity(enable: true, m_gravityV3);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.PauseGroundConstraint)
		{
			m_entity.GetEntity<AliveEntity>().characterMovement?.PauseGroundConstraint(TimeManager.fixedDeltaTime);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ShowSkillProcessBar)
		{
			SkillUIEventProcess.SkillUIEventInfo skillUIEventInfo = ClassManager.Get<SkillUIEventProcess.SkillUIEventInfo>();
			skillUIEventInfo.entityId = m_entityId;
			skillUIEventInfo.eventType = SkillUIEventProcess.ESkillUIEventType.ShowSkillProcessBar;
			skillUIEventInfo.curSkillId = ((ISkillBehavior)this).skillId;
			skillUIEventInfo.process = 1f - (float)frame / (float)(((ISkillBehavior)this).endFrame - ((ISkillBehavior)this).startFrame);
			VarList varList = VarList.Get();
			varList.AddObject(skillUIEventInfo);
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.SkillUIRefreshEvent, varList);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.SwapCancel && intParam == 0)
		{
			m_aliveData.SetCanSwapCancel(canSwapCancel: true);
		}
	}

	public void UpdateTime(float deltaTime)
	{
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	public override void End()
	{
		base.End();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.Immune || m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.InjectElement)
		{
			for (int i = 0; i < m_toRemoveElements.Count; i++)
			{
				using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
				filterElementTransmitArgs.uniqueId = m_toRemoveElements.get_Item(i);
				entity.Transmit(ETransmitType.FreeElement, filterElementTransmitArgs);
			}
			m_toRemoveElements.Clear();
			return;
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ChangeProperty)
		{
			if (!m_aliveData.aliveProperty.TryGetValueNoRef((int)m_battlePropertyType, out var battlePropertyData) || battlePropertyData.isReadOnly)
			{
				return;
			}
			if (m_data.boolParam)
			{
				if (m_forceId > 0)
				{
					m_aliveData.aliveProperty.RemoveBattlePropertyForceValue((int)m_battlePropertyType, m_forceId);
				}
			}
			else
			{
				battlePropertyData.SetDynamicExtraChangeValue(battlePropertyData.dynamicExtraChangeValue.GetValue() - (float)intParam, 0);
			}
			return;
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.IgnoreGravity)
		{
			m_aliveData.controlProperty.SetCanUseGravity(canUseGravity: true);
			return;
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ChangeGravity)
		{
			m_aliveData.characterControlProperty.SetGravity(enable: false, Vector3.zero);
			m_aliveData.controlProperty.SetCanUseGravity(!m_data.boolParam);
			return;
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.IgnoreCollision)
		{
			m_aliveData.SetPierce(value: false);
			return;
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.PauseGroundConstraint)
		{
			m_aliveData.controlProperty.SetCanUseGravity(canUseGravity: true);
			return;
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.HideModel)
		{
			entity.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.SpecialStateBehavior, EEffectHiddenType.ModelHidden);
			return;
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.IgnoreAirWall)
		{
			m_aliveData.SetCollisionType(m_collisionType);
			return;
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.IgnoreObstacle)
		{
			m_aliveData.SetCollisionType(m_collisionType);
			return;
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.OpenHeadIK)
		{
			m_aliveData.characterControlProperty.ResetLookAtIkPoint();
			m_aliveData.characterControlProperty.SetLookAtIkAngle(m_aliveData.unitConfig.GetLookAtIkAngle());
			return;
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ShowSkillProcessBar)
		{
			SkillUIEventProcess.SkillUIEventInfo skillUIEventInfo = ClassManager.Get<SkillUIEventProcess.SkillUIEventInfo>();
			skillUIEventInfo.entityId = m_entityId;
			skillUIEventInfo.eventType = SkillUIEventProcess.ESkillUIEventType.ShowSkillProcessBar;
			skillUIEventInfo.curSkillId = ((ISkillBehavior)this).skillId;
			skillUIEventInfo.process = 0f;
			VarList varList = VarList.Get();
			varList.AddObject(skillUIEventInfo);
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.SkillUIRefreshEvent, varList);
			return;
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ModifyBindPoint)
		{
			entity.model.RemoveModifyBindPoint(m_data.bindBoneName.GetHashCode());
			return;
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.IgnoreCameraShake)
		{
			CameraManager.ignoreCameraShake = false;
			return;
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ForceOpenSlide)
		{
			m_aliveData.moveProperty.SetForceOpenSlide(_openSlide: false);
			return;
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ForbiddenBoneShake)
		{
			using (ForbiddenBoneShake forbiddenBoneShake = ClassManager.Get<ForbiddenBoneShake>())
			{
				forbiddenBoneShake.forbiddenBodyPart = intParam;
				forbiddenBoneShake.active = false;
				entity.Transmit(ETransmitType.ForbiddenBoneShake, forbiddenBoneShake);
				return;
			}
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.RelieveWaterAreaRestrictions)
		{
			m_aliveData.controlProperty.SetRelieveWaterAreaRestrictions(relieve: false);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.SwapCancel)
		{
			if (intParam == 0)
			{
				m_aliveData.SetCanSwapCancel(canSwapCancel: false);
			}
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.HideUI)
		{
			ApplyHideUI(show: true);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		if (m_appliedHideUIMask != 0)
		{
			ApplyHideUI(show: true);
		}
		m_aliveData = null;
		m_data = default;
		if (m_lookAtAngles != null)
		{
			m_lookAtAngles.Clear();
			m_lookAtAngles = null;
		}
	}
}
