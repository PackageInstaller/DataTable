using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CaptureCameraTacticsManager : NewCameraTacticsBase
{
	private CameraFixedFollow m_fixFollow;

	private float BigWorldFOV;

	private Vector2 BigWorldRotateAngle;

	private float m_battleCameraMiniDistance;

	private float m_battleCameraMaxDistance;

	private CameraDoTweenParameters m_cameraDoTweenParameters;

	private EFsmStateType m_curStateType;

	public CameraFixedFollow fixFollow => m_fixFollow;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		m_fixFollow = cameraPrefab.GetComponent<CameraFixedFollow>();
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		GameObject followNode = CameraManager.GetFollowNode();
		cineMachineCamera.LookAt = lookAtNode.transform;
		cineMachineCamera.Follow = followNode.transform;
		m_battleCameraMiniDistance = BattleConfigManager.Data.battleCameraMiniDistance;
		m_battleCameraMaxDistance = BattleConfigManager.Data.battleCameraMaxDistance;
		DefaultCameraPriorityType = ECameraPriorityType.MainCamera;
	}

	protected override void InitializeComponent()
	{
		base.InitializeComponent();
		m_cameraDoTweenParameters = cinemachineCameraPrefab.GetOrAddComponent<CameraDoTweenParameters>();
		inputProvider = cinemachineCameraPrefab.GetOrAddComponent<VirtualCameraInputProvider>();
		AddOrGetCameraComponent<CameraBehaviorComponent>(null);
	}

	protected override void InitializeDefaultParam()
	{
		base.InitializeDefaultParam();
		BigWorldFOV = DefaultFOV;
		BigWorldRotateAngle = new Vector2(pov.m_VerticalAxis.m_MinValue, pov.m_VerticalAxis.m_MaxValue);
	}

	public override void OnEnterBattle()
	{
		base.OnEnterBattle();
		DefaultFOV = BattleConfigManager.Data.battleFOV;
		m_cameraDoTweenParameters.DoTween(cineMachineCamera.m_Lens.FieldOfView, DefaultFOV, new Vector2(pov.m_VerticalAxis.m_MinValue, pov.m_VerticalAxis.m_MaxValue), BattleConfigManager.Data.battleRotateAngleY);
		m_fixFollow.distanceMin = BattleConfigManager.Data.battleCameraMiniDistance;
		pov.m_VerticalAxis.m_MinValue = BattleConfigManager.Data.battleRotateAngleY.x;
		pov.m_VerticalAxis.m_MaxValue = BattleConfigManager.Data.battleRotateAngleY.y;
	}

	public override void OnExitBattle()
	{
		base.OnExitBattle();
		DefaultFOV = BigWorldFOV;
		m_fixFollow.distanceMin = BattleConfigManager.Data.worldCameraMinDistance;
		m_cameraDoTweenParameters.DoTween(cineMachineCamera.m_Lens.FieldOfView, DefaultFOV, new Vector2(pov.m_VerticalAxis.m_MinValue, pov.m_VerticalAxis.m_MaxValue), BigWorldRotateAngle, CameraTweenType.ExitBattle);
		pov.m_VerticalAxis.m_MinValue = BigWorldRotateAngle.x;
		pov.m_VerticalAxis.m_MaxValue = BigWorldRotateAngle.y;
	}

	public override void OnSetFixFollowCameraOffset(EntityHandle entity)
	{
		fixFollow.RefreshEntityHipOffset(entity);
		DefaultOffset = fixFollow.GetNormalCamOffsetConfig();
		fixFollow.PlayOffset();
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
	}
}
