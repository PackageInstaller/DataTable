using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.RenderEffect;
using Lens.Gameplay.Tools.Face;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class RenderSystem : ISystem, IClass, IUpdate, ITransmit
{
	private EntityHandle m_entityHandle;

	protected BiologyAvatar m_biologyData;

	private RenderBevAgent m_renderBev;

	protected List<Renderer> m_skinedMeshRenderList = new List<Renderer>(10);

	protected int m_defaultLayer;

	protected Dictionary<GameObject, int> m_childrenLayers = new Dictionary<GameObject, int>();

	protected bool isDissolving;

	protected bool isShow;

	private float m_dissolveTime;

	private float m_delaySolveTime;

	protected float m_dissolveDuration;

	private float m_dissolveStartVal;

	private float m_dissolveEndVal = 1f;

	protected Action m_dissolveStart;

	protected Action m_dissolveEnd;

	private List<Renderer> m_Renderers = new List<Renderer>();

	private FaceExpression m_FaceExpression;

	private bool m_isRim;

	private float m_rimNowTime;

	private Color m_rimColor = Color.white;

	private float m_rimPower = 5f;

	private float m_rimMinValue;

	private float m_rimMaxValue;

	private float m_rimFadeTime;

	private float m_rimLightTime;

	private float m_rimBlackTime;

	private CharacterColorAdjust m_CharacterColorAdjust;

	private bool m_fading;

	private float m_fadeTime;

	private float m_fadeDuration;

	private float m_fadeStartVal;

	private float m_fadeEndVal = 1f;

	private Action m_fadeEnd;

	private SimpleAO m_simpleAO;

	private BurstRenderEffect m_burstRenderEffect;

	private List<ComponentFlash> m_boneFlashs;

	private OutlineRenderEffect m_outlineRenderEffect;

	private MotionRenderElement m_motionRenderElement;

	private StealthRenderEffect m_stealthRenderEffect;

	private AliveEntity m_entity => m_entityHandle.GetEntity<AliveEntity>();

	public string className { get; set; } = "RenderSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entityHandle = entity;
		m_biologyData = m_entity.model.Get<BiologyAvatar>();
		m_renderBev = m_entity.avatarBehaviour.renderBev;
		if ((bool)m_biologyData)
		{
			m_FaceExpression = m_biologyData.transform.GetComponent<FaceExpression>();
		}
		if (m_entity.data.entityType == EEntityType.Hero)
		{
			m_outlineRenderEffect = ClassManager.Get<OutlineRenderEffect>();
			m_outlineRenderEffect.Init(m_entity.model);
			m_motionRenderElement = m_entity.model.transform.GetComponentInChildren<MotionRenderElement>();
		}
		if ((bool)m_biologyData)
		{
			m_biologyData.AddAllPartUpdateListener(UpdateLodAction);
		}
		await ExternInitialize(m_entityHandle);
		ResetRenderList();
		ResetDissolveValue();
		m_entity.model.transform.GetComponentsInChildren(includeInactive: false, m_Renderers);
		RecordLayers();
		m_boneFlashs = new List<ComponentFlash>();
		m_entity.model?.Gets(ref m_boneFlashs);
		m_simpleAO = m_entity.model?.Get<SimpleAO>();
		m_burstRenderEffect = ClassManager.Get<BurstRenderEffect>();
		m_burstRenderEffect.Init(m_Renderers);
		if (m_entity.handler != null)
		{
			m_entity.handler.materialColorHandler = TriggerHitFlash;
		}
		m_stealthRenderEffect = ClassManager.Get<StealthRenderEffect>();
		m_stealthRenderEffect.Init(m_entity.avatarBehaviour);
	}

	private void RecordLayers()
	{
		m_defaultLayer = m_entity.model.gameObject.layer;
		if (m_biologyData != null)
		{
			return;
		}
		m_childrenLayers.Clear();
		for (int i = 0; i < m_skinedMeshRenderList.Count; i++)
		{
			GameObject gameObject = m_skinedMeshRenderList.get_Item(i).gameObject;
			if (gameObject.layer != m_defaultLayer)
			{
				m_childrenLayers.set_Item(gameObject, gameObject.layer);
			}
		}
	}

	private void HideRenderers()
	{
		for (int i = 0; i < m_skinedMeshRenderList.Count; i++)
		{
			m_skinedMeshRenderList.get_Item(i).gameObject.layer = 13;
		}
	}

	private void RestoreLayers()
	{
		for (int i = 0; i < m_skinedMeshRenderList.Count; i++)
		{
			GameObject gameObject = m_skinedMeshRenderList.get_Item(i).gameObject;
			if (m_childrenLayers.TryGetValue(gameObject, out var value))
			{
				gameObject.layer = value;
			}
			else
			{
				gameObject.layer = m_defaultLayer;
			}
		}
	}

	private void UpdateLodAction()
	{
		SetOutline();
	}

	private void SetOutline()
	{
		if (m_entity.data.entityType == EEntityType.Hero)
		{
			m_outlineRenderEffect.OnModelChange();
		}
	}

	private void TriggerHitFlash(bool arg2, PreciseCollisionType arg3, MyVector3 hitPoint, int burstId)
	{
		if (!m_entity.IsValid() || !(m_entity.data.unitPropertyConfig != null))
		{
			return;
		}
		if (hitPoint.ToVector3() == Vector3.zero)
		{
			Transform transform = m_entity.model.GetTransform("HitPoint");
			if (transform != null)
			{
				hitPoint = transform.position;
			}
		}
		m_burstRenderEffect.TriggerHitFlash(new BurstRenderEffect.BurstParama
		{
			collisionType = arg3,
			hitPoint = hitPoint,
			burstId = burstId,
			flashRate = m_entity.data.unitPropertyConfig.flashRate
		});
	}

	protected virtual async UniTask ExternInitialize(EntityHandle entity)
	{
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (m_entity.data.controlProperty.background)
		{
			return;
		}
		ControlProperty controlProperty = m_entity.data.controlProperty;
		if (m_entity.data.controlProperty.isStealth)
		{
			if (m_stealthRenderEffect.stealthState == StealthRenderEffect.EStealthState.None)
			{
				StealthElementTempData stealthElementTempData = controlProperty.stealthElementTempData;
				controlProperty.stealthElementTempData = default;
				m_stealthRenderEffect.EnterStealth(stealthElementTempData);
			}
			else
			{
				m_stealthRenderEffect.OnUpdate(deltaTime);
			}
			controlProperty.stealthFade = m_stealthRenderEffect.fadeVal;
		}
		else
		{
			if (m_stealthRenderEffect.stealthState == StealthRenderEffect.EStealthState.Stealth)
			{
				m_stealthRenderEffect.ExitStealth();
			}
			else
			{
				m_stealthRenderEffect.OnUpdate(deltaTime);
			}
			if (m_stealthRenderEffect.inFading)
			{
				controlProperty.stealthFade = m_stealthRenderEffect.fadeVal;
			}
			else
			{
				controlProperty.stealthFade = -1f;
			}
		}
		using (new ProfilerScopeName("RenderSystem::OnUpdate"))
		{
			float num = deltaTime * m_entity.timeScale;
			if (m_entity.IsValid() && m_entity.data.unitPropertyConfig != null)
			{
				m_burstRenderEffect.UpdateFlash(m_entity.flashTimeFrame, m_entity.data.unitPropertyConfig.flashRate);
			}
			if (isDissolving && m_dissolveDuration > 0f)
			{
				m_delaySolveTime -= num;
				if (m_delaySolveTime <= 0f)
				{
					if (m_dissolveStart != null)
					{
						m_dissolveStart();
						m_dissolveStart = null;
					}
					OnUpdateDissolve(num);
				}
			}
			if (m_entity.data.entityType == EEntityType.Hero || m_entity.data.entityType == EEntityType.Mount || m_entity.data.entityType == EEntityType.ControllableEntity)
			{
				AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
				if (aliveEntity != null && m_entity.data.entityId == aliveEntity.data.entityId)
				{
					EffectUtility.SyncMainControlTransform(m_entity.data.transform.worldPosition, m_entity.data.transform.forward);
				}
			}
			OnUpdateRimEffect(num);
			OnUpdateFade(num);
		}
	}

	private void OnUpdateRimEffect(float deltaTime)
	{
		if (!m_isRim)
		{
			return;
		}
		m_rimNowTime += deltaTime;
		float num = m_rimFadeTime + m_rimLightTime + m_rimBlackTime + m_rimFadeTime;
		float rimEffectIntensity = 0f;
		if (num > 0f)
		{
			float num2 = m_rimNowTime % num;
			if (num2 < m_rimFadeTime)
			{
				rimEffectIntensity = num2 / m_rimFadeTime;
			}
			else if (num2 < m_rimFadeTime + m_rimLightTime)
			{
				rimEffectIntensity = 1f;
			}
			else
			{
				rimEffectIntensity = ((!(num2 < m_rimFadeTime + m_rimLightTime + m_rimFadeTime)) ? 0f : (1f - (num2 - m_rimFadeTime - m_rimLightTime) / m_rimFadeTime));
			}
			rimEffectIntensity = rimEffectIntensity * (m_rimMaxValue - m_rimMinValue) + m_rimMinValue;
		}
		SetRimEffectIntensity(rimEffectIntensity);
	}

	private void SetRimEffectIntensity(float rimIntensity)
	{
		EffectUtility.RimLightArgs args = new EffectUtility.RimLightArgs(m_rimColor, rimIntensity, m_rimPower);
		foreach (Renderer renderer in m_Renderers)
		{
			EffectUtility.SetRimLightIntensity(renderer, in args);
		}
	}

	private void StopRimEffect()
	{
		if (m_isRim)
		{
			m_isRim = false;
			SetRimEffectIntensity(0f);
			m_rimFadeTime = 0f;
			m_rimLightTime = 0f;
			m_rimBlackTime = 0f;
		}
	}

	private void StartRimEffect(float fadeTime, float lightTime, float blackTime, float rimMinValue, float rimMaxValue, float rimPower)
	{
		if (!m_isRim)
		{
			m_isRim = true;
			m_rimNowTime = 0f;
			m_rimFadeTime = fadeTime;
			m_rimLightTime = lightTime;
			m_rimBlackTime = blackTime;
			m_rimMinValue = rimMinValue;
			m_rimMaxValue = rimMaxValue;
			m_rimPower = rimPower;
		}
	}

	public void ResetDissolveValue()
	{
		m_renderBev.CancelDissolve(ERenderLayer.RenderSystem);
		ClearDissolveConfig();
	}

	protected virtual void UpdateDissolveValue(float dissolveValue)
	{
		SetDissolveValue(dissolveValue);
	}

	public void InitDissolveConfig(DissolveConfig dissolveConfig = null)
	{
		if (!dissolveConfig)
		{
			dissolveConfig = BattleConfigManager.GetDissolveConfig();
		}
		EffectUtility.DissolveArgs val = new EffectUtility.DissolveArgs
		{
			tex = dissolveConfig.dissolveTex,
			color = dissolveConfig.dissolveColor,
			texDissolveRange = dissolveConfig.texDissolveRange,
			uvDissolveRange = dissolveConfig.uvDissolveRange,
			uvDissolveNoiseIntensity = dissolveConfig.uvDissolveNoiseIntensity
		};
		m_renderBev.ApplyDissolveConfig(val, ERenderLayer.RenderSystem);
	}

	public void ClearDissolveConfig()
	{
		m_renderBev.CancelDissolveConfig(ERenderLayer.RenderSystem);
	}

	private void SetDissolveValue(float dissolveValue)
	{
		m_renderBev.ApplyDissolve(dissolveValue, ERenderLayer.RenderSystem);
	}

	public void OnLateUpdate()
	{
	}

	public virtual void OnReset()
	{
		if (m_burstRenderEffect != null)
		{
			if (m_entity.IsValid() && m_entity.data.unitPropertyConfig != null)
			{
				m_burstRenderEffect.ResetFlashBurst(m_entity.data.unitPropertyConfig.flashRate);
			}
			ClassManager.Free(m_burstRenderEffect);
			m_burstRenderEffect = null;
		}
		if (m_stealthRenderEffect != null)
		{
			m_stealthRenderEffect.ExitStealth();
			ClassManager.Free(m_stealthRenderEffect);
			m_stealthRenderEffect = null;
		}
		if (m_outlineRenderEffect != null)
		{
			ClassManager.Free(m_outlineRenderEffect);
			m_outlineRenderEffect = null;
		}
		if (!m_biologyData)
		{
			RestoreLayers();
		}
		m_motionRenderElement = null;
		isDissolving = false;
		isShow = false;
		m_renderBev.CancelEnable(ERenderLayer.RenderSystem);
		m_renderBev.CancelLayerIndex(ERenderLayer.RenderSystem);
		m_renderBev.CancelFade(ERenderLayer.RenderSystem);
		m_renderBev.CancelDissolve(ERenderLayer.RenderSystem);
		m_renderBev.CancelDissolveConfig(ERenderLayer.RenderSystem);
		m_renderBev.CancelOutlineFade(ERenderLayer.RenderSystem);
		m_renderBev.CancelIceFade(ERenderLayer.RenderSystem);
		m_renderBev.CancelIceConfig(ERenderLayer.RenderSystem);
		m_renderBev.BitmapIceOn(val: false, ERenderLayer.RenderSystem);
		if ((bool)m_biologyData)
		{
			m_biologyData.RemoveAllPartUpdateListener(UpdateLodAction);
		}
		m_fading = false;
		m_entity.data.isFading = false;
		m_fadeEnd = null;
		m_fadeTime = 0f;
		UpdateMaterialShaderPass(enabled: true);
		m_biologyData = null;
		m_FaceExpression = null;
		m_simpleAO = null;
		m_skinedMeshRenderList.Clear();
		m_dissolveTime = 0f;
		m_delaySolveTime = 0f;
		m_fadeStartVal = 0f;
		m_fadeEndVal = 1f;
		if ((bool)m_CharacterColorAdjust)
		{
			m_CharacterColorAdjust.enabled = false;
			m_CharacterColorAdjust = null;
		}
		m_renderBev = null;
		m_dissolveStart = null;
		m_dissolveEnd = null;
	}

	private void UpdateMaterialShaderPass(bool enabled)
	{
		foreach (Renderer skinedMeshRender in m_skinedMeshRenderList)
		{
			Material[] sharedMaterials = skinedMeshRender.sharedMaterials;
			foreach (Material material in sharedMaterials)
			{
				if (!material.IsNull())
				{
					EffectUtility.SetOutlineOn(material, enabled);
				}
			}
		}
	}

	protected virtual void SetModelActive()
	{
		if (!m_entity.data.controlProperty.show)
		{
			if ((bool)m_FaceExpression)
			{
				m_FaceExpression.Hide();
			}
			if ((bool)m_motionRenderElement)
			{
				m_motionRenderElement.enabled = false;
			}
			if ((bool)m_biologyData)
			{
				m_renderBev.ApplyLayerIndex(13, ERenderLayer.RenderSystem);
				m_renderBev.ApplyEnable(val: false, ERenderLayer.RenderSystem);
				if (m_entity.data.controlProperty.background)
				{
					Animator animator = m_entity.data?.animator?.animator;
					if ((bool)animator)
					{
						animator.enabled = false;
						KiboExpression kiboExpression = m_entity?.model?.Get<KiboExpression>();
						if (kiboExpression != null)
						{
							kiboExpression.RemoveEyeAndMouthLayer(KiboExpression.EEmoteLayer.AnimTimeline);
							kiboExpression.RemoveEyeAndMouthLayer(KiboExpression.EEmoteLayer.AnimatorLineDefault);
						}
					}
				}
			}
			else
			{
				HideRenderers();
			}
		}
		else
		{
			if (m_motionRenderElement != null)
			{
				m_motionRenderElement.enabled = true;
			}
			if (m_biologyData != null)
			{
				m_renderBev.ApplyLayerIndex(m_defaultLayer, ERenderLayer.RenderSystem);
				m_renderBev.CancelEnable(ERenderLayer.RenderSystem);
				Animator animator2 = m_entity.data?.animator?.animator;
				if (animator2 != null && !animator2.enabled)
				{
					animator2.enabled = true;
				}
			}
			else
			{
				RestoreLayers();
			}
			if ((bool)m_FaceExpression)
			{
				m_FaceExpression.Show();
			}
		}
		if (m_simpleAO != null)
		{
			m_simpleAO.gameObject.SetActive(m_entity.data.controlProperty.show);
		}
	}

	private void StartDissolve(DissolveArgs args)
	{
		if (m_dissolveStart != null || m_dissolveEnd != null)
		{
			m_dissolveStart = null;
			m_dissolveEnd = null;
		}
		isShow = args.isShow;
		m_dissolveDuration = args.dissolveTime;
		m_delaySolveTime = args.delaySolveTime;
		if (args.startCallback != null)
		{
			m_dissolveStart = (Action)Delegate.Combine(m_dissolveStart, args.startCallback);
		}
		if (args.endCallback != null)
		{
			m_dissolveEnd = (Action)Delegate.Combine(m_dissolveEnd, args.endCallback);
		}
		isDissolving = m_dissolveDuration > 0f;
		m_dissolveTime = 0f;
		ResetRenderList();
		InitDissolveConfig(args.customConfig);
		if (args.resetProgress)
		{
			m_dissolveStartVal = (args.isShow ? 1f : 0f);
		}
		else
		{
			m_dissolveStartVal = m_renderBev.GetDissolveVal();
		}
		m_dissolveEndVal = (args.isShow ? 0f : 1f);
		if (isDissolving)
		{
			OnUpdateDissolve(0f);
		}
		else
		{
			UpdateDissolveValue(m_dissolveEndVal);
		}
	}

	protected virtual void ResetRenderList()
	{
		m_skinedMeshRenderList.Clear();
		m_entity.model.Gets(ref m_skinedMeshRenderList);
	}

	public virtual void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (m_entity.data.entityType == EEntityType.Mount && (type == ETransmitType.UnsetControlEntity || type == ETransmitType.LeaveRide))
		{
			m_renderBev.CancelFade(ERenderLayer.CameraZoom);
		}
		switch (type)
		{
		case ETransmitType.ChangeModelActiveState:
			SetModelActive();
			return;
		case ETransmitType.DyingDissolve:
		{
			DissolveArgs args2 = args as DissolveArgs;
			StartDissolve(args2);
			return;
		}
		case ETransmitType.ChangeEntityFade:
		{
			ChangeEntityFadeArgs changeEntityFadeArgs = args as ChangeEntityFadeArgs;
			m_renderBev.ApplyFade(changeEntityFadeArgs.fadeValue, ERenderLayer.RenderSystem);
			m_renderBev.ApplyOutlineFade(changeEntityFadeArgs.fadeValue, ERenderLayer.RenderSystem);
			return;
		}
		case ETransmitType.RimEffect:
			if (args is RimEffectArgs { enable: not false } rimEffectArgs)
			{
				StartRimEffect(rimEffectArgs.fadeTime, rimEffectArgs.lightTime, rimEffectArgs.blackTime, rimEffectArgs.minValue, rimEffectArgs.maxValue, rimEffectArgs.power);
			}
			else
			{
				StopRimEffect();
			}
			return;
		case ETransmitType.CharacterOutLine:
			if (args is ChararcterOutLineArgs { isOpenOutLine: not false } chararcterOutLineArgs)
			{
				if (m_CharacterColorAdjust == null)
				{
					m_CharacterColorAdjust = m_entity.transform.gameObject.GetComponent<CharacterColorAdjust>();
				}
				if (m_CharacterColorAdjust == null)
				{
					m_CharacterColorAdjust = m_entity.transform.gameObject.AddComponent<CharacterColorAdjust>();
				}
				m_CharacterColorAdjust.outlineColor = chararcterOutLineArgs.outlineColor;
				m_CharacterColorAdjust.outlineWidth = chararcterOutLineArgs.outlineWidth;
				m_CharacterColorAdjust.enabled = true;
				UpdateMaterialShaderPass(enabled: true);
			}
			else if (m_CharacterColorAdjust != null && m_CharacterColorAdjust.enabled)
			{
				m_CharacterColorAdjust.enabled = false;
			}
			return;
		}
		if (ETransmitType.GraduallyFade == type)
		{
			GraduallyFadeArgs graduallyFadeArgs = args as GraduallyFadeArgs;
			if (m_entity.data.elementProperty.GetExistElement(400085024) == null || (graduallyFadeArgs != null && graduallyFadeArgs.visible))
			{
				StartFade(args as GraduallyFadeArgs);
				if (m_entity.data.elementProperty.GetExistElement(400085024) != null && graduallyFadeArgs != null && graduallyFadeArgs.visible)
				{
					ForceFadeEnd();
				}
			}
			return;
		}
		if (ETransmitType.ForceGraduallyFadeEnd == type)
		{
			ForceFadeEnd();
			return;
		}
		switch (type)
		{
		case ETransmitType.CameraZoomIn:
			if (m_entity.data.entityType == EEntityType.Mount)
			{
				m_renderBev.ApplyFade(0.1f, ERenderLayer.CameraZoom);
			}
			break;
		case ETransmitType.CameraZoomOut:
			if (m_entity.data.entityType == EEntityType.Mount)
			{
				m_renderBev.CancelFade(ERenderLayer.CameraZoom);
				CameraManager.GetTactics(ECameraType.Rider).ResetColliderLayer();
			}
			else if (m_entity.data.entityType == EEntityType.Hero)
			{
				CameraManager.GetTactics(ECameraType.NewWorld).ResetColliderLayer();
			}
			break;
		case ETransmitType.ComponentFlash:
		{
			foreach (ComponentFlash boneFlash in m_boneFlashs)
			{
				boneFlash.Flash();
			}
			break;
		}
		case ETransmitType.OutlineRenderEffect:
		{
			ChararcterOutLineArgs obj = args as ChararcterOutLineArgs;
			if (obj != null && obj.isOpenOutLine)
			{
				m_outlineRenderEffect?.RefreshOutline();
			}
			else
			{
				m_outlineRenderEffect?.Close();
			}
			break;
		}
		case ETransmitType.EffectChangeActive:
			if (args is EffectChangeActiveArgs { isHide: not false } effectChangeActiveArgs && (effectChangeActiveArgs.hideType == EEffectHiddenType.KiBoCatch || effectChangeActiveArgs.hideType == EEffectHiddenType.SkillHidden) && m_entity.data.unitPropertyConfig != null)
			{
				m_burstRenderEffect?.Clear(m_entity.data.unitPropertyConfig.flashRate);
			}
			break;
		case ETransmitType.EnterFrozen:
			if (!(args is CommonValueTransmitArgs commonValueTransmitArgs2) || !commonValueTransmitArgs2.GetBool())
			{
				SetFrozen(enable: true);
			}
			break;
		case ETransmitType.ExitFrozen:
			if (!(args is CommonValueTransmitArgs commonValueTransmitArgs) || !commonValueTransmitArgs.GetBool())
			{
				SetFrozen(enable: false);
			}
			break;
		case ETransmitType.RefreshFrozenFade:
			RefreshFrozenFade((args as GenericFloatTransmitArgs).value);
			break;
		}
	}

	private void RefreshFrozenFade(float iceForzen)
	{
		m_renderBev.ApplyIceFade(iceForzen, ERenderLayer.RenderSystem);
	}

	private void SetFrozen(bool enable)
	{
		if (enable)
		{
			BattleConfigData.FrozenControl frozenControl = BattleConfigManager.Data.frozenControl;
			m_renderBev.ApplyIceConfig(frozenControl, ERenderLayer.RenderSystem);
		}
		else
		{
			m_renderBev.CancelIceConfig(ERenderLayer.RenderSystem);
		}
	}

	private void OnUpdateDissolve(float deltaTime)
	{
		if (!isDissolving)
		{
			return;
		}
		m_dissolveTime += deltaTime;
		if (m_dissolveTime >= m_dissolveDuration)
		{
			UpdateDissolveValue(m_dissolveEndVal);
			if (isShow)
			{
				UpdateMaterialShaderPass(enabled: true);
			}
			if (m_dissolveEnd != null)
			{
				Action dissolveEnd = m_dissolveEnd;
				m_dissolveEnd = null;
				dissolveEnd();
			}
			isDissolving = false;
		}
		else
		{
			float dissolveValue = Mathf.Lerp(m_dissolveStartVal, m_dissolveEndVal, m_dissolveTime / m_dissolveDuration);
			UpdateDissolveValue(dissolveValue);
		}
	}

	protected virtual void OnUpdateFade(float deltaTime)
	{
		if (m_fading)
		{
			m_fadeTime += deltaTime;
			if (m_fadeTime >= m_fadeDuration)
			{
				ForceFadeEnd();
				return;
			}
			float val = Mathf.Lerp(m_fadeStartVal, m_fadeEndVal, m_fadeTime / m_fadeDuration);
			m_renderBev.ApplyFade(val, ERenderLayer.RenderSystem);
		}
	}

	private void StartFade(GraduallyFadeArgs args)
	{
		if (m_biologyData == null)
		{
			if (args != null && args.endCallback != null)
			{
				args.endCallback();
			}
			return;
		}
		m_fading = true;
		m_entity.data.isFading = true;
		m_fadeDuration = args.duration;
		m_fadeEnd = args.endCallback;
		if (args.resetProgress)
		{
			m_fadeStartVal = (args.visible ? 0f : 1f);
		}
		else
		{
			m_fadeStartVal = m_renderBev.GetFadeVal();
		}
		m_fadeEndVal = (args.visible ? 1f : 0f);
		OnUpdateFade(0f);
	}

	private void SetEffectRendererEnable(EffectRendererActiveArgs args)
	{
		string rendererName = args.rendererName;
		_ = args.active;
		for (int i = 0; i < m_skinedMeshRenderList.Count; i++)
		{
			if (m_skinedMeshRenderList.get_Item(i).name.Equals(rendererName))
			{
				return;
			}
		}
		MJLog.LogError("配置的mesh：{0}在{1}上找不到", rendererName, m_entity.data.configName);
	}

	private void ForceFadeEnd()
	{
		if (m_fading)
		{
			m_renderBev.ApplyFade(m_fadeEndVal, ERenderLayer.RenderSystem);
			m_fadeTime = 0f;
			m_fadeDuration = 0f;
			m_fadeStartVal = 0f;
			m_fadeEndVal = 1f;
			m_fading = false;
			m_entity.data.isFading = false;
			m_fadeEnd?.Invoke();
			m_fadeEnd = null;
		}
	}
}
