using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetBreakSkillCameraTacticsManager : NewCameraTacticsBase
{
	private CameraFixedFollowBase m_fixFollow;

	private float BigWorldFOV;

	private Vector2 BigWorldRotateAngle;

	private float m_battleCameraMiniDistance;

	private float m_battleCameraMaxDistance;

	private GameObject m_followObj;

	private GameObject m_lookAtObj;

	public CameraFixedFollowBase fixFollow => m_fixFollow;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		m_fixFollow = cameraPrefab.GetComponent<CameraFixedFollowBase>();
		m_battleCameraMiniDistance = BattleConfigManager.Data.battleCameraMiniDistance;
		m_battleCameraMaxDistance = BattleConfigManager.Data.battleCameraMaxDistance;
		DefaultCameraPriorityType = ECameraPriorityType.JointStrikeSkillCamera;
	}

	public void SetFollowObj(GameObject followObj)
	{
		m_followObj = followObj;
		cineMachineCamera.Follow = m_followObj.transform;
	}

	public void SetLookAtObj(GameObject lookAtObj)
	{
		m_lookAtObj = lookAtObj;
		cineMachineCamera.LookAt = m_lookAtObj.transform;
	}

	protected override void InitializeComponent()
	{
		base.InitializeComponent();
		inputProvider = cinemachineCameraPrefab.GetOrAddComponent<VirtualCameraInputProvider>();
		AddOrGetCameraComponent<CameraBehaviorComponent>(null);
	}

	protected override void InitializeDefaultParam()
	{
		base.InitializeDefaultParam();
		BigWorldFOV = DefaultFOV;
		BigWorldRotateAngle = new Vector2(pov.m_VerticalAxis.m_MinValue, pov.m_VerticalAxis.m_MaxValue);
	}

	public void SetCameraLimitDistance(float minDistance, float maxDistance)
	{
		m_battleCameraMiniDistance = minDistance;
		m_battleCameraMaxDistance = maxDistance;
	}

	public override void OnEnterBattle()
	{
		base.OnEnterBattle();
		DefaultFOV = BattleConfigManager.Data.battleFOV;
		cineMachineCamera.m_Lens.FieldOfView = DefaultFOV;
		pov.m_VerticalAxis.m_MinValue = BattleConfigManager.Data.battleRotateAngleY.x;
		pov.m_VerticalAxis.m_MaxValue = BattleConfigManager.Data.battleRotateAngleY.y;
	}

	public override void OnExitBattle()
	{
		base.OnExitBattle();
		DefaultFOV = BigWorldFOV;
		cineMachineCamera.m_Lens.FieldOfView = DefaultFOV;
		pov.m_VerticalAxis.m_MinValue = BigWorldRotateAngle.x;
		pov.m_VerticalAxis.m_MaxValue = BigWorldRotateAngle.y;
	}

	public void SetVerticalAxisMinValue(float value)
	{
		pov.m_VerticalAxis.m_MinValue = value;
	}

	public void SetVerticalAxisMaxValue(float value)
	{
		pov.m_VerticalAxis.m_MaxValue = value;
	}

	public void SetHorizontalAxisMinValue(float value)
	{
		pov.m_HorizontalAxis.m_MinValue = value;
	}

	public void SetHorizontalAxisMaxValue(float value)
	{
		pov.m_HorizontalAxis.m_MaxValue = value;
	}

	public override void OnSwitchExitFinish()
	{
		base.OnSwitchExitFinish();
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.Transmit(ETransmitType.SetDefaultListenerTransformation, null);
	}

	public override void Update()
	{
		base.Update();
	}

	public override void LateUpdate()
	{
		base.LateUpdate();
	}

	public override void Dispose()
	{
		base.Dispose();
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	protected override void OnLimitDistance()
	{
		base.OnLimitDistance();
		float cameraDistance = transposer.m_CameraDistance;
		cameraDistance = Mathf.Clamp(cameraDistance, m_battleCameraMiniDistance, m_battleCameraMaxDistance);
		transposer.m_CameraDistance = cameraDistance;
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		if (m_followObj != null)
		{
			cineMachineCamera.LookAt = m_followObj.transform;
			cineMachineCamera.Follow = m_followObj.transform;
		}
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.Transmit(ETransmitType.ReSetDefaultListenerTransformation, null);
	}
}
