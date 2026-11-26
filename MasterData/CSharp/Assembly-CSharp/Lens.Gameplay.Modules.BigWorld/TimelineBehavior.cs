using System.Threading;
using Azur.Core.MMap;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class TimelineBehavior : SkillBehaviorBase
{
	private ConfigTimelineBehaviorData m_data;

	private EntityHandle m_unit;

	private bool m_resetWhenEnd;

	private ITimeline m_playableDirector;

	private CinemachineVirtualCamera m_camera;

	private bool m_smooth;

	private bool m_start;

	private bool m_followParent = true;

	private int m_showUIFrame = -1;

	private ISkillBehavior _skillBehaviorImplementation;

	private ECameraType m_oldCameraType;

	private UltimateSkillCameraTacticsManager m_ultimateSkillCameraTacticsManager;

	private bool m_showUI;

	private TmpPauseInputArgs m_PauseArgs;

	private int m_cullingMask;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override string behaviorName { get; set; } = "TimelineBehavior";

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_data = data.ReadAs<ConfigTimelineBehaviorData>();
		m_unit = unit;
		m_smooth = m_data.cameraSmooth;
		m_resetWhenEnd = m_data.resetWhenEnd;
		m_followParent = m_data.followParent;
		m_showUIFrame = m_data.showUI;
	}

	public override void Start()
	{
		base.Start();
		m_start = false;
		m_showUI = false;
		if (EntityManager.ControllingEntity == null || m_unit.entity.data.entityId != EntityManager.ControllingEntity.entity.data.entityId)
		{
			return;
		}
		m_start = true;
		m_PauseArgs = ClassManager.Get<TmpPauseInputArgs>();
		m_PauseArgs.pause = true;
		ExternalManager.DispatchEvent(EExternalEventType.TmpPauseInput, m_PauseArgs);
		CameraManager.SetUIVisibleByCameraCulling(b: false);
		TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: true, m_unit.entity.data.entityId);
		EntityHandle unit = m_unit;
		if (unit != null)
		{
			unit.GetEntity<AliveEntity>().data.moveProperty.SetCantBePushed(_cantBePushed: true);
			unit.GetEntity<AliveEntity>().data.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		}
		m_oldCameraType = CameraManager.GetTactics().cameraType;
		m_cancellationTokenSource = new CancellationTokenSource();
		UniTask.Void(async () =>
		{
			m_playableDirector = await TimelineManager.StoreNGet(m_data.timelinePath, m_unit.entity.data.entityId, m_cancellationTokenSource.Token);
			GameObject gameObject = m_playableDirector.gameObject.GetComponentInChildren<CinemachineVirtualCamera>().gameObject;
			m_ultimateSkillCameraTacticsManager = CameraManager.CreateTactics<UltimateSkillCameraTacticsManager>(gameObject, ECameraType.UltimateSkill, isAutoDispose: false, isSetParent: false);
			m_ultimateSkillCameraTacticsManager.SetEnabled(isEnable: true);
			m_ultimateSkillCameraTacticsManager.blendDefinitionCustom = new BlendDefinitionCustom
			{
				m_Style = CinemachineBlendDefinition.Style.Cut,
				IsValid = true
			};
			m_playableDirector.Validate();
			m_playableDirector.Bind(m_unit.GetEntity<AliveEntity>().data.transform.GetRawTransform(), ETimelineBindType.Local, Vector3.zero, Vector3.zero, canBreak: false, null, null);
			if (m_playableDirector.gameObject != null && !m_followParent)
			{
				m_playableDirector.gameObject.transform.SetParent(null);
			}
			m_playableDirector.Play();
			if (m_playableDirector is TimelineControl)
			{
				CinemachineBrain.SoloCamera = (m_playableDirector as TimelineControl).fixedCamera;
			}
		});
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity.IsValid() && controllingEntity.entity is HeroEntity heroEntity)
		{
			heroEntity.data.IsInTimelineBehavior = true;
			controllingEntity.GetEntity<AliveEntity>().model.agentProxy.Get<RenderBevAgent>().ApplyLayerIndex(18, ERenderLayer.Timeline);
		}
	}

	public override void UpdateTime(float deltaTime, int frame)
	{
		base.UpdateTime(deltaTime, frame);
		if (m_playableDirector != null)
		{
			int num = frame - m_data.startFrame;
			m_playableDirector.SetTime((float)num * TimeManager.fixedDeltaTime);
		}
		if (m_start && m_showUIFrame > 0 && frame >= m_showUIFrame && !m_showUI)
		{
			m_PauseArgs.pause = false;
			ExternalManager.DispatchEvent(EExternalEventType.TmpPauseInput, m_PauseArgs);
			ClassManager.Free(m_PauseArgs);
			m_showUI = true;
			CameraManager.SetUIVisibleByCameraCulling(b: true);
		}
	}

	public override void End()
	{
		base.End();
		TryClearTokenSource(m_playableDirector);
		if (!m_start)
		{
			return;
		}
		if (!m_showUI)
		{
			m_PauseArgs.pause = false;
			ExternalManager.DispatchEvent(EExternalEventType.TmpPauseInput, m_PauseArgs);
			ClassManager.Free(m_PauseArgs);
			m_showUI = true;
			CameraManager.SetUIVisibleByCameraCulling(b: true);
		}
		if (m_unit.entity is AliveEntity aliveEntity)
		{
			aliveEntity.data.moveProperty.SetCantBePushed(_cantBePushed: false);
		}
		TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: false, m_unit.entity.data.entityId);
		if (m_playableDirector is TimelineControl)
		{
			CinemachineBrain.SoloCamera = null;
		}
		if (m_playableDirector == null)
		{
			return;
		}
		m_playableDirector.SetTime(m_playableDirector.duration * 0.99f);
		m_playableDirector.Stop();
		TimelineManager.Free(m_playableDirector);
		if (m_resetWhenEnd)
		{
			NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
			if (tactics != null)
			{
				EntityHandle controllingEntity = EntityManager.ControllingEntity;
				tactics.transposer.m_CameraDistance = m_data.defaultDistance;
				tactics.pov.m_VerticalAxis.Value = m_data.defaultY;
				tactics.pov.m_HorizontalAxis.Value = controllingEntity.entity.transform.rotation.eulerAngles.y + m_data.defaultX;
			}
			if (m_data.crossFadeTime > 0f)
			{
				m_ultimateSkillCameraTacticsManager.blendDefinitionCustom = new BlendDefinitionCustom
				{
					m_Style = CinemachineBlendDefinition.Style.Linear,
					m_Time = m_data.crossFadeTime / 1000f,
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
			EntityHandle controllingEntity2 = EntityManager.ControllingEntity;
			if (controllingEntity2 == null)
			{
				return;
			}
			if (controllingEntity2.IsValid() && controllingEntity2.entity is HeroEntity heroEntity)
			{
				heroEntity.data.IsInTimelineBehavior = false;
				controllingEntity2.GetEntity<AliveEntity>().model.agentProxy.Get<RenderBevAgent>().CancelLayerIndex(ERenderLayer.Timeline);
				heroEntity.Transmit(ETransmitType.ChangeModelActiveState, null);
			}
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
			m_playableDirector.Stop();
			m_playableDirector.gameObject.transform.localScale = Vector3.one;
			TimelineManager.Free(m_playableDirector);
		}
		m_playableDirector = null;
		m_camera = null;
	}
}
