using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldElapse;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.RenderPipeline;
using UnityEngine;
using UnityEngine.Pool;

namespace Lens.Gameplay.Modules.BigWorld;

public class EffectSystem : ISystem, IClass, IUpdate, ITransmit
{
	public struct EffectRuntimeInfo
	{
		public EffectPool.EffectHandleRef effectHandleRef;

		public EffectSourceInfo sourceInfo;

		public EffectDurationType durationType;

		public EEffectBindTarget bindTarget;

		public bool ignoreEntityVisible;

		public bool ignoreAoiEffectCulling;

		public bool animatorTimelineManualUpdate;

		public AudioSourceWrap audioWrap;

		public EffectPool.EffectHandle effectHandler => effectHandleRef.effectHandle;
	}

	public struct EffectTransmitInfo(EffectTransmitArgs rhs, IModel model, Transform transform)
	{
		public int id = rhs.id;

		public EntityHandle source = rhs.source;

		public Vector3 offset = rhs.offset;

		public Vector3 euler = rhs.euler;

		public EEffectBindType bindType = rhs.bindType;

		public EEffectScaleType bindScaleType = rhs.bindScaleType;

		public EEffectRotateType rotateType = rhs.rotateType;

		public string bindPoint = rhs.bindPoint;

		public int duration = rhs.duration;

		public string path = rhs.path;

		public long resourceId = rhs.resourceId;

		public int delayFrame = rhs.delayFrame;

		public bool freezeRotX = rhs.freezeRotX;

		public bool freezeRotY = rhs.freezeRotY;

		public bool freezeRotZ = rhs.freezeRotZ;

		public EffectType effectType = rhs.effectType;

		public bool isHitEffect = rhs.isHitEffect;

		public bool isFollowModelLayer = rhs.isFollowModelLayer;

		public bool ignoreEntityVisible = rhs.ignoreEntityVisible;

		public bool ignoreEntityFade = rhs.ignoreEntityFade;

		public bool ignoreAoiEffectCulling = rhs.ignoreAoiEffectCulling;

		public EffectTag effectTag = rhs.effectTag;

		public int startFrame = rhs.startFrame;

		public Vector3 scale = rhs.scale;

		public bool noRemoveWithEntity = rhs.noRemoveWithEntity;

		public int audioRemoveDelay = rhs.audioRemoveDelay;

		public EEffectBindTarget bindTarget = rhs.bindTarget;

		public bool timelineEffect = rhs.timelineEffect;

		public string mediaPackName = rhs.mediaPackName;

		public bool overrideAudio = rhs.overrideAudio;

		public string audioPackName = rhs.audioPackName;

		public bool manualUpdate = rhs.manualUpdate;

		public int skillId = rhs.skillId;

		public int curSkillFrame = rhs.curSkillFrame;

		public EffectSourceInfo effectSourceInfo = rhs.effectSourceInfo;

		public EffectOwnerType overrideOwnerType = rhs.overrideOwnerType;

		public Action<IEffect> onEffectCreated = rhs.onEffectCreated;

		public IModel model = model;

		public Transform transform = transform;

		public float playSpeedRatio = rhs.playSpeedRatio;
	}

	private struct HideTypeRule
	{
		public EEffectHiddenType type;

		public bool needNotIgnoreVisible;

		public bool needSkillSource;

		public bool needDurationFilter;

		public bool needFollowModelLayer;

		public bool skipCameraBind;

		public bool hideLayer;

		public bool hideStarLink;

		public bool hideFxVisible;

		public bool hideFxVisibleExceptTimeline;

		public bool cameraAlsoHideLayer;

		public bool hideModelEffects;

		public bool affectsWaitRemove;

		public bool skipWhenPassiveSkillEffect;
	}

	public EntityHandle m_entity;

	private BaseData m_data;

	private RenderBevAgent m_renderAgent;

	private List<EffectPool.EffectHandleRef> m_uncontrolEffectRefs = new List<EffectPool.EffectHandleRef>();

	public Dictionary<int, EffectRuntimeInfo> m_effectRuntimeInfos = new Dictionary<int, EffectRuntimeInfo>(16);

	private readonly Dictionary<int, EffectPool.EffectHandleRef> m_vfxHideEffectRefs = new Dictionary<int, EffectPool.EffectHandleRef>();

	private float m_lastFadeWithSkill = 1f;

	private bool m_updatePending;

	private Dictionary<int, EffectTransmitInfo> m_effectTransmitInfos = new Dictionary<int, EffectTransmitInfo>(16);

	private List<EffectPool.EffectHandleRef> m_surroundingEffects = new List<EffectPool.EffectHandleRef>(9);

	private List<IEffect> m_modelEffectList = new List<IEffect>(10);

	private EffectPool.EffectHandleRef m_bulletModelRef;

	private bool m_bulletModelFxHiddenApplied;

	private List<ItemEffectControl> m_ItemEffectList = new List<ItemEffectControl>(10);

	private Dictionary<IEffect, bool> m_recordEffect;

	public Dictionary<int, EffectRuntimeInfo> m_waitRemoveEffects = new Dictionary<int, EffectRuntimeInfo>(16);

	private static readonly HideTypeRule[] s_hideRules;

	private static readonly EEffectHiddenType s_modelEffectMask;

	private static readonly EEffectHiddenType s_waitRemoveMask;

	private float m_resonanceRotateRadius;

	private Transform m_vfx_central;

	private float m_rotateAroundAngle;

	private bool isDying;

	private bool isShow;

	private float m_dyingTime;

	private float m_delaySolveTime;

	private float m_dissolveTime;

	private float m_speed = 1f;

	private float dissolveFade = 1f;

	private bool m_blockEffect;

	private bool m_ignoreAoiEffectCulling;

	private bool ignorePause;

	private AvatarEffectAgent m_AvatarAgent => (m_entity.GetEntity<AliveEntity>()?.model as ModelControl)?.effectAgent;

	internal bool requiresImmediateUpdate
	{
		get
		{
			if (!isDying)
			{
				return m_updatePending;
			}
			return true;
		}
	}

	private EffectHiddenData m_hiddenState => m_entity?.GetEntity<AliveEntity>()?.data?.controlProperty.EffectHideData;

	private EEffectHiddenType m_activeHideMask
	{
		get
		{
			EEffectHiddenType eEffectHiddenType = m_hiddenState?.activeMask ?? EEffectHiddenType.None;
			EntityHandle entity = m_entity;
			if (entity != null && entity.GetEntity<AliveEntity>()?.data?.isMainControl == false)
			{
				eEffectHiddenType |= EEffectHiddenType.EffectFxVisibleHidden;
			}
			return eEffectHiddenType;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool blockEffect
	{
		get
		{
			return m_blockEffect;
		}
		set
		{
			if (m_blockEffect != value)
			{
				m_blockEffect = value;
				SetAllEffectActive(!m_blockEffect);
			}
		}
	}

	public string className { get; set; } = "EffectSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => true;

	static EffectSystem()
	{
		s_hideRules = new HideTypeRule[8]
		{
			new HideTypeRule
			{
				type = EEffectHiddenType.AllHidden,
				needNotIgnoreVisible = true,
				hideLayer = true,
				hideStarLink = true,
				hideFxVisible = true,
				hideModelEffects = true,
				affectsWaitRemove = true
			},
			new HideTypeRule
			{
				type = EEffectHiddenType.KiBoCatch,
				needSkillSource = true,
				hideLayer = true,
				hideStarLink = true,
				hideFxVisible = true,
				hideModelEffects = true,
				affectsWaitRemove = true
			},
			new HideTypeRule
			{
				type = EEffectHiddenType.SkillHidden,
				needSkillSource = true,
				hideLayer = true,
				hideStarLink = true,
				hideFxVisible = true,
				affectsWaitRemove = true
			},
			new HideTypeRule
			{
				type = EEffectHiddenType.BackGround,
				needNotIgnoreVisible = true,
				needDurationFilter = true,
				hideLayer = true,
				hideModelEffects = true,
				skipWhenPassiveSkillEffect = true
			},
			new HideTypeRule
			{
				type = EEffectHiddenType.PetControlHidden,
				needNotIgnoreVisible = true,
				needDurationFilter = true,
				hideLayer = true,
				hideModelEffects = true
			},
			new HideTypeRule
			{
				type = EEffectHiddenType.ModelHidden,
				needNotIgnoreVisible = true,
				needDurationFilter = true,
				needFollowModelLayer = true,
				hideLayer = true,
				hideModelEffects = true
			},
			new HideTypeRule
			{
				type = EEffectHiddenType.EffectFxVisibleHidden,
				skipCameraBind = true,
				hideFxVisible = true,
				cameraAlsoHideLayer = true,
				affectsWaitRemove = true
			},
			new HideTypeRule
			{
				type = EEffectHiddenType.EffectFxExceptTimelineHidden,
				hideFxVisibleExceptTimeline = true,
				affectsWaitRemove = true
			}
		};
		s_modelEffectMask = EEffectHiddenType.None;
		s_waitRemoveMask = EEffectHiddenType.None;
		HideTypeRule[] array = s_hideRules;
		for (int i = 0; i < array.Length; i++)
		{
			HideTypeRule hideTypeRule = array[i];
			if (hideTypeRule.hideModelEffects)
			{
				s_modelEffectMask |= hideTypeRule.type;
			}
			if (hideTypeRule.affectsWaitRemove)
			{
				s_waitRemoveMask |= hideTypeRule.type;
			}
		}
	}

	private void SetAllEffectActive(bool show)
	{
		foreach (KeyValuePair<int, EffectRuntimeInfo> effectRuntimeInfo in m_effectRuntimeInfos)
		{
			if (!effectRuntimeInfo.Value.ignoreAoiEffectCulling && effectRuntimeInfo.Value.effectHandleRef.IsValid())
			{
				GameObject gameObject = effectRuntimeInfo.Value.effectHandleRef.effect?.gameObject;
				if (!(gameObject == null) && !gameObject.name.Contains("pre_pet_speical_flashlight"))
				{
					gameObject.SetActive(show);
				}
			}
		}
	}

	private void SetIgnoreAoiEffectCulling(bool ignore)
	{
		if (m_ignoreAoiEffectCulling != ignore)
		{
			m_ignoreAoiEffectCulling = ignore;
			if (ignore)
			{
				blockEffect = false;
			}
		}
	}

	private void ClearEffects()
	{
		foreach (EffectPool.EffectHandleRef uncontrolEffectRef in m_uncontrolEffectRefs)
		{
			m_AvatarAgent?.DeAttachEffect(uncontrolEffectRef);
			if (uncontrolEffectRef.effectHandle != null && !uncontrolEffectRef.effectHandle.IsDone)
			{
				EffectManager.FreeEffectHandleRef(uncontrolEffectRef);
			}
		}
		m_uncontrolEffectRefs.Clear();
		List<EffectPool.EffectHandleRef> list = CollectionPool<List<EffectPool.EffectHandleRef>, EffectPool.EffectHandleRef>.Get();
		foreach (KeyValuePair<int, EffectRuntimeInfo> effectRuntimeInfo in m_effectRuntimeInfos)
		{
			list.Add(effectRuntimeInfo.Value.effectHandleRef);
		}
		foreach (EffectPool.EffectHandleRef item in list)
		{
			m_AvatarAgent?.DeAttachEffect(item);
			EffectManager.FreeEffectHandleRef(item, -1);
		}
		list.Clear();
		CollectionPool<List<EffectPool.EffectHandleRef>, EffectPool.EffectHandleRef>.Release(list);
		ClearEffectRuntimeInfos();
		m_effectTransmitInfos.Clear();
		m_waitRemoveEffects.Clear();
	}

	public void OnReset()
	{
		m_vfx_central = null;
		m_speed = 1f;
		HiddenTypeClear();
		RefreshAllEffectVisibility();
		isDying = false;
		m_dissolveTime = 0f;
		dissolveFade = 1f;
		m_bulletModelRef = default;
		m_bulletModelFxHiddenApplied = false;
		ignorePause = false;
		m_ignoreAoiEffectCulling = false;
		m_updatePending = false;
		ClearEffects();
		m_AvatarAgent?.ResetAvatarProperty<float>(AvatarEffectConst.AvatarProperty.Alpha, AvatarEffectConst.Sign.EffectSystem);
		foreach (IEffect modelEffect in m_modelEffectList)
		{
			modelEffect.EffectOwnerType = EffectOwnerType.None;
		}
		for (int i = 0; i < m_ItemEffectList.Count; i++)
		{
			EffectControl effectControl = m_ItemEffectList.get_Item(i).EffectControl;
			if ((bool)effectControl)
			{
				((IEffect)effectControl).Agent.ResetEffectProperty<float>(EffectConst.EffectProperty.Alpha, EffectConst.Sign.AvatarEffectFade);
				((IEffect)effectControl).EffectOwnerType = EffectOwnerType.None;
			}
		}
		m_entity = null;
		m_data = null;
		m_renderAgent = null;
		m_modelEffectList.Clear();
		m_ItemEffectList.Clear();
	}

	private void HiddenTypeClear()
	{
		m_hiddenState?.Clear();
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_data = m_entity.GetEntity<AliveEntity>().data;
		int unitId = IdUtility.GetUnitId(entity.GetEntity<AliveEntity>().data);
		if (unitId > 0)
		{
			m_resonanceRotateRadius = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId).resonanceRotate;
		}
		AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
		m_updatePending = true;
		m_renderAgent = entity2.model?.agentProxy.Get<RenderBevAgent>();
		m_vfx_central = entity2.model?.GetTransform("vfx_central");
		m_modelEffectList.Clear();
		m_ItemEffectList.Clear();
		if (entity2.data.entityType == EEntityType.Bullet)
		{
			BulletData bulletData = m_data as BulletData;
			m_bulletModelRef = bulletData.bulletModelEffectHandle;
			RefreshBulletModelEffectFxVisible();
		}
		else
		{
			IModel model = entity2.model;
			if (model != null)
			{
				model.Gets(ref m_modelEffectList);
				model.Gets(ref m_ItemEffectList);
			}
		}
		foreach (IEffect modelEffect in m_modelEffectList)
		{
			modelEffect.EffectOwnerType = EffectUtil.GetEffectOwnerType(m_entity.GetEntity<AliveEntity>(), isModel: true);
		}
		HiddenTypeClear();
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.background)
		{
			m_updatePending = true;
			return;
		}
		m_updatePending = false;
		using (new ProfilerScopeName("EffectSystem::OnUpdate"))
		{
			if (m_ignoreAoiEffectCulling)
			{
				blockEffect = false;
			}
			else
			{
				float aOIEffectDist2D = m_entity.entity.AOIEffectDist2D;
				if (aOIEffectDist2D >= 0.2f)
				{
					if (m_entity.entity.AOIDist2D > aOIEffectDist2D)
					{
						blockEffect = true;
					}
					else if (m_entity.entity.AOIDist2D < aOIEffectDist2D - 2f)
					{
						blockEffect = false;
					}
				}
				else
				{
					blockEffect = false;
				}
			}
			float num = deltaTime * m_data.timeScale;
			if (isDying && m_dissolveTime > 0f)
			{
				m_delaySolveTime -= num;
				if (m_delaySolveTime <= 0f)
				{
					m_dyingTime += num;
					UpdateDissolveValue(Mathf.Clamp01(m_dyingTime / m_dissolveTime));
				}
			}
			float num2 = dissolveFade;
			float num3 = dissolveFade;
			if (m_renderAgent != null && m_renderAgent.TryGetFadeSetter(out var pSetter))
			{
				if (!isSkillFade(pSetter.layer))
				{
					num2 *= pSetter.value;
				}
				num3 *= pSetter.value;
			}
			m_AvatarAgent?.SetAvatarProperty(AvatarEffectConst.AvatarProperty.Alpha, num2, AvatarEffectConst.Sign.EffectSystem);
			if (!Mathf.Approximately(num3, m_lastFadeWithSkill))
			{
				m_lastFadeWithSkill = num3;
				foreach (KeyValuePair<int, EffectPool.EffectHandleRef> vfxHideEffectRef in m_vfxHideEffectRefs)
				{
					(vfxHideEffectRef.Value.effectHandle?.effectGo)?.Agent.SetAlpha(num3, EffectConst.Sign.AvatarEffect);
				}
			}
			for (int i = 0; i < m_ItemEffectList.Count; i++)
			{
				((IEffect)m_ItemEffectList.get_Item(i).EffectControl)?.Agent.SetAlpha(num2, EffectConst.Sign.AvatarEffectFade);
			}
		}
	}

	private bool isSkillFade(ERenderLayer layer)
	{
		return layer == ERenderLayer.FxBehavior;
	}

	private void RemoveEffectRuntimeInfo(int handleIndex)
	{
		m_effectRuntimeInfos.Remove(handleIndex);
		m_vfxHideEffectRefs.Remove(handleIndex);
	}

	private bool RemoveEffectRuntimeInfo(int handleIndex, out EffectRuntimeInfo info)
	{
		m_vfxHideEffectRefs.Remove(handleIndex);
		return m_effectRuntimeInfos.Remove(handleIndex, out info);
	}

	private void ClearEffectRuntimeInfos()
	{
		m_effectRuntimeInfos.Clear();
		m_vfxHideEffectRefs.Clear();
	}

	private void SurroundingEffect(float deltaTime)
	{
		bool flag = false;
		for (int num = m_surroundingEffects.Count - 1; num >= 0; num--)
		{
			EffectPool.EffectHandleRef effectHandleRef = m_surroundingEffects.get_Item(num);
			if (!effectHandleRef.IsValid() || !effectHandleRef.effectHandle.isUsing)
			{
				flag = true;
				m_surroundingEffects.RemoveAt(num);
			}
		}
		if (flag)
		{
			RefreshSurroundingEffectPosition();
		}
		if (!(m_vfx_central != null))
		{
			return;
		}
		float surroundingEffectRotateSpeed = BattleConfigManager.Data.surroundingEffectRotateSpeed;
		m_rotateAroundAngle += surroundingEffectRotateSpeed * deltaTime;
		if (m_rotateAroundAngle >= 360f)
		{
			m_rotateAroundAngle -= 360f;
		}
		float num2 = 360f / (float)m_surroundingEffects.Count;
		for (int i = 0; i < m_surroundingEffects.Count; i++)
		{
			EffectPool.EffectHandleRef effectHandleRef2 = m_surroundingEffects.get_Item(i);
			if (effectHandleRef2.effect != null && effectHandleRef2.effectHandle.isUsing)
			{
				Vector3 position = m_vfx_central.position;
				position.x += m_resonanceRotateRadius * Mathf.Cos((m_rotateAroundAngle + num2 * (float)i) * (MathF.PI / 180f));
				position.z += m_resonanceRotateRadius * Mathf.Sin((m_rotateAroundAngle + num2 * (float)i) * (MathF.PI / 180f));
				effectHandleRef2.effect.transform.position = position;
			}
		}
	}

	public void OnLateUpdate()
	{
		if (m_entity == null || m_entity.GetEntity<AliveEntity>() == null)
		{
			return;
		}
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.background)
		{
			SurroundingEffect(TimeManager.localDeltaTime);
		}
		foreach (IEffect modelEffect in m_modelEffectList)
		{
			modelEffect.OnLateUpdate();
		}
		for (int i = 0; i < m_ItemEffectList.Count; i++)
		{
			((IEffect)m_ItemEffectList.get_Item(i).EffectControl)?.OnLateUpdate();
		}
	}

	private void CreateRuntimeEffectInfo(EffectTransmitInfo obj, EffectPool.EffectHandleRef effectHandleRef)
	{
		if (obj.noRemoveWithEntity && obj.duration > 0)
		{
			m_uncontrolEffectRefs.Add(effectHandleRef);
			return;
		}
		EffectRuntimeInfo value = default;
		if (obj.duration <= 0)
		{
			value.durationType = EffectDurationType.ManualDuration;
		}
		else
		{
			value.durationType = EffectDurationType.FixedDuration;
		}
		value.sourceInfo = obj.effectSourceInfo;
		value.effectHandleRef = effectHandleRef;
		value.bindTarget = obj.bindTarget;
		value.ignoreEntityVisible = obj.ignoreEntityVisible;
		value.ignoreAoiEffectCulling = obj.ignoreAoiEffectCulling;
		value.animatorTimelineManualUpdate = obj.manualUpdate && obj.effectSourceInfo.effectSourceType == EffectSourceType.AnimatorTimeline;
		m_effectRuntimeInfos.Add(effectHandleRef.handleIndex, value);
	}

	private bool CheckGmBlockEffect(EffectTransmitArgs effectTransmitArgs)
	{
		if (DebugCmdManager.blockDamagePerformance && effectTransmitArgs.isHitEffect)
		{
			return true;
		}
		EntityHandle entityHandle = effectTransmitArgs.source;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			entityHandle = m_entity;
		}
		EEntityType entityType = entityHandle.entity.data.entityType;
		if (DebugCmdManager.blockHeroEffect && (entityType == EEntityType.Hero || entityType == EEntityType.Independent))
		{
			return true;
		}
		if (DebugCmdManager.blockKiboEffect && (entityType == EEntityType.KiBo || entityType == EEntityType.Pet))
		{
			return true;
		}
		if (DebugCmdManager.blockEnvironmentEffect && entityType > EEntityType.NPC)
		{
			return true;
		}
		if (effectTransmitArgs.effectSourceInfo.effectSourceType == EffectSourceType.Bullet && entityType == EEntityType.Bullet && entityHandle.entity.data is BulletData { owner: not null } bulletData && bulletData.owner.IsValid())
		{
			entityType = bulletData.owner.entity.data.entityType;
		}
		EffectSourceType effectSourceType = effectTransmitArgs.effectSourceInfo.effectSourceType;
		switch (entityType)
		{
		case EEntityType.Hero:
		case EEntityType.Independent:
			return effectSourceType switch
			{
				EffectSourceType.Skill => DebugCmdManager.blockHeroSkillEffect, 
				EffectSourceType.Element => DebugCmdManager.blockHeroElementEffect, 
				EffectSourceType.Bullet => DebugCmdManager.blockHeroBulletEffect, 
				_ => false, 
			};
		case EEntityType.Monster:
			return effectSourceType switch
			{
				EffectSourceType.Skill => DebugCmdManager.blockMonsterSkillEffect, 
				EffectSourceType.Element => DebugCmdManager.blockMonsterElementEffect, 
				EffectSourceType.Bullet => DebugCmdManager.blockMonsterBulletEffect, 
				_ => false, 
			};
		case EEntityType.Pet:
			return effectSourceType switch
			{
				EffectSourceType.Skill => DebugCmdManager.blockPetSkillEffect, 
				EffectSourceType.Element => DebugCmdManager.blockPetElementEffect, 
				EffectSourceType.Bullet => DebugCmdManager.blockPetBulletEffect, 
				_ => false, 
			};
		default:
			return false;
		}
	}

	private EffectPool.EffectHandleRef CreateEffect(EffectTransmitArgs effectTransmitArgs)
	{
		using (new ProfilerScopeName("EffectSystem::CreateEffect"))
		{
			if (CheckGmBlockEffect(effectTransmitArgs))
			{
				return EffectPool.EffectHandleRef.s_null;
			}
			Transform transform = m_entity.GetEntity<AliveEntity>().data.transform.GetRawTransform();
			IModel model = m_entity.GetEntity<AliveEntity>()?.model;
			if (effectTransmitArgs.bindTarget == EEffectBindTarget.Camera)
			{
				Camera mainCamera = CameraManager.mainCamera;
				if (mainCamera != null)
				{
					transform = mainCamera.transform;
				}
			}
			else
			{
				if (model != null && !string.IsNullOrEmpty(effectTransmitArgs.bindPoint) && effectTransmitArgs.bindPoint.GetHashCode() != HitEffectUtility.s_none)
				{
					transform = model.GetTransform(effectTransmitArgs.bindPoint);
				}
				if (transform == null)
				{
					transform = m_entity.GetEntity<AliveEntity>().data.transform.GetRawTransform();
				}
			}
			Macro.EffectIgnoreFlag ignore = ((m_entity == EntityManager.ControllingEntity) ? Macro.EffectIgnoreFlag.IgnorePriority : Macro.EffectIgnoreFlag.None);
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			bool forceLowQuality = entity != null && entity.data?.controlProperty?.isForceLowQuality == true;
			if (effectTransmitArgs.id == 0)
			{
				effectTransmitArgs.id = EffectManager.GetEffectId();
			}
			EffectTransmitInfo effectTransmitInfo = new EffectTransmitInfo(effectTransmitArgs, model, transform);
			m_effectTransmitInfos.set_Item(effectTransmitInfo.id, effectTransmitInfo);
			if (AzurWorld.Instance.IsMulitPlayerOnlineMode && Macro.MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT)
			{
				AliveData data = m_entity.GetEntity<AliveEntity>().data;
				if (!data.isMainControl)
				{
					if (data.summonProperty.IsSummon())
					{
						AliveData aliveData = data.owner?.GetEntity<AliveEntity>()?.data;
						if (aliveData != null && (aliveData.entityType == EEntityType.Hero || aliveData.entityType == EEntityType.Independent || aliveData.entityType == EEntityType.Pet))
						{
							return default;
						}
					}
					if (data.entityType == EEntityType.Hero || data.entityType == EEntityType.Independent || data.entityType == EEntityType.Pet)
					{
						return default;
					}
				}
			}
			EffectPool.EffectHandleRef effectHandleRef = EffectManager.GetEffectHandleRef(effectTransmitInfo.path, effectTransmitInfo.id, Macro.EFFECT_ASYNC_INSTANTIATE, OnEffectCreated, ignore, forceLowQuality, effectTransmitInfo.effectTag);
			EffectPool.EffectHandle effectHandle = effectHandleRef.effectHandle;
			if (effectHandleRef.IsValid() && effectHandle.state != EffectPool.EffectHandle.EState.Free)
			{
				effectHandle.RegisterFree(OnFreeCallBack);
				if (ignorePause)
				{
					effectHandle.SetIgnorePause(ignore: true);
				}
				CreateRuntimeEffectInfo(effectTransmitInfo, effectHandleRef);
			}
			else if (effectHandle != null && effectHandle.state == EffectPool.EffectHandle.EState.Free)
			{
				effectHandleRef = EffectPool.EffectHandleRef.s_null;
			}
			return effectHandleRef;
		}
	}

	private void OnEffectCreated(IEffect effect, EffectPool.EffectHandleRef effectRef)
	{
		if (effect == null || !m_entity.IsValid())
		{
			if (m_effectRuntimeInfos.ContainsKey(effectRef.handleIndex))
			{
				RemoveEffectRuntimeInfo(effectRef.handleIndex);
			}
			EffectManager.FreeEffectHandleRef(effectRef, -1);
			return;
		}
		if (!m_effectTransmitInfos.ContainsKey(effectRef.handleIndex))
		{
			MJLog.LogError("特效handleIndex error:{0}", effectRef.effectHandle.effectPath);
			EffectManager.FreeEffectHandleRef(effectRef, -1);
			return;
		}
		EffectTransmitInfo effectTransmitInfo = m_effectTransmitInfos.get_Item(effectRef.handleIndex);
		m_updatePending = true;
		effect.Agent.SetIgnoreAvatarFade(effectTransmitInfo.ignoreEntityFade);
		if (effectTransmitInfo.bindTarget != EEffectBindTarget.Camera)
		{
			if (((AliveData)m_data).controlProperty.isStealth)
			{
				if (effectTransmitInfo.bindType != EEffectBindType.World)
				{
					m_AvatarAgent?.AttachEffect(effectRef);
				}
			}
			else
			{
				m_AvatarAgent?.AttachEffect(effectRef);
			}
		}
		if (blockEffect && !effectTransmitInfo.ignoreAoiEffectCulling)
		{
			effect.gameObject.SetActive(value: false);
		}
		m_effectTransmitInfos.Remove(effectRef.handleIndex);
		EffectLifecycleRecorder.OnCreated(effectRef.handleIndex, effectRef.effectHandle?.effectPath);
		EEffectBindType bindType = effectTransmitInfo.bindType;
		EEffectScaleType bindScaleType = effectTransmitInfo.bindScaleType;
		Vector3 offset = effectTransmitInfo.offset;
		Vector3 euler = effectTransmitInfo.euler;
		effect.isHitEffect = effectTransmitInfo.isHitEffect;
		effect.FreezeRotation(effectTransmitInfo.freezeRotX, effectTransmitInfo.freezeRotY, effectTransmitInfo.freezeRotZ);
		effect.isSkillSourceEffect = IsSkillSourceType(effectTransmitInfo.effectSourceInfo.effectSourceType);
		if (effectTransmitInfo.overrideOwnerType != EffectOwnerType.None)
		{
			effect.EffectOwnerType = effectTransmitInfo.overrideOwnerType;
		}
		else
		{
			effect.EffectOwnerType = EffectUtil.GetEffectOwnerType(m_entity.GetEntity<AliveEntity>());
		}
		Quaternion quaternion = Quaternion.Euler(euler);
		if (effectTransmitInfo.rotateType == EEffectRotateType.BindPoint || effectTransmitInfo.rotateType == EEffectRotateType.Target)
		{
			quaternion = effectTransmitInfo.transform.rotation * quaternion;
		}
		try
		{
			if (effect is EffectControl effectControl)
			{
				effectControl.SetOwnerEntityId(m_data.entityId);
			}
			effect.Bind(effectTransmitInfo.model, effectTransmitInfo.transform, offset, bindType, bindScaleType, effectTransmitInfo.duration, quaternion, effectTransmitInfo.scale, m_entity.GetEntity<AliveEntity>().data.campType, m_entity.GetEntity<AliveEntity>().data.entityType, effectRef, effectTransmitInfo.effectType, effectTransmitInfo.rotateType);
		}
		catch (Exception ex)
		{
			MJLog.LogError("EffectSystem::OnEffectCreated Bind failed, entity={0}, handleIndex={1}, state={2}, freeTime={3}, path={4}, exception={5}", m_data?.entityId ?? 0, effectRef.handleIndex, effectRef.effectHandle?.state, effectRef.effectHandle?.freeTime, effectRef.effectHandle?.effectPath, ex.ToString(), ELogModule.Effect);
			m_AvatarAgent?.DeAttachEffect(effectRef);
			EffectManager.FreeEffectHandleRefImmediately(effectRef);
			return;
		}
		if (effectRef.effectHandle == null || effectRef.effectHandle.state == EffectPool.EffectHandle.EState.Free)
		{
			MJLog.LogError("特效:{0} 时长为{1}，有问题", effect.EffectName, effectTransmitInfo.duration);
		}
		if (bindType == EEffectBindType.Local)
		{
			effectRef.effectHandle?.RegisterBindEntityHandle(m_entity);
		}
		if (!string.IsNullOrEmpty(effectTransmitInfo.mediaPackName))
		{
			TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(effectTransmitInfo.mediaPackName);
			if (mediaPack != null)
			{
				effect.isFollowModelLayer = mediaPack.vfxHide;
				if (mediaPack.vfxHide && effectTransmitInfo.bindTarget != EEffectBindTarget.Camera && !effect.Agent.ignoreAvatarFade && (!effectTransmitInfo.noRemoveWithEntity || effectTransmitInfo.duration <= 0))
				{
					m_vfxHideEffectRefs.set_Item(effectRef.handleIndex, effectRef);
					if (!Mathf.Approximately(m_lastFadeWithSkill, 1f))
					{
						effect.Agent.SetAlpha(m_lastFadeWithSkill, EffectConst.Sign.AvatarEffect);
					}
				}
				GameObject node = (mediaPack.vfxMissle ? effect.gameObject : m_entity.GetEntity<AliveEntity>().model?.gameObject);
				if (effectTransmitInfo.source != null)
				{
					bool isLocal = EntityUtility.IsPlayerCampMainControl(effectTransmitInfo.source.GetEntity<AliveEntity>().data);
					if (effectTransmitInfo.overrideAudio)
					{
						effect.atomSourceWrap = MediaPackUtility.MediaPackPlayAudioByAudioPack(node, effectTransmitInfo.audioPackName, effect.transform, isLocal, m_entity, effectTransmitInfo.audioRemoveDelay);
					}
					else
					{
						effect.atomSourceWrap = MediaPackUtility.MediaPackPlayAudioByMediaPack(node, mediaPack, effect.transform, isLocal, m_entity, effectTransmitInfo.audioRemoveDelay);
					}
				}
				else
				{
					bool isLocal2 = EntityUtility.IsPlayerCampMainControl(m_entity.GetEntity<AliveEntity>().data);
					if (effectTransmitInfo.overrideAudio)
					{
						effect.atomSourceWrap = MediaPackUtility.MediaPackPlayAudioByAudioPack(node, effectTransmitInfo.audioPackName, effect.transform, isLocal2, m_entity, effectTransmitInfo.audioRemoveDelay);
					}
					else
					{
						effect.atomSourceWrap = MediaPackUtility.MediaPackPlayAudioByMediaPack(node, mediaPack, effect.transform, isLocal2, m_entity, effectTransmitInfo.audioRemoveDelay);
					}
				}
			}
			if (m_effectRuntimeInfos.TryGetValue(effectRef.handleIndex, out var value))
			{
				value.audioWrap = effect.atomSourceWrap;
				m_effectRuntimeInfos.set_Item(effectRef.handleIndex, value);
			}
		}
		bool manualUpdate = effectTransmitInfo.manualUpdate && effectTransmitInfo.effectSourceInfo.effectSourceType == EffectSourceType.AnimatorTimeline;
		effect.SetManualUpdate(manualUpdate);
		if (!effectTransmitInfo.manualUpdate && effectTransmitInfo.startFrame > 0)
		{
			effect.Play(effectTransmitInfo.startFrame);
		}
		else
		{
			effect.Play();
		}
		EffectLifecycleRecorder.OnPlayed(effectRef.handleIndex);
		effect.Agent.SetSpeed((effectTransmitInfo.playSpeedRatio > 0f) ? effectTransmitInfo.playSpeedRatio : 1f, EffectConst.Sign.RawSpeed);
		if (m_speed != 1f)
		{
			effect.Agent.SetSpeed(m_speed, EffectConst.Sign.EffectSystem);
		}
		effect.RefreshParticlePlaybackSpeed();
		ControlProperty controlProperty = m_entity.GetEntity<AliveEntity>()?.data?.controlProperty;
		if (controlProperty != null && controlProperty.isForceLowQuality && effectRef.effect is EffectControl effectControl2 && effectControl2.TryGetComponent<EffectLODTool>(out var component))
		{
			component.SetForceLowQuality(force: true);
		}
		effectTransmitInfo.onEffectCreated?.Invoke(effect);
		int layer = (effectTransmitInfo.timelineEffect ? Macro.timeLineLayer : Macro.fxLayer);
		effect.SetLayer(layer);
		EEffectHiddenType activeHideMask = m_activeHideMask;
		if (activeHideMask != EEffectHiddenType.None)
		{
			if (!m_effectRuntimeInfos.TryGetValue(effectRef.handleIndex, out var value2))
			{
				value2 = new EffectRuntimeInfo
				{
					sourceInfo = effectTransmitInfo.effectSourceInfo,
					durationType = ((effectTransmitInfo.duration > 0) ? EffectDurationType.FixedDuration : EffectDurationType.ManualDuration),
					bindTarget = effectTransmitInfo.bindTarget,
					ignoreEntityVisible = effectTransmitInfo.ignoreEntityVisible
				};
			}
			ApplyVisibilityToEffect(effect, value2, activeHideMask, fullReset: false);
		}
		EffectPool.EffectHandle effectHandle = effectRef.effectHandle;
		EffectManager.ApplyEffectShowByTag(effectHandle);
		if (effectHandle.effectTag != EffectTag.None)
		{
			effectHandle.Agent.ReapplyEffectProperty(EffectConst.EffectProperty.Show);
		}
		EntityHandle entityHandle = m_entity;
		BulletEntity entity = m_entity.GetEntity<BulletEntity>();
		if (entity != null)
		{
			entityHandle = entity.data?.owner;
		}
		if (KiboDuelAPI.IsInKiBoDuel() || (entityHandle.GetEntity<AliveEntity>() is MonsterEntity monsterEntity && monsterEntity.GetMonsterScene() == EEntityScene.BattlePerform))
		{
			EffectControl effectControl3 = effect as EffectControl;
			if ((bool)effectControl3)
			{
				try
				{
					foreach (GameObject item in effectControl3.hidenFx)
					{
						if (item != null)
						{
							item.layer = Macro.hiddenLayer;
						}
					}
				}
				catch (UnassignedReferenceException ex2)
				{
					MJLog.LogError("effect name = {0}", effectControl3.gameObject.name);
					MJLog.LogError(ex2.Message);
				}
				foreach (EffectFXPostProcessManagerPs effectFXPostProcessManagerP in effectControl3.effectFXPostProcessManagerPs)
				{
					effectFXPostProcessManagerP.enabled = false;
				}
			}
		}
		if (bindType == EEffectBindType.Surround)
		{
			AddSurroundingEffect(effect, effectRef);
		}
		if (effectTransmitInfo.skillId > 0 && VisualizeDebugManager.GetMediaPackRecordStatus())
		{
			VisualizeDebugManager.RecordMedia(effectTransmitInfo.mediaPackName, effect.transform.name, effectTransmitInfo.skillId, effectTransmitInfo.curSkillFrame);
		}
	}

	private void OnFreeCallBack(int handleIndex)
	{
		if (RemoveEffectRuntimeInfo(handleIndex, out var info))
		{
			m_AvatarAgent?.DeAttachEffect(info.effectHandleRef);
			if (info.audioWrap.IsValid())
			{
				EntitySoundUtility.Unregister(m_entity, info.audioWrap);
			}
		}
		if (m_waitRemoveEffects.ContainsKey(handleIndex))
		{
			m_waitRemoveEffects.Remove(handleIndex);
		}
	}

	private void RefreshSurroundingEffectPosition(bool active = true)
	{
		float num = 360f / (float)m_surroundingEffects.Count;
		for (int i = 0; i < m_surroundingEffects.Count; i++)
		{
			EffectPool.EffectHandleRef effectHandleRef = m_surroundingEffects.get_Item(i);
			if (effectHandleRef.effect != null && effectHandleRef.effectHandle.isUsing && !(m_vfx_central == null))
			{
				Vector3 position = m_vfx_central.position;
				position.x += m_resonanceRotateRadius * Mathf.Cos(m_rotateAroundAngle + num * (float)i * (MathF.PI / 180f));
				position.z += m_resonanceRotateRadius * Mathf.Sin(m_rotateAroundAngle + num * (float)i * (MathF.PI / 180f));
				effectHandleRef.effect.transform.position = (active ? position : new Vector3(0f, 1919f, 0f));
			}
		}
	}

	private void AddSurroundingEffect(IEffect e, EffectPool.EffectHandleRef effectHandleRef)
	{
		m_surroundingEffects.Add(effectHandleRef);
		RefreshSurroundingEffectPosition();
	}

	public void StartDissolve(DissolveArgs args)
	{
		m_updatePending = true;
		isShow = args.isShow;
		m_dissolveTime = args.dissolveTime;
		m_delaySolveTime = args.delaySolveTime;
		isDying = m_dissolveTime > 0f;
		m_dyingTime = 0f;
		UpdateDissolveValue((!(m_dissolveTime > 0f)) ? 1 : 0);
	}

	public void UpdateDissolveValue(float dissolveValue)
	{
		if (dissolveValue >= 1f)
		{
			isDying = false;
		}
		if (isShow)
		{
			dissolveValue = 1f - dissolveValue;
		}
		dissolveFade = Mathf.Pow(1f - dissolveValue, 5f);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.CreateEffect || type == ETransmitType.EffectChangeActive || type == ETransmitType.EffectIgnoreAoiCulling || type == ETransmitType.Pause || type == ETransmitType.Resume || type == ETransmitType.LeaveRide)
		{
			m_updatePending = true;
		}
		switch (type)
		{
		case ETransmitType.CreateEffect:
			if (!AzurWorld.HomeMgr.isInHome || AzurWorld.HomeMgr.IsShowEffect)
			{
				EffectTransmitArgs effectTransmitArgs2 = args as EffectTransmitArgs;
				effectTransmitArgs2.effectHandleRef = CreateEffect(effectTransmitArgs2);
			}
			return;
		case ETransmitType.RemoveEffect:
		{
			EffectTransmitArgs effectTransmitArgs3 = args as EffectTransmitArgs;
			if (m_effectRuntimeInfos.TryGetValue(effectTransmitArgs3.id, out var value4))
			{
				if (value4.effectHandler.IsDone)
				{
					value4.effectHandler.Agent.SetSpeed(1f, EffectConst.Sign.EffectSystem);
				}
				m_AvatarAgent?.DeAttachEffect(value4.effectHandleRef);
				EffectManager.FreeEffectHandleRef(value4.effectHandleRef);
				RemoveEffectRuntimeInfo(effectTransmitArgs3.id);
				if (value4.effectHandleRef.IsValid())
				{
					m_waitRemoveEffects.TryAdd(effectTransmitArgs3.id, value4);
				}
			}
			return;
		}
		case ETransmitType.FreshEffect:
		{
			EffectTransmitArgs effectTransmitArgs4 = args as EffectTransmitArgs;
			if (m_effectRuntimeInfos.TryGetValue(effectTransmitArgs4.id, out var value5))
			{
				value5.effectHandler.effectGo.transform.rotation = Quaternion.Euler(effectTransmitArgs4.euler);
				value5.effectHandler.effectGo.transform.position = effectTransmitArgs4.offset;
			}
			return;
		}
		case ETransmitType.RemoveEffectImmediately:
		{
			if (args is EffectTransmitArgs effectTransmitArgs5 && m_effectRuntimeInfos.TryGetValue(effectTransmitArgs5.id, out var value6))
			{
				m_AvatarAgent?.DeAttachEffect(value6.effectHandleRef);
				EffectManager.FreeEffectHandleRefImmediately(value6.effectHandleRef);
				RemoveEffectRuntimeInfo(effectTransmitArgs5.id);
			}
			return;
		}
		case ETransmitType.ExitEffect:
		{
			EffectTransmitArgs effectTransmitArgs = args as EffectTransmitArgs;
			if (!m_effectRuntimeInfos.TryGetValue(effectTransmitArgs.id, out var value))
			{
				return;
			}
			EffectPool.EffectHandle effectHandler = value.effectHandler;
			if (effectHandler == null)
			{
				return;
			}
			IEffect effectGo = effectHandler.effectGo;
			if (effectGo != null)
			{
				if (value.effectHandler.isUsing)
				{
					effectGo.ReBindParent(null);
				}
			}
			else
			{
				effectHandler.UnRebindParentOnComplete();
			}
			return;
		}
		case ETransmitType.ExitEntity:
		{
			EffectTransmitArgs obj2 = args as EffectTransmitArgs;
			if (!m_effectRuntimeInfos.TryGetValue(obj2.id, out var value3) || value3.durationType != EffectDurationType.FixedDuration)
			{
				return;
			}
			EffectPool.EffectHandle effectHandler3 = value3.effectHandler;
			if (effectHandler3 == null)
			{
				return;
			}
			IEffect effectGo3 = effectHandler3.effectGo;
			if (effectGo3 != null)
			{
				m_AvatarAgent?.DeAttachEffect(value3.effectHandleRef);
				if (effectHandler3.isUsing)
				{
					effectGo3.ReBindParent(null);
					RemoveEffectRuntimeInfo(obj2.id);
				}
				return;
			}
			effectHandler3.UnRebindParentOnComplete();
			effectHandler3.RegisterComplete((IEffect e, EffectPool.EffectHandleRef effectRef) =>
			{
				if (effectRef.effectHandle.isUsing)
				{
					m_AvatarAgent?.DeAttachEffect(effectRef);
					RemoveEffectRuntimeInfo(obj2.id);
				}
			});
			return;
		}
		case ETransmitType.RebindEffect:
		{
			EffectTransmitArgs obj = args as EffectTransmitArgs;
			if (!m_effectRuntimeInfos.TryGetValue(obj.id, out var value2))
			{
				return;
			}
			EffectPool.EffectHandle effectHandler2 = value2.effectHandler;
			if (effectHandler2 == null)
			{
				return;
			}
			IEffect effectGo2 = effectHandler2.effectGo;
			if (effectGo2 != null)
			{
				if (effectHandler2.isUsing)
				{
					effectGo2.transform.position = m_entity.GetEntity<AliveEntity>().transform.position + obj.offset;
				}
				return;
			}
			effectHandler2.RegisterComplete((IEffect e, EffectPool.EffectHandleRef effectRef) =>
			{
				if (effectHandler2.isUsing)
				{
					e.transform.position = m_entity.GetEntity<AliveEntity>().transform.position + obj.offset;
				}
			});
			return;
		}
		case ETransmitType.FreezeFrame:
		{
			FreezeFrameTransmitArgs freezeFrameTransmitArgs = args as FreezeFrameTransmitArgs;
			if (Macro.OPEN_FREEZE_FRAME_EFFECT_TIMESCALE_OPTIMIZATION)
			{
				bool flag = m_data.freezeFrame && m_data.freezeWithStopEffect;
				OnSelfTimeScaleChange(flag ? freezeFrameTransmitArgs.speed : m_speed, flag, m_data.freezeWithStopHitEffect);
			}
			else
			{
				OnSelfTimeScaleChange(m_data.freezeFrame ? freezeFrameTransmitArgs.speed : m_speed, stopEffect: false, stopHitEffect: false);
			}
			return;
		}
		case ETransmitType.SwitchHeroFinish:
			if (args is SwitchHeroFinishArgs { isEnter: false })
			{
				RefreshSurroundingEffectPosition(active: false);
			}
			return;
		case ETransmitType.EffectChangeActive:
			if (args is EffectChangeActiveArgs effectChangeActiveArgs)
			{
				SetEffectActive(effectChangeActiveArgs.hideType, effectChangeActiveArgs.isHide, effectChangeActiveArgs.resetHiddenType);
			}
			return;
		case ETransmitType.DyingDissolve:
		{
			DissolveArgs args2 = args as DissolveArgs;
			StartDissolve(args2);
			return;
		}
		case ETransmitType.ChangeEffectSpeed:
		{
			ChangeEffectSpeedArgs changeEffectSpeedArgs = args as ChangeEffectSpeedArgs;
			ChangeEffectSpeed(changeEffectSpeedArgs.speed, changeEffectSpeedArgs.resume);
			return;
		}
		case ETransmitType.EffectIgnorePause:
			if (!(args is ChangeEffectIgnorePauseArgs changeEffectIgnorePauseArgs))
			{
				return;
			}
			ignorePause = changeEffectIgnorePauseArgs.isIgnore;
			foreach (KeyValuePair<int, EffectRuntimeInfo> effectRuntimeInfo in m_effectRuntimeInfos)
			{
				effectRuntimeInfo.Value.effectHandler?.SetIgnorePause(ignorePause);
			}
			if (ignorePause)
			{
				SetEffectPaused(isPaused: false);
			}
			return;
		case ETransmitType.EffectIgnoreAoiCulling:
			if (args is GenericBoolTransmitArgs genericBoolTransmitArgs)
			{
				SetIgnoreAoiEffectCulling(genericBoolTransmitArgs.value);
				return;
			}
			break;
		}
		switch (type)
		{
		case ETransmitType.Pause:
			if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.Effect))
			{
				SetEffectPaused(isPaused: true);
			}
			break;
		case ETransmitType.Resume:
			SetEffectPaused(isPaused: false);
			break;
		case ETransmitType.StopSkillEffect:
		{
			List<EffectPool.EffectHandleRef> list3 = CollectionPool<List<EffectPool.EffectHandleRef>, EffectPool.EffectHandleRef>.Get();
			foreach (EffectRuntimeInfo value9 in m_effectRuntimeInfos.Values)
			{
				if (value9.sourceInfo.effectSourceType == EffectSourceType.Skill)
				{
					list3.Add(value9.effectHandleRef);
				}
			}
			foreach (EffectPool.EffectHandleRef item in list3)
			{
				if (m_effectRuntimeInfos.ContainsKey(item.handleIndex))
				{
					RemoveEffectRuntimeInfo(item.handleIndex);
				}
				m_AvatarAgent?.DeAttachEffect(item);
			}
			foreach (EffectPool.EffectHandleRef item2 in list3)
			{
				EffectManager.FreeEffectHandleRef(item2, -1);
			}
			CollectionPool<List<EffectPool.EffectHandleRef>, EffectPool.EffectHandleRef>.Release(list3);
			break;
		}
		case ETransmitType.ClearEffect:
		{
			List<EffectPool.EffectHandleRef> list = CollectionPool<List<EffectPool.EffectHandleRef>, EffectPool.EffectHandleRef>.Get();
			foreach (KeyValuePair<int, EffectRuntimeInfo> effectRuntimeInfo2 in m_effectRuntimeInfos)
			{
				list.Add(effectRuntimeInfo2.Value.effectHandleRef);
			}
			foreach (EffectPool.EffectHandleRef item3 in list)
			{
				m_AvatarAgent?.DeAttachEffect(item3);
				EffectManager.FreeEffectHandleRef(item3, -1);
			}
			list.Clear();
			CollectionPool<List<EffectPool.EffectHandleRef>, EffectPool.EffectHandleRef>.Release(list);
			ClearEffectRuntimeInfos();
			break;
		}
		case ETransmitType.ShowOrHideEffect:
		{
			EffectShowOrHideArgs effectShowOrHideArgs = args as EffectShowOrHideArgs;
			if (m_effectRuntimeInfos.TryGetValue(effectShowOrHideArgs.effectId, out var value7))
			{
				value7.effectHandler?.effectGo?.gameObject.SetActive(effectShowOrHideArgs.isShow);
			}
			break;
		}
		case ETransmitType.EffectControlRotate:
		{
			EffectControlRotateArgs effectControlRotateArgs = args as EffectControlRotateArgs;
			if (!m_effectRuntimeInfos.TryGetValue(effectControlRotateArgs.effectId, out var value8))
			{
				break;
			}
			EffectPool.EffectHandle effectHandler4 = value8.effectHandler;
			if (effectHandler4 != null)
			{
				IEffect effectGo4 = effectHandler4.effectGo;
				if (effectGo4 != null)
				{
					effectGo4.transform.rotation = effectControlRotateArgs.rotation;
				}
			}
			break;
		}
		case ETransmitType.FreeEffect:
		{
			List<EffectPool.EffectHandleRef> list2 = CollectionPool<List<EffectPool.EffectHandleRef>, EffectPool.EffectHandleRef>.Get();
			foreach (KeyValuePair<int, EffectRuntimeInfo> effectRuntimeInfo3 in m_effectRuntimeInfos)
			{
				list2.Add(effectRuntimeInfo3.Value.effectHandleRef);
			}
			foreach (EffectPool.EffectHandleRef item4 in list2)
			{
				m_AvatarAgent?.DeAttachEffect(item4);
				EffectManager.FreeEffectHandleRef(item4);
			}
			list2.Clear();
			CollectionPool<List<EffectPool.EffectHandleRef>, EffectPool.EffectHandleRef>.Release(list2);
			ClearEffectRuntimeInfos();
			break;
		}
		case ETransmitType.LeaveRide:
			if (Macro.MOUNT_PRELOAD)
			{
				dissolveFade = 1f;
				m_speed = 1f;
				isDying = false;
				m_dissolveTime = 0f;
			}
			break;
		}
	}

	private void SetEffectActive(EEffectHiddenType hiddenType, bool hidden, bool resetHiddenType = false)
	{
		EffectHiddenData hiddenState = m_hiddenState;
		if (hiddenState != null)
		{
			if (resetHiddenType)
			{
				hiddenState[hiddenType] = 0;
			}
			else
			{
				int num = hiddenState[hiddenType];
				hiddenState[hiddenType] = (hidden ? (num + 1) : Mathf.Max(num - 1, 0));
			}
			RefreshAllEffectVisibility();
		}
	}

	private static bool IsSkillSourceType(EffectSourceType source)
	{
		if (source != EffectSourceType.Skill && source != EffectSourceType.Bullet)
		{
			return source == EffectSourceType.Element;
		}
		return true;
	}

	private static bool ShouldHideByDuration(EffectDurationType durationType, bool isBind)
	{
		if (durationType != EffectDurationType.ManualDuration)
		{
			return (durationType == EffectDurationType.FixedDuration) & isBind;
		}
		return true;
	}

	private void ApplyVisibilityToEffect(IEffect effect, EffectRuntimeInfo info, EEffectHiddenType mask, bool fullReset)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		for (int i = 0; i < s_hideRules.Length; i++)
		{
			ref HideTypeRule reference = ref s_hideRules[i];
			if ((mask & reference.type) != 0 && (!reference.needNotIgnoreVisible || !info.ignoreEntityVisible) && (!reference.needSkillSource || IsSkillSourceType(info.sourceInfo.effectSourceType)) && (!reference.needDurationFilter || ShouldHideByDuration(info.durationType, effect.isBind)) && (!reference.needFollowModelLayer || effect.isFollowModelLayer) && (!reference.skipCameraBind || info.bindTarget != EEffectBindTarget.Camera) && (!reference.skipWhenPassiveSkillEffect || info.sourceInfo.effectSourceType != EffectSourceType.Skill || m_entity.GetEntity<AliveEntity>()?.data?.controlProperty?.passiveSkillEffectVisible != true))
			{
				if (reference.hideLayer)
				{
					flag = true;
				}
				if (reference.hideStarLink)
				{
					flag2 = true;
				}
				if (reference.hideFxVisible)
				{
					flag3 = true;
				}
				if (reference.hideFxVisibleExceptTimeline)
				{
					flag4 = true;
				}
				if (reference.cameraAlsoHideLayer && info.bindTarget == EEffectBindTarget.Camera)
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			effect.SetLayer(Macro.hiddenLayer);
		}
		else if (fullReset)
		{
			effect.ResetLayer();
		}
		if (flag2)
		{
			effect.StarLinkFxHidden();
		}
		else if (fullReset)
		{
			effect.StarLinkFxShow();
		}
		if (flag3)
		{
			effect.SetEffectFxVisible(isVisible: false);
		}
		else if (flag4)
		{
			effect.SetEffectFxVisible(isVisible: false, ignoreTimeline: true);
		}
		else
		{
			effect.SetEffectFxVisible(isVisible: true);
		}
		if (fullReset && mask == EEffectHiddenType.None)
		{
			effect.ResumeCulledStartupPlayback();
		}
	}

	private void RefreshEffectList(Dictionary<int, EffectRuntimeInfo> list, EEffectHiddenType mask, bool fullReset)
	{
		foreach (KeyValuePair<int, EffectRuntimeInfo> item in list)
		{
			EffectRuntimeInfo value = item.Value;
			EffectPool.EffectHandle effectHandler = value.effectHandler;
			if (effectHandler == null)
			{
				continue;
			}
			IEffect effectGo = effectHandler.effectGo;
			if (effectGo != null)
			{
				ApplyVisibilityToEffect(effectGo, value, mask, fullReset);
				continue;
			}
			EffectRuntimeInfo captured = value;
			EEffectHiddenType capturedMask = mask;
			effectHandler.RegisterComplete((IEffect e, EffectPool.EffectHandleRef _) =>
			{
				ApplyVisibilityToEffect(e, captured, capturedMask, fullReset);
			});
		}
	}

	private void RefreshModelVisibility(bool hide)
	{
		foreach (IEffect modelEffect in m_modelEffectList)
		{
			if (hide)
			{
				modelEffect.SetLayer(Macro.hiddenLayer);
			}
			else
			{
				modelEffect.ResetLayer();
			}
		}
		if (m_bulletModelRef.IsValid())
		{
			EffectPool.EffectHandle effectHandle = m_bulletModelRef.effectHandle;
			if (effectHandle.IsDone)
			{
				if (hide)
				{
					effectHandle.effectGo.SetLayer(Macro.hiddenLayer);
				}
				else
				{
					effectHandle.effectGo.ResetLayer();
				}
			}
			else if (hide)
			{
				effectHandle.SetLayerOnComplete(Macro.hiddenLayer);
			}
			else
			{
				effectHandle.ResetLayerOnComplete();
			}
		}
		for (int i = 0; i < m_ItemEffectList.Count; i++)
		{
			if (hide)
			{
				m_ItemEffectList.get_Item(i).SetLayer(Macro.hiddenLayer);
			}
			else
			{
				m_ItemEffectList.get_Item(i).ResetLayer();
			}
		}
	}

	private void RefreshBulletModelEffectFxVisible()
	{
		if (!m_bulletModelRef.IsValid())
		{
			return;
		}
		EffectPool.EffectHandle effectHandle = m_bulletModelRef.effectHandle;
		if (effectHandle == null || effectHandle.isDestroyed)
		{
			return;
		}
		effectHandle.RegisterComplete((IEffect effect, EffectPool.EffectHandleRef _) =>
		{
			if (effect != null)
			{
				ApplyBulletModelEffectFxVisible(effect);
			}
		});
	}

	private void ApplyBulletModelEffectFxVisible(IEffect effect)
	{
		EEffectHiddenType activeHideMask = m_activeHideMask;
		bool flag = (activeHideMask & (EEffectHiddenType.KiBoCatch | EEffectHiddenType.SkillHidden | EEffectHiddenType.EffectFxVisibleHidden | EEffectHiddenType.AllHidden)) != 0;
		bool flag2 = (activeHideMask & EEffectHiddenType.EffectFxExceptTimelineHidden) != 0;
		if (flag | flag2)
		{
			if (!m_bulletModelFxHiddenApplied)
			{
				effect.SetEffectFxVisible(isVisible: false, !flag);
				m_bulletModelFxHiddenApplied = true;
			}
		}
		else if (m_bulletModelFxHiddenApplied)
		{
			effect.SetEffectFxVisible(isVisible: true);
			m_bulletModelFxHiddenApplied = false;
		}
	}

	private void RefreshAllEffectVisibility()
	{
		EffectHiddenData hiddenState = m_hiddenState;
		EEffectHiddenType activeHideMask = m_activeHideMask;
		RefreshEffectList(m_effectRuntimeInfos, activeHideMask, fullReset: true);
		RefreshEffectList(m_waitRemoveEffects, activeHideMask & s_waitRemoveMask, fullReset: false);
		RefreshModelVisibility(hiddenState?.IsAnyActive(s_modelEffectMask) ?? false);
		RefreshBulletModelEffectFxVisible();
	}

	private void OnSelfTimeScaleChange(float timescale, bool stopEffect, bool stopHitEffect)
	{
		foreach (KeyValuePair<int, EffectRuntimeInfo> effectRuntimeInfo in m_effectRuntimeInfos)
		{
			EffectPool.EffectHandle effectHandler = effectRuntimeInfo.Value.effectHandler;
			if (effectHandler == null || effectHandler.effectGo is EffectControl { autoSimulate: false })
			{
				continue;
			}
			bool flag = false;
			flag = ((!effectHandler.IsDone) ? m_effectTransmitInfos.get_Item(effectHandler.handleIndex).isHitEffect : effectHandler.effectGo.isHitEffect);
			if (!Macro.OPEN_FREEZE_FRAME_EFFECT_TIMESCALE_OPTIMIZATION)
			{
				if (m_data.freezeWithStopHitEffect || !flag || timescale >= 1f)
				{
					effectHandler.Agent.SetSpeed(timescale, EffectConst.Sign.EffectSystem);
				}
			}
			else if ((!stopEffect | stopHitEffect) || !flag || timescale >= 1f)
			{
				effectHandler.Agent.SetSpeed(timescale, EffectConst.Sign.EffectSystem);
			}
			else
			{
				effectHandler.Agent.SetSpeed(m_speed, EffectConst.Sign.EffectSystem);
			}
		}
	}

	private void ChangeEffectSpeed(float speed, bool resume = false)
	{
		bool flag = (m_speed <= 0f && speed > 0f) & resume;
		m_speed = speed;
		if (m_data.freezeFrame)
		{
			return;
		}
		foreach (KeyValuePair<int, EffectRuntimeInfo> effectRuntimeInfo in m_effectRuntimeInfos)
		{
			EffectPool.EffectHandle effectHandler = effectRuntimeInfo.Value.effectHandler;
			if (effectHandler == null)
			{
				continue;
			}
			effectHandler.Agent.SetSpeed(speed, EffectConst.Sign.EffectSystem);
			if ((speed > 0f) & resume)
			{
				effectHandler.Agent.SetPause(pause: false, EffectConst.Sign.EffectSystem);
				IEffect effectGo = effectHandler.effectGo;
				if (flag && effectGo != null && !effectRuntimeInfo.Value.animatorTimelineManualUpdate)
				{
					effectGo.ResumeManualPlayback();
				}
			}
		}
	}

	private void SetEffectPaused(bool isPaused)
	{
		if (ignorePause & isPaused)
		{
			return;
		}
		foreach (KeyValuePair<int, EffectRuntimeInfo> effectRuntimeInfo in m_effectRuntimeInfos)
		{
			effectRuntimeInfo.Value.effectHandler?.Agent.SetPause(isPaused, EffectConst.Sign.EffectSystem);
		}
		foreach (IEffect modelEffect in m_modelEffectList)
		{
			modelEffect.Agent.SetPause(isPaused, EffectConst.Sign.EffectSystem);
		}
		for (int i = 0; i < m_ItemEffectList.Count; i++)
		{
			if (isPaused)
			{
				m_ItemEffectList.get_Item(i).Pause();
			}
			else
			{
				m_ItemEffectList.get_Item(i).Resume();
			}
		}
	}
}
