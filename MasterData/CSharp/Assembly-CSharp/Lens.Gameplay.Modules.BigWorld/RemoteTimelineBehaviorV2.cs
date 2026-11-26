using System.Collections.Generic;
using System.Threading;
using Azur.Core.MMap;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class RemoteTimelineBehaviorV2 : SkillBehaviorBase
{
	private ConfigTimelineBehaviorV2Data m_data;

	private EntityHandle m_unit;

	private ITimeline m_playableDirector;

	private List<Renderer> m_skinedMeshRenderList = new List<Renderer>(10);

	private List<Light> m_operateLights = new List<Light>();

	private bool m_skinedMeshRendererArrayDirty = true;

	private Renderer[] m_skinedMeshRendererArray = new Renderer[0];

	private Dictionary<string, Object> m_cache = new Dictionary<string, Object>();

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override string behaviorName { get; set; } = "RemoteTimelineBehaviorV2";

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_data = data.ReadAs<ConfigTimelineBehaviorV2Data>();
		m_unit = unit;
	}

	public override void Start()
	{
		base.Start();
		EntityHandle unit = m_unit;
		if (unit != null)
		{
			unit.GetEntity<AliveEntity>().data.moveProperty.SetCantBePushed(_cantBePushed: true);
			unit.GetEntity<AliveEntity>().data.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		}
		m_cache.Clear();
		m_cache.Add("Player", m_unit.GetEntity<AliveEntity>().data.animator.animator);
		m_cancellationTokenSource = new CancellationTokenSource();
		UniTask.Void(async () =>
		{
			m_playableDirector = await TimelineManager.StoreNGet(m_data.timelinePath, m_unit.entity.data.entityId, m_cancellationTokenSource.Token);
			int weaponSkinId = WeaponSkinHelper.GetWeaponSkinId(m_unit.GetEntity<AliveEntity>().data);
			Component[] components = (m_playableDirector as TimelineControl).components;
			for (int i = 0; i < components.Length; i++)
			{
				if (components[i] is ISubEffect subEffect)
				{
					subEffect.SetModel((m_unit.entity as AliveEntity)?.model);
				}
			}
			if ((m_playableDirector as TimelineControl).playableDirector != null)
			{
				IEnumerable<PlayableBinding> outputs = (m_playableDirector as TimelineControl).playableDirector.playableAsset.outputs;
				_ = m_unit.GetEntity<AliveEntity>()?.model.transform;
				foreach (PlayableBinding item in outputs)
				{
					if (item.sourceObject is CinemachineTrack cinemachineTrack)
					{
						cinemachineTrack.muted = true;
					}
					if (item.sourceObject is TimescaleTrack timescaleTrack)
					{
						timescaleTrack.muted = true;
					}
				}
				m_playableDirector.Validate();
				Vector3 rootPosition = EntityManager.ControllingEntity.GetEntity<AliveEntity>().characterMovement.GetRootPosition();
				m_playableDirector.Bind(m_unit.GetEntity<AliveEntity>().data.transform.GetRawTransform(), ETimelineBindType.Local, rootPosition, Vector3.zero, canBreak: false, m_cache, EndTimeline);
				m_playableDirector.gameObject.transform.localScale = Vector3.one;
				if ((m_playableDirector as TimelineControl).Get<CharacterColorAdjust>() != null)
				{
					if (m_skinedMeshRenderList.Count == 0)
					{
						(m_unit.entity as AliveEntity)?.model.Gets(ref m_skinedMeshRenderList);
					}
					UpdateSkinedMeshRendererArray();
				}
			}
			PlayableDirector playableDirector = (m_playableDirector as TimelineControl).playableDirector;
			if (playableDirector != null)
			{
				IEnumerable<PlayableBinding> outputs2 = playableDirector.playableAsset.outputs;
				Transform unitParentNode = m_unit.GetEntity<AliveEntity>()?.model.transform;
				foreach (PlayableBinding item2 in outputs2)
				{
					if (item2.streamName.StartsWith("Attach"))
					{
						AttachEffectTrack attachEffectTrack = item2.sourceObject as AttachEffectTrack;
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
				}
			}
			m_playableDirector.Play();
		});
	}

	private void UpdateSkinedMeshRendererArray()
	{
		if (m_skinedMeshRendererArrayDirty || m_skinedMeshRendererArray.Length != m_skinedMeshRenderList.Count)
		{
			m_skinedMeshRendererArray = m_skinedMeshRenderList.ToArray();
			m_skinedMeshRendererArrayDirty = false;
		}
	}

	public override void UpdateTime(float deltaTime, int frame)
	{
		TimelineControl timelineControl = m_playableDirector as TimelineControl;
		if (timelineControl != null)
		{
			CharacterColorAdjust characterColorAdjust = timelineControl.Get<CharacterColorAdjust>();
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
		if (m_playableDirector != null)
		{
			int num = frame - m_data.startFrame;
			m_playableDirector.SetTime((float)num * TimeManager.fixedDeltaTime);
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
		m_operateLights.Clear();
		EndTimeline();
		m_skinedMeshRendererArrayDirty = true;
	}

	private void EndTimeline()
	{
		TryClearTokenSource(m_playableDirector);
		if (m_playableDirector != null)
		{
			CleanupDynamicEffects();
			m_playableDirector.Stop();
			m_playableDirector.gameObject.transform.localScale = Vector3.one;
			TimelineManager.Free(m_playableDirector);
		}
		m_playableDirector = null;
	}

	public override void OnReset()
	{
		base.OnReset();
		TryClearTokenSource(m_playableDirector);
		((ISkillBehavior)this).isStart = false;
		if (m_playableDirector != null)
		{
			CleanupDynamicEffects();
			m_playableDirector.Stop();
			m_playableDirector.gameObject.transform.localScale = Vector3.one;
			TimelineManager.Free(m_playableDirector);
		}
		m_playableDirector = null;
		m_skinedMeshRendererArrayDirty = true;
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
}
