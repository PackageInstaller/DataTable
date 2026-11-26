using Lens.Framework.Extension;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BreakCameraTacticsManager : NewCameraTacticsBase
{
	private Transform m_lockTargetNode;

	private EntityHandle m_tempLookAtTarget;

	private Transform m_followTransform;

	private Transform m_lookAtTransform;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = true)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		if (m_followTransform == null)
		{
			GameObject gameObject = new GameObject("Break-FollowNode");
			m_followTransform = gameObject.transform;
			m_followTransform.SetParent(parent.transform);
		}
		if (m_lookAtTransform == null)
		{
			GameObject gameObject2 = new GameObject("Break-FollowNode");
			m_lookAtTransform = gameObject2.transform;
			m_lookAtTransform.SetParent(parent.transform);
		}
	}

	protected override void InitializeComponent()
	{
		base.InitializeComponent();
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

	public void LockEntity(int entityID)
	{
		m_tempLookAtTarget = EntityManager.GetEntity(entityID);
		AliveEntity entity = m_tempLookAtTarget.GetEntity<AliveEntity>();
		if (entity != null && entity.data.aliveState == EEntityAliveState.Alive)
		{
			SetCameraFov(DefaultFOV + BattleConfigManager.Data.breakFOV);
			m_lockTargetNode = entity.model.GetTransform("HitPoint");
			cineMachineCamera.LookAt = m_lookAtTransform;
			cineMachineCamera.Follow = m_followTransform;
			SetVerticalAxisMaxValue(8f);
			SetVerticalAxisMinValue(8f);
			UpdateNode();
			CameraManager.GetTactics(ECameraType.NewWorld).ResetAllBehavior();
		}
	}

	public override void UpdateNode()
	{
		UpdateLookAtNode();
		UpdateFollowNode();
		UpdateHorizontalAxisValue();
	}

	public override void UpdateLookAtNode()
	{
		if (m_lockTargetNode.IsNull())
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null && controllingEntity.IsValid())
			{
				m_lookAtTransform.position = controllingEntity.entity.transform.position;
				m_lookAtTransform.rotation = controllingEntity.entity.transform.rotation;
			}
		}
		else
		{
			m_lookAtTransform.position = m_lockTargetNode.position;
			m_lookAtTransform.rotation = m_lockTargetNode.rotation;
		}
	}

	public override void UpdateFollowNode()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null && controllingEntity.IsValid())
		{
			m_followTransform.position = controllingEntity.entity.transform.position;
			m_followTransform.rotation = controllingEntity.entity.transform.rotation;
		}
	}

	public void UpdateHorizontalAxisValue()
	{
		Vector3 to = m_lookAtTransform.position - m_followTransform.transform.position;
		float num = Vector3.SignedAngle(Vector3.forward, to, Vector3.up);
		SetHorizontalAxisMinValue(num);
		SetHorizontalAxisMaxValue(num);
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
	}

	public override void OnSwitchExit()
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
		tactics.StopBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateX);
		tactics.StopBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateY);
		tactics.SetCameraPOVHorizontal(GetCameraPovH());
		tactics.SetCameraPOVVertical(GetCameraPovV());
		base.OnSwitchExit();
	}
}
