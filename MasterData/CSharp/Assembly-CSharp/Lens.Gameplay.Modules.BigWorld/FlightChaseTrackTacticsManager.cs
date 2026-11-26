using Cinemachine;
using Gameplay.Tools.RailEditor;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class FlightChaseTrackTacticsManager : RailCameraTacticsBase
{
	private CinemachineTrackedDolly trackedDolly;

	private CinemachineComposer aimComposer;

	private RailTrackCameraConfigTransition paramTransition;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = true)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		paramTransition = new RailTrackCameraConfigTransition();
		paramTransition.curves = MyCurve.easeInOutSine;
		paramTransition.over = true;
	}

	protected override void InitializeComponent()
	{
		base.InitializeComponent();
		trackedDolly = cineMachineCamera.GetCinemachineComponent<CinemachineTrackedDolly>();
		aimComposer = cineMachineCamera.GetCinemachineComponent<CinemachineComposer>();
	}

	protected override void EnterCamera()
	{
		SetAutoDolly(autoDolly: false);
		base.EnterCamera();
		SetPathPosition(0f);
	}

	public void ChangeComposerByConfig(RailTrackCameraConfig config)
	{
		if (!(aimComposer == null))
		{
			CameraAimComposerConfig aimConfig = config.aimConfig;
			aimComposer.m_TrackedObjectOffset = aimConfig.aimTrackedObjectOffset;
			aimComposer.m_HorizontalDamping = aimConfig.horizontalDamping;
			aimComposer.m_VerticalDamping = aimConfig.verticalDamping;
			aimComposer.m_ScreenX = aimConfig.screenX;
			aimComposer.m_ScreenY = aimConfig.screenY;
			aimComposer.m_DeadZoneWidth = aimConfig.deadZoneWidth;
			aimComposer.m_DeadZoneHeight = aimConfig.deadZoneHeight;
			aimComposer.m_SoftZoneWidth = aimConfig.softZoneWidth;
			aimComposer.m_SoftZoneHeight = aimConfig.softZoneHeight;
		}
	}

	public void ChangeBodyPathOffset(Vector3 configBodyPathOffset)
	{
		if (!(trackedDolly == null))
		{
			trackedDolly.m_PathOffset = configBodyPathOffset;
		}
	}

	public override void SetConfig(RailCameraBase camConfig)
	{
		if (camConfig.configObject != null)
		{
			CinemachineVirtualCamera component = camConfig.configObject.GetComponent<CinemachineVirtualCamera>();
			CinemachineTrackedDolly cinemachineTrackedDolly = component?.GetCinemachineComponent<CinemachineTrackedDolly>();
			CinemachineComposer cinemachineComposer = component?.GetCinemachineComponent<CinemachineComposer>();
			if (cinemachineTrackedDolly != null)
			{
				trackedDolly.m_PositionUnits = cinemachineTrackedDolly.m_PositionUnits;
				trackedDolly.m_PathOffset = cinemachineTrackedDolly.m_PathOffset;
				trackedDolly.m_XDamping = cinemachineTrackedDolly.m_XDamping;
				trackedDolly.m_YDamping = cinemachineTrackedDolly.m_YDamping;
				trackedDolly.m_ZDamping = cinemachineTrackedDolly.m_ZDamping;
				trackedDolly.m_CameraUp = cinemachineTrackedDolly.m_CameraUp;
				trackedDolly.m_AutoDolly = cinemachineTrackedDolly.m_AutoDolly;
			}
			if (cinemachineComposer != null)
			{
				aimComposer.m_TrackedObjectOffset = cinemachineComposer.m_TrackedObjectOffset;
				aimComposer.m_LookaheadTime = cinemachineComposer.m_LookaheadTime;
				aimComposer.m_LookaheadSmoothing = cinemachineComposer.m_LookaheadSmoothing;
				aimComposer.m_LookaheadIgnoreY = cinemachineComposer.m_LookaheadIgnoreY;
				aimComposer.m_HorizontalDamping = cinemachineComposer.m_HorizontalDamping;
				aimComposer.m_VerticalDamping = cinemachineComposer.m_VerticalDamping;
				aimComposer.m_ScreenX = cinemachineComposer.m_ScreenX;
				aimComposer.m_ScreenY = cinemachineComposer.m_ScreenY;
				aimComposer.m_DeadZoneWidth = cinemachineComposer.m_DeadZoneWidth;
				aimComposer.m_DeadZoneHeight = cinemachineComposer.m_DeadZoneHeight;
				aimComposer.m_SoftZoneWidth = cinemachineComposer.m_SoftZoneWidth;
				aimComposer.m_SoftZoneHeight = cinemachineComposer.m_SoftZoneHeight;
				aimComposer.m_BiasX = cinemachineComposer.m_BiasX;
				aimComposer.m_BiasY = cinemachineComposer.m_BiasY;
			}
		}
		else if (camConfig is RailTrackCameraConfig railTrackCameraConfig)
		{
			SetCameraFov(railTrackCameraConfig.fov);
			SetCameraDis(railTrackCameraConfig.cameraDistance);
			ChangeBodyPathOffset(railTrackCameraConfig.bodyPathOffset);
			ChangeComposerByConfig(railTrackCameraConfig);
		}
	}

	public override void ChangeConfig(RailCameraBase camConfig)
	{
		base.ChangeConfig(camConfig);
		paramTransition.over = false;
		paramTransition.maxTime = camConfig.time;
		paramTransition.remainTime = 0f;
		if (camConfig.configObject != null)
		{
			CinemachineVirtualCamera component = camConfig.configObject.GetComponent<CinemachineVirtualCamera>();
			CinemachineTrackedDolly cinemachineTrackedDolly = component?.GetCinemachineComponent<CinemachineTrackedDolly>();
			CinemachineComposer cinemachineComposer = component?.GetCinemachineComponent<CinemachineComposer>();
			if (cinemachineTrackedDolly != null)
			{
				paramTransition.oPathOffset = trackedDolly.m_PathOffset;
				paramTransition.oTrackDamping = new Vector3(trackedDolly.m_XDamping, trackedDolly.m_YDamping, trackedDolly.m_ZDamping);
				paramTransition.tPathOffset = cinemachineTrackedDolly.m_PathOffset;
				paramTransition.tTrackDamping = new Vector3(cinemachineTrackedDolly.m_XDamping, cinemachineTrackedDolly.m_YDamping, cinemachineTrackedDolly.m_ZDamping);
				trackedDolly.m_PositionUnits = cinemachineTrackedDolly.m_PositionUnits;
				trackedDolly.m_CameraUp = cinemachineTrackedDolly.m_CameraUp;
				trackedDolly.m_AutoDolly = cinemachineTrackedDolly.m_AutoDolly;
			}
			if (cinemachineComposer != null)
			{
				paramTransition.oTrackObjectOffset = aimComposer.m_TrackedObjectOffset;
				paramTransition.oAimHorizontalDamping = aimComposer.m_HorizontalDamping;
				paramTransition.oAimVerticalDamping = aimComposer.m_VerticalDamping;
				paramTransition.oAimScreen = new Vector2(aimComposer.m_ScreenX, aimComposer.m_ScreenY);
				paramTransition.oDeadZone = new Vector2(aimComposer.m_DeadZoneWidth, aimComposer.m_DeadZoneHeight);
				paramTransition.oSoftZone = new Vector2(aimComposer.m_SoftZoneWidth, aimComposer.m_SoftZoneHeight);
				paramTransition.oBias = new Vector2(aimComposer.m_BiasX, aimComposer.m_BiasY);
				paramTransition.tTrackObjectOffset = cinemachineComposer.m_TrackedObjectOffset;
				paramTransition.tAimHorizontalDamping = cinemachineComposer.m_HorizontalDamping;
				paramTransition.tAimVerticalDamping = cinemachineComposer.m_VerticalDamping;
				paramTransition.tAimScreen = new Vector2(cinemachineComposer.m_ScreenX, cinemachineComposer.m_ScreenY);
				paramTransition.tDeadZone = new Vector2(cinemachineComposer.m_DeadZoneWidth, cinemachineComposer.m_DeadZoneHeight);
				paramTransition.tSoftZone = new Vector2(cinemachineComposer.m_SoftZoneWidth, cinemachineComposer.m_SoftZoneHeight);
				paramTransition.tBias = new Vector2(cinemachineComposer.m_BiasX, cinemachineComposer.m_BiasY);
				aimComposer.m_LookaheadTime = cinemachineComposer.m_LookaheadTime;
				aimComposer.m_LookaheadSmoothing = cinemachineComposer.m_LookaheadSmoothing;
				aimComposer.m_LookaheadIgnoreY = cinemachineComposer.m_LookaheadIgnoreY;
			}
		}
		else if (camConfig is RailTrackCameraConfig railTrackCameraConfig)
		{
			paramTransition.oPathOffset = trackedDolly.m_PathOffset;
			paramTransition.tPathOffset = railTrackCameraConfig.bodyPathOffset;
			CameraAimComposerConfig aimConfig = railTrackCameraConfig.aimConfig;
			paramTransition.oTrackObjectOffset = aimComposer.m_TrackedObjectOffset;
			paramTransition.oAimHorizontalDamping = aimComposer.m_HorizontalDamping;
			paramTransition.oAimVerticalDamping = aimComposer.m_VerticalDamping;
			paramTransition.oAimScreen = new Vector2(aimComposer.m_ScreenX, aimComposer.m_ScreenY);
			paramTransition.oDeadZone = new Vector2(aimComposer.m_DeadZoneWidth, aimComposer.m_DeadZoneHeight);
			paramTransition.oSoftZone = new Vector2(aimComposer.m_SoftZoneWidth, aimComposer.m_SoftZoneHeight);
			paramTransition.oBias = new Vector2(aimComposer.m_BiasX, aimComposer.m_BiasY);
			paramTransition.tTrackObjectOffset = aimConfig.aimTrackedObjectOffset;
			paramTransition.tAimHorizontalDamping = aimConfig.horizontalDamping;
			paramTransition.tAimVerticalDamping = aimConfig.verticalDamping;
			paramTransition.tAimScreen = new Vector2(aimConfig.screenX, aimConfig.screenY);
			paramTransition.tDeadZone = new Vector2(aimConfig.deadZoneWidth, aimConfig.deadZoneHeight);
			paramTransition.tSoftZone = new Vector2(aimConfig.softZoneWidth, aimConfig.softZoneHeight);
		}
	}

	public override void ChangeParamUpdate()
	{
		base.ChangeParamUpdate();
		if (!paramTransition.over)
		{
			paramTransition.remainTime += TimeManager.globalDeltaTime;
			if (paramTransition.remainTime >= paramTransition.maxTime)
			{
				trackedDolly.m_PathOffset = paramTransition.tPathOffset;
				trackedDolly.m_XDamping = paramTransition.tTrackDamping.x;
				trackedDolly.m_YDamping = paramTransition.tTrackDamping.y;
				trackedDolly.m_ZDamping = paramTransition.tTrackDamping.z;
				aimComposer.m_TrackedObjectOffset = paramTransition.tTrackObjectOffset;
				aimComposer.m_HorizontalDamping = paramTransition.tAimHorizontalDamping;
				aimComposer.m_VerticalDamping = paramTransition.tAimVerticalDamping;
				aimComposer.m_ScreenX = paramTransition.tAimScreen.x;
				aimComposer.m_ScreenY = paramTransition.tAimScreen.y;
				aimComposer.m_DeadZoneWidth = paramTransition.tDeadZone.x;
				aimComposer.m_DeadZoneHeight = paramTransition.tDeadZone.y;
				aimComposer.m_SoftZoneWidth = paramTransition.tSoftZone.x;
				aimComposer.m_SoftZoneHeight = paramTransition.tSoftZone.y;
				aimComposer.m_BiasX = paramTransition.tBias.x;
				aimComposer.m_BiasY = paramTransition.tBias.y;
				paramTransition.callback?.Invoke(obj: true);
				paramTransition.callback = null;
				paramTransition.over = true;
			}
			else
			{
				float num = paramTransition.remainTime / paramTransition.maxTime;
				MyFloat myFloat = paramTransition.curves.Evaluate(num);
				Vector3 pathOffset = paramTransition.oPathOffset + (paramTransition.tPathOffset - paramTransition.oPathOffset) * myFloat;
				trackedDolly.m_PathOffset = pathOffset;
				Vector3 vector = paramTransition.oTrackDamping + (paramTransition.tTrackDamping - paramTransition.oTrackDamping) * myFloat;
				trackedDolly.m_XDamping = vector.x;
				trackedDolly.m_YDamping = vector.y;
				trackedDolly.m_ZDamping = vector.z;
				Vector3 trackedObjectOffset = paramTransition.oTrackObjectOffset + (paramTransition.tTrackObjectOffset - paramTransition.oTrackObjectOffset) * myFloat;
				aimComposer.m_TrackedObjectOffset = trackedObjectOffset;
				MyFloat myFloat2 = paramTransition.oAimHorizontalDamping + (paramTransition.tAimHorizontalDamping - paramTransition.oAimHorizontalDamping) * myFloat;
				aimComposer.m_HorizontalDamping = myFloat2;
				MyFloat myFloat3 = paramTransition.oAimVerticalDamping + (paramTransition.tAimVerticalDamping - paramTransition.oAimVerticalDamping) * myFloat;
				aimComposer.m_VerticalDamping = myFloat3;
				Vector2 vector2 = paramTransition.oAimScreen + (paramTransition.tAimScreen - paramTransition.oAimScreen) * myFloat;
				aimComposer.m_ScreenX = vector2.x;
				aimComposer.m_ScreenY = vector2.y;
				Vector2 vector3 = paramTransition.oDeadZone + (paramTransition.tDeadZone - paramTransition.oDeadZone) * myFloat;
				aimComposer.m_DeadZoneWidth = vector3.x;
				aimComposer.m_DeadZoneHeight = vector3.y;
				Vector2 vector4 = paramTransition.oSoftZone + (paramTransition.tSoftZone - paramTransition.oSoftZone) * myFloat;
				aimComposer.m_SoftZoneWidth = vector4.x;
				aimComposer.m_SoftZoneHeight = vector4.y;
				Vector2 vector5 = paramTransition.oBias + (paramTransition.tBias - paramTransition.oBias) * myFloat;
				aimComposer.m_BiasX = vector5.x;
				aimComposer.m_BiasY = vector5.y;
			}
		}
	}

	public void SetPathPosition(float pathPosition)
	{
		trackedDolly.m_PathPosition = pathPosition;
	}

	public void SetAutoDolly(bool autoDolly)
	{
		CinemachineTrackedDolly.AutoDolly autoDolly2 = trackedDolly.m_AutoDolly;
		CinemachineTrackedDolly.AutoDolly autoDolly3 = new CinemachineTrackedDolly.AutoDolly
		{
			m_Enabled = autoDolly,
			m_PositionOffset = autoDolly2.m_PositionOffset,
			m_SearchRadius = autoDolly2.m_SearchRadius,
			m_SearchResolution = autoDolly2.m_SearchResolution
		};
		trackedDolly.m_AutoDolly = autoDolly3;
	}

	protected override void EndCamera()
	{
		SetAutoDolly(autoDolly: false);
		SetPathPosition(0f);
		base.EndCamera();
	}
}
