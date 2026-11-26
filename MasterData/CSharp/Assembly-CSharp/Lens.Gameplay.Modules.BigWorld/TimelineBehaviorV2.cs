using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Core.MMap;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class TimelineBehaviorV2 : SkillBehaviorBase
{
	private enum State
	{
		None,
		Loading,
		Playing
	}

	private ConfigTimelineBehaviorV2Data m_data;

	private EntityHandle m_unit;

	private ITimeline m_playableDirector;

	private State state;

	private int m_showUIFrame = -1;

	private float m_lastTime;

	private Renderer[] m_skinedMeshRendererArray;

	private bool m_skinedMeshRendererArrayDirty = true;

	private UltimateSkillCameraTacticsManager m_ultimateSkillCameraTacticsManager;

	private List<Renderer> m_skinedMeshRenderList = new List<Renderer>(10);

	private bool m_showUI = true;

	private int m_lookAt = -1;

	private TmpPauseInputArgs m_PauseArgs;

	private List<Light> m_operateLights = new List<Light>();

	private bool m_setLod;

	private int m_autoPlayAlignRenderFrame = -1;

	private int m_frameCount = -1;

	private Dictionary<string, UnityEngine.Object> m_cache = new Dictionary<string, UnityEngine.Object>();

	private const string s_battleTimelineFolder = "Effect/Battle/Skill/Characters/";

	private const string s_mobileFolderSuffix = "_mobile";

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override string behaviorName { get; set; } = "TimelineBehaviorV2";

	private AliveEntity entity => m_unit.GetEntity<AliveEntity>();

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_data = data.ReadAs<ConfigTimelineBehaviorV2Data>();
		m_unit = unit;
		_ = m_data.timelinePath;
		m_showUIFrame = m_data.showUI;
		state = State.None;
	}

	public override void Start()
	{
		base.Start();
		if (m_unit.GetData<AliveData>().isMainControl)
		{
			Singleton<WorldSceneManager>.Instance.EnableStreaming(enable: false);
		}
		m_showUI = true;
		m_lastTime = 0f;
		m_autoPlayAlignRenderFrame = 0;
		m_frameCount = 0;
		AzurWorld.visbleMgr.SetEntityForceShow(show: true, m_unit.entity.data.entityId, EEntityHideSource.Common);
		if (EntityManager.ControllingEntity != null && m_unit.GetEntity<AliveEntity>().data.entityId == EntityManager.ControllingEntity.entity.data.entityId)
		{
			m_cancellationTokenSource = new CancellationTokenSource();
			LoadAndStartTimeline();
		}
	}

	private void StartPreProcess()
	{
		if (state <= State.None)
		{
			state = State.Loading;
			entity.data.SetIgnoreSelfTimeScale(isIgnore: true);
			TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: true, entity.data.entityId);
			OperateLights(start: true);
			ShowUI(show: false);
			entity.data.moveProperty.SetCantBePushed(_cantBePushed: true);
			entity.data.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			m_cache.Clear();
			m_cache.Add("Player", m_unit.entity.data.animator.animator);
		}
	}

	private void StopPreProcess()
	{
		if (state >= State.Loading)
		{
			entity.data.SetIgnoreSelfTimeScale(isIgnore: false);
			TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: false, entity.data.entityId);
			OperateLights(start: false);
			m_operateLights.Clear();
			ShowUI(show: true);
			entity.data.moveProperty.SetCantBePushed(_cantBePushed: false);
			m_cache.Clear();
		}
	}

	private void OperateLights(bool start)
	{
		if (start)
		{
			WorldSceneManager.HideLight();
		}
		else
		{
			WorldSceneManager.ShowLight();
		}
	}

	private static string GetPlatformTimelinePath(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return path;
		}
		if (!AppConfigManager.IsMobilePlatform)
		{
			return path;
		}
		int num = path.IndexOf("Effect/Battle/Skill/Characters/", StringComparison.Ordinal);
		if (num < 0)
		{
			return path;
		}
		int num2 = path.IndexOf('/', num + "Effect/Battle/Skill/Characters/".Length);
		if (num2 < 0)
		{
			return path;
		}
		string text = string.Format("{0}{1}{2}", path.Substring(0, num2), "_mobile", path.Substring(num2));
		if (!AzurAssets.CheckLocationValid(text))
		{
			return path;
		}
		return text;
	}

	private void LoadAndStartTimeline()
	{
		StartPreProcess();
		UniTask.Void(async () =>
		{
			string timelinePath = GetPlatformTimelinePath(m_data.timelinePath);
			m_playableDirector = (await TimelineManager.StoreNGet(timelinePath, m_unit.entity.data.entityId, m_cancellationTokenSource.Token)) as TimelineControl;
			if (m_playableDirector != null)
			{
				state = State.Playing;
				ProcessLockEnemy(start: true);
				ProcessSkillCamera(start: true);
				ProcessRenderLayer(start: true);
				LinkTimelineData(start: true);
				LinkEffectData(start: true);
				LinkCharacter(start: true);
				SetOtherEffectVisible(visible: false);
				GameAudioManager.SetPlayerState("Cutin_Ace", this);
			}
			else
			{
				MJLog.LogError("大招Timeline加载失败: {0}", timelinePath);
			}
		});
	}

	private void StopTimeline()
	{
		m_frameCount = -1;
		if (state >= State.Playing)
		{
			m_playableDirector.Stop();
			SetOtherEffectVisible(visible: true);
			GameAudioManager.RemovePlayerState("Cutin_Ace", this);
			LinkTimelineData(start: false);
			LinkEffectData(start: false);
			LinkCharacter(start: false);
			ProcessSkillCamera(start: false);
			ProcessLockEnemy(start: false);
			ProcessRenderLayer(start: false);
		}
		if (state >= State.Loading)
		{
			StopPreProcess();
		}
		state = State.None;
		if (m_playableDirector != null)
		{
			CleanupDynamicEffects();
			TryClearTokenSource(m_playableDirector);
			m_playableDirector.Stop();
			m_playableDirector.gameObject.transform.localScale = Vector3.one;
			TimelineManager.Free(m_playableDirector);
		}
		m_playableDirector = null;
	}

	private void OnTimelineEnd()
	{
		StopTimeline();
	}

	private void ProcessRenderLayer(bool start)
	{
		CameraManager.ChangeCameraCullingMask(Macro.timeLineLayer, !start);
	}

	private void ProcessSkillCamera(bool start)
	{
		if (start)
		{
			GameObject gameObject = m_playableDirector.gameObject.GetComponentInChildren<CinemachineVirtualCamera>()?.gameObject;
			if (gameObject == null)
			{
				gameObject = (m_playableDirector as TimelineControl).fixedCamera.gameObject;
			}
			gameObject.SetLayerRecursive(Macro.timeLineLayer);
			if (CameraManager.GetTactics(ECameraType.UltimateSkill) != null)
			{
				CameraManager.RemoveTacticsWithType(ECameraType.UltimateSkill);
			}
			m_ultimateSkillCameraTacticsManager = CameraManager.CreateTactics<UltimateSkillCameraTacticsManager>(gameObject, ECameraType.UltimateSkill, isAutoDispose: false, isSetParent: false);
			m_ultimateSkillCameraTacticsManager.blendDefinitionCustom = new BlendDefinitionCustom
			{
				m_Style = CinemachineBlendDefinition.Style.Cut,
				IsValid = true
			};
			m_ultimateSkillCameraTacticsManager.SetPriority(100);
			m_ultimateSkillCameraTacticsManager.SetEnabled(isEnable: true);
		}
		else
		{
			if (!(EntityManager.GetEntity(m_lookAt)?.entity is AliveEntity))
			{
				m_ultimateSkillCameraTacticsManager.blendDefinitionCustom = new BlendDefinitionCustom
				{
					m_Style = CinemachineBlendDefinition.Style.Cut,
					IsValid = true
				};
			}
			m_ultimateSkillCameraTacticsManager.blendHintDefinitionCustom = new BlendHintDefinitionCustom
			{
				inheritPosition = false,
				blendType = CinemachineVirtualCameraBase.BlendHint.ScreenSpaceAimWhenTargetsDiffer,
				IsValid = true
			};
			m_ultimateSkillCameraTacticsManager.SetEnabled(isEnable: false);
		}
	}

	private void ProcessLockEnemy(bool start)
	{
		if (!(CameraManager.GetTactics(ECameraType.LookAt) is LookAtCameraTacticsManager lookAtCameraTacticsManager))
		{
			return;
		}
		if (start)
		{
			m_lookAt = lookAtCameraTacticsManager.lookAtTarget;
			return;
		}
		if (EntityManager.GetEntity(m_lookAt)?.entity is AliveEntity)
		{
			lookAtCameraTacticsManager.StartLookAtCamera(EntityManager.GetEntity(m_lookAt), lookAtCameraTacticsManager.lookAtCameraFadeInCurve, 0f, needTransformForce: true);
		}
		m_lookAt = -1;
	}

	private void LinkEffectData(bool start)
	{
		if (start)
		{
			Component[] components = (m_playableDirector as TimelineControl).components;
			for (int i = 0; i < components.Length; i++)
			{
				if (components[i] is ISubEffect subEffect)
				{
					subEffect.SetModel(entity?.model);
				}
			}
			CharacterColorAdjust characterColorAdjust = (m_playableDirector as TimelineControl).Get<CharacterColorAdjust>();
			if (characterColorAdjust != null)
			{
				if (m_skinedMeshRenderList.Count == 0)
				{
					m_unit.GetEntity<AliveEntity>()?.model.Gets(ref m_skinedMeshRenderList);
				}
				UpdateSkinedMeshRendererArray();
				characterColorAdjust.targetRenderers = m_skinedMeshRendererArray;
			}
		}
		else
		{
			m_skinedMeshRenderList.Clear();
			m_skinedMeshRendererArray = null;
			m_skinedMeshRendererArrayDirty = true;
		}
	}

	private void LinkTimelineData(bool start)
	{
		if (!start)
		{
			return;
		}
		m_playableDirector.Validate();
		Vector3 rootPosition = EntityManager.ControllingEntity.GetEntity<AliveEntity>().characterMovement.GetRootPosition();
		m_playableDirector.Bind(m_unit.GetEntity<AliveEntity>().data.transform.GetRawTransform(), ETimelineBindType.Local, rootPosition, Vector3.zero, canBreak: false, m_cache, OnTimelineEnd);
		m_playableDirector.gameObject.transform.localScale = Vector3.one;
		m_playableDirector.autoFree = false;
		PlayableDirector playableDirector = (m_playableDirector as TimelineControl).playableDirector;
		m_playableDirector.Play();
		if (Macro.TIMELINE_AUTO_PLAY)
		{
			playableDirector.time = 0.0;
			playableDirector.timeUpdateMode = DirectorUpdateMode.Manual;
			m_autoPlayAlignRenderFrame = m_frameCount;
		}
		else
		{
			playableDirector.playableGraph.GetRootPlayable(0).SetSpeed(0.0);
		}
		IEnumerable<PlayableBinding> outputs = (m_playableDirector as TimelineControl).playableDirector.playableAsset.outputs;
		Transform unitParentNode = m_unit.GetEntity<AliveEntity>()?.model.transform;
		int weaponSkinId = WeaponSkinHelper.GetWeaponSkinId(m_unit.GetEntity<AliveEntity>().data);
		foreach (PlayableBinding item in outputs)
		{
			if (item.streamName.StartsWith("Attach"))
			{
				AttachEffectTrack attachEffectTrack = item.sourceObject as AttachEffectTrack;
				if ((bool)attachEffectTrack)
				{
					foreach (TimelineClip clip in attachEffectTrack.GetClips())
					{
						AttachEffectClip attachEffectClip = clip.asset as AttachEffectClip;
						if ((bool)attachEffectClip)
						{
							attachEffectClip.myTemplate.Initialize(null, attachEffectClip.myTemplate.attachInfos, attachEffectClip.myTemplate.effectParent, unitParentNode, attachEffectClip.myTemplate.timelineRoot);
							ApplyWeaponSkinDynamicEffect(attachEffectClip, weaponSkinId);
						}
					}
				}
			}
			if (item.sourceObject is TimescaleTrack timescaleTrack)
			{
				timescaleTrack.muted = true;
			}
		}
	}

	private void ApplyWeaponSkinDynamicEffect(AttachEffectClip clip, int skinId)
	{
		if (clip?.myTemplate?.attachInfos == null || skinId <= 0)
		{
			return;
		}
		foreach (AttachEffectPlayable.AttachInfo attachInfo in clip.myTemplate.attachInfos)
		{
			if (!attachInfo.isDynamicEffect || attachInfo.weaponSkinConfigs == null || attachInfo.weaponSkinConfigs.Count == 0)
			{
				continue;
			}
			DynamicEffectConfig dynamicEffectConfig = null;
			foreach (DynamicEffectConfig weaponSkinConfig in attachInfo.weaponSkinConfigs)
			{
				if (weaponSkinConfig.id == skinId)
				{
					dynamicEffectConfig = weaponSkinConfig;
					break;
				}
			}
			if (dynamicEffectConfig != null && !string.IsNullOrEmpty(dynamicEffectConfig.effectPrefabPath))
			{
				attachInfo.pendingEffectPath = dynamicEffectConfig.effectPrefabPath;
			}
		}
	}

	private void CleanupDynamicEffects()
	{
		TimelineControl timelineControl = m_playableDirector as TimelineControl;
		if (timelineControl?.playableDirector?.playableAsset == null)
		{
			return;
		}
		foreach (PlayableBinding output in timelineControl.playableDirector.playableAsset.outputs)
		{
			if (!output.streamName.StartsWith("Attach"))
			{
				continue;
			}
			AttachEffectTrack attachEffectTrack = output.sourceObject as AttachEffectTrack;
			if (attachEffectTrack == null)
			{
				continue;
			}
			foreach (TimelineClip clip in attachEffectTrack.GetClips())
			{
				(clip.asset as AttachEffectClip)?.myTemplate?.ReleaseDynamicEffects();
			}
		}
	}

	private void LinkCharacter(bool start)
	{
		if (!m_unit.IsValid() || !(m_unit.entity is HeroEntity heroEntity))
		{
			return;
		}
		heroEntity.data.IsInTimelineBehavior = start;
		int num = (start ? 18 : 7);
		RenderBevAgent renderBevAgent = heroEntity.model.agentProxy.Get<RenderBevAgent>();
		if (start)
		{
			renderBevAgent.ApplyLayerIndex(num, ERenderLayer.Timeline);
			renderBevAgent.ApplyFade(1f, ERenderLayer.Timeline);
		}
		else
		{
			renderBevAgent.CancelFade(ERenderLayer.Timeline);
			renderBevAgent.CancelLayerIndex(ERenderLayer.Timeline);
		}
		List<Renderer> list = ListPool<Renderer>.Get();
		heroEntity.model.Gets(ref list);
		foreach (Renderer item in list)
		{
			if (item != null)
			{
				item.gameObject.layer = num;
			}
		}
		ListPool<Renderer>.Release(list);
		list.Clear();
		BiologyAvatar biologyAvatar = heroEntity.model.Get<BiologyAvatar>();
		if (start)
		{
			if (biologyAvatar.lod.theoryLodLv != PartAsset.LodLv.lod0)
			{
				m_setLod = true;
				biologyAvatar.UsePreviewLevel();
			}
			HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
			heroSetIKWeightTransmitArgs.weight = 0f;
			heroEntity.Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
			heroSetIKWeightTransmitArgs.Free();
		}
		else if (m_setLod)
		{
			m_setLod = false;
			biologyAvatar.CancelPreviewLevel();
		}
		heroEntity.Transmit(ETransmitType.ChangeModelActiveState, null);
		heroEntity.data.controlProperty.SetTimelineTarget(start);
		heroEntity.Transmit(ETransmitType.ChangeModelToTimeline, null);
	}

	private void UpdateSkinedMeshRendererArray()
	{
		if (m_skinedMeshRendererArrayDirty || m_skinedMeshRendererArray.Length != m_skinedMeshRenderList.Count)
		{
			m_skinedMeshRendererArray = m_skinedMeshRenderList.ToArray();
			m_skinedMeshRendererArrayDirty = false;
		}
	}

	private void ShowUI(bool show)
	{
		if (show)
		{
			if (!m_showUI)
			{
				m_showUI = true;
				TmpPauseInputArgs tmpPauseInputArgs = ClassManager.Get<TmpPauseInputArgs>();
				tmpPauseInputArgs.pause = false;
				ExternalManager.DispatchEvent(EExternalEventType.TmpPauseInput, tmpPauseInputArgs);
				ClassManager.Free(tmpPauseInputArgs);
				CameraManager.SetUIVisibleByCameraCulling(b: true);
			}
		}
		else if (m_showUI)
		{
			m_showUI = false;
			TmpPauseInputArgs tmpPauseInputArgs2 = ClassManager.Get<TmpPauseInputArgs>();
			tmpPauseInputArgs2.pause = true;
			ExternalManager.DispatchEvent(EExternalEventType.TmpPauseInput, tmpPauseInputArgs2);
			ClassManager.Free(tmpPauseInputArgs2);
			CameraManager.SetUIVisibleByCameraCulling(b: false);
		}
	}

	private void SetOtherEffectVisible(bool visible)
	{
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (allEntity.entity is AliveEntity aliveEntity && aliveEntity.IsValid() && aliveEntity.data.aliveState == EEntityAliveState.Alive)
			{
				if (aliveEntity.data.entityId == m_unit.GetEntity<AliveEntity>().data.entityId)
				{
					aliveEntity.SetEffectActive(!visible, EEffectHiddenType.EffectFxExceptTimelineHidden);
				}
				else
				{
					aliveEntity.SetEffectActive(!visible, EEffectHiddenType.SkillHidden);
				}
			}
		}
	}

	public override void UpdateTime(float deltaTime, int frame)
	{
		base.UpdateTime(deltaTime, frame);
		if (state < State.Playing)
		{
			return;
		}
		m_unit.GetEntity<AliveEntity>().data.SetIgnoreSelfTimeScale(isIgnore: true);
		TimelineControl timelineControl = m_playableDirector as TimelineControl;
		if (timelineControl != null)
		{
			CharacterColorAdjust characterColorAdjust = timelineControl.Get<CharacterColorAdjust>();
			if (characterColorAdjust != null && m_skinedMeshRenderList.Count != characterColorAdjust.targetRenderers.Length)
			{
				UpdateSkinedMeshRendererArray();
				characterColorAdjust.targetRenderers = m_skinedMeshRendererArray;
			}
		}
		if (!Macro.TIMELINE_AUTO_PLAY)
		{
			m_lastTime += deltaTime;
			if (m_playableDirector != null)
			{
				m_playableDirector.SetTime(m_lastTime);
			}
		}
		else if (m_autoPlayAlignRenderFrame >= 0 && m_playableDirector != null)
		{
			if (m_frameCount > m_autoPlayAlignRenderFrame)
			{
				m_lastTime += deltaTime;
				m_playableDirector.SetTime(m_lastTime);
				m_autoPlayAlignRenderFrame = -1;
				m_playableDirector.SetUpdateMode(ETimelineUpdateMode.Normal);
				m_playableDirector.Play();
			}
			else
			{
				m_lastTime += deltaTime;
				m_playableDirector.SetTime(m_lastTime);
			}
		}
		if (m_showUIFrame > 0 && frame >= m_showUIFrame)
		{
			ShowUI(show: true);
		}
		m_frameCount++;
	}

	public override void End()
	{
		base.End();
		AzurWorld.visbleMgr.SetEntityForceShow(show: false, m_unit.entity.data.entityId, EEntityHideSource.Common);
		StopTimeline();
		if (m_unit.GetData<AliveData>().isMainControl)
		{
			Singleton<WorldSceneManager>.Instance.EnableStreaming(enable: true);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		StopTimeline();
		((ISkillBehavior)this).isStart = false;
	}
}
