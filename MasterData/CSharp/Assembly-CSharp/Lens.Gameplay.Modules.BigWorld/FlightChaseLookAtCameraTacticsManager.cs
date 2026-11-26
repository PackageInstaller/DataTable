using Cinemachine;
using Gameplay.Tools.RailEditor;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class FlightChaseLookAtCameraTacticsManager : RailCameraTacticsBase
{
	private EntityHandle _target;

	private Transform _targetTransform;

	private CinemachineComposer _composer;

	private ERailCameraLookAtType _lookAtType;

	protected override void EnterCamera(EnterRailCameraArgs args)
	{
		if (args.config.camConfig is RailLookAtCameraConfig railLookAtCameraConfig)
		{
			_target = args.target;
			_targetTransform = args.targetTransform;
			_lookAtType = railLookAtCameraConfig.lookAtType;
			cineMachineCamera.LookAt = CameraManager.GetLookAtNode().transform;
			cineMachineCamera.Follow = CameraManager.GetFollowNode().transform;
			UpdateLookAtNode();
			base.EnterCamera(args);
		}
	}

	public override void SetConfig(RailCameraBase camConfig)
	{
		if (!(camConfig?.configObject == null))
		{
			CinemachineVirtualCamera component = camConfig.configObject.GetComponent<CinemachineVirtualCamera>();
			CinemachineComposer cinemachineComponent = component.GetCinemachineComponent<CinemachineComposer>();
			CinemachineFramingTransposer cinemachineComponent2 = component.GetCinemachineComponent<CinemachineFramingTransposer>();
			transposer.m_TrackedObjectOffset = cinemachineComponent2.m_TrackedObjectOffset;
			transposer.m_LookaheadTime = cinemachineComponent2.m_LookaheadTime;
			transposer.m_LookaheadSmoothing = cinemachineComponent2.m_LookaheadSmoothing;
			transposer.m_LookaheadIgnoreY = cinemachineComponent2.m_LookaheadIgnoreY;
			transposer.m_XDamping = cinemachineComponent2.m_XDamping;
			transposer.m_YDamping = cinemachineComponent2.m_YDamping;
			transposer.m_ZDamping = cinemachineComponent2.m_ZDamping;
			transposer.m_TargetMovementOnly = cinemachineComponent2.m_TargetMovementOnly;
			transposer.m_ScreenX = cinemachineComponent2.m_ScreenX;
			transposer.m_ScreenY = cinemachineComponent2.m_ScreenY;
			transposer.m_CameraDistance = cinemachineComponent2.m_CameraDistance;
			transposer.m_DeadZoneWidth = cinemachineComponent2.m_DeadZoneWidth;
			transposer.m_DeadZoneHeight = cinemachineComponent2.m_DeadZoneHeight;
			transposer.m_DeadZoneDepth = cinemachineComponent2.m_DeadZoneDepth;
			transposer.m_UnlimitedSoftZone = cinemachineComponent2.m_UnlimitedSoftZone;
			transposer.m_SoftZoneWidth = cinemachineComponent2.m_SoftZoneWidth;
			transposer.m_SoftZoneHeight = cinemachineComponent2.m_SoftZoneHeight;
			transposer.m_BiasX = cinemachineComponent2.m_BiasX;
			transposer.m_BiasY = cinemachineComponent2.m_BiasY;
			transposer.m_CenterOnActivate = cinemachineComponent2.m_CenterOnActivate;
			_composer.m_TrackedObjectOffset = cinemachineComponent.m_TrackedObjectOffset;
			_composer.m_LookaheadTime = cinemachineComponent.m_LookaheadTime;
			_composer.m_LookaheadSmoothing = cinemachineComponent.m_LookaheadSmoothing;
			_composer.m_LookaheadIgnoreY = cinemachineComponent.m_LookaheadIgnoreY;
			_composer.m_HorizontalDamping = cinemachineComponent.m_HorizontalDamping;
			_composer.m_VerticalDamping = cinemachineComponent.m_VerticalDamping;
			_composer.m_ScreenX = cinemachineComponent.m_ScreenX;
			_composer.m_ScreenY = cinemachineComponent.m_ScreenY;
			_composer.m_DeadZoneWidth = cinemachineComponent.m_DeadZoneWidth;
			_composer.m_DeadZoneHeight = cinemachineComponent.m_DeadZoneHeight;
			_composer.m_SoftZoneWidth = cinemachineComponent.m_SoftZoneWidth;
			_composer.m_SoftZoneHeight = cinemachineComponent.m_SoftZoneHeight;
			_composer.m_BiasX = cinemachineComponent.m_BiasX;
			_composer.m_BiasY = cinemachineComponent.m_BiasY;
		}
	}

	public override void UpdateLookAtNode()
	{
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		if (_lookAtType == ERailCameraLookAtType.Monster || _lookAtType == ERailCameraLookAtType.AliveEntity)
		{
			AliveEntity aliveEntity = _target?.GetEntity<AliveEntity>();
			if (aliveEntity == null)
			{
				AliveEntity aliveEntity2 = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
				if (aliveEntity2 != null)
				{
					lookAtNode.transform.position = aliveEntity2.transform.position;
					lookAtNode.transform.rotation = aliveEntity2.transform.rotation;
				}
			}
			else
			{
				Vector3 position = aliveEntity.transform.position;
				lookAtNode.transform.position = position;
				lookAtNode.transform.rotation = aliveEntity.transform.rotation;
			}
		}
		else
		{
			lookAtNode.transform.position = _targetTransform.transform.position;
			lookAtNode.transform.rotation = _targetTransform.transform.rotation;
		}
	}

	public void ChangeLookAtTarget(EntityHandle target = null, Transform targetTransform = null)
	{
		_target = target;
		_targetTransform = targetTransform;
		UpdateLookAtNode();
	}
}
