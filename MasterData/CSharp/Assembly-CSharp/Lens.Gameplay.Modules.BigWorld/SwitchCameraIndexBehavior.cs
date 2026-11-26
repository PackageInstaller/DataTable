using Azur.Core.MMap;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class SwitchCameraIndexBehavior : SkillBehaviorBase
{
	private ConfigSwitchCameraIndexBehaviorData m_data;

	private MonsterEntity m_entity;

	private int m_cameraIndex;

	private int m_time;

	private AnimationCurve m_curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public override string behaviorName { get; set; } = "SwitchCameraIndexBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_data = data.ReadAs<ConfigSwitchCameraIndexBehaviorData>();
		m_entity = entity.GetEntity<MonsterEntity>();
		m_cameraIndex = m_data.cameraIndex;
		m_time = m_data.time;
		m_curve = m_data.curve.ToAnimationCurve();
	}

	public override void Start()
	{
		base.Start();
		if (m_entity == null || !m_entity.IsValid())
		{
			return;
		}
		m_entity.data.lookAtCameraIndex = m_cameraIndex;
		if (CameraManager.IsCurrentCamera(ECameraType.LookAt))
		{
			LookAtCameraTacticsManager lookAtCameraTacticsManager = CameraManager.GetTactics(ECameraType.LookAt) as LookAtCameraTacticsManager;
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			AliveEntity aliveEntity = LockUtility.GetLookAtTarget(controllingEntity)?.GetEntity<AliveEntity>();
			if (lookAtCameraTacticsManager != null && aliveEntity != null && m_entity.data.entityId == aliveEntity.data.entityId)
			{
				lookAtCameraTacticsManager.SwitchLookAtCamera(LockUtility.GetLookAtTarget(controllingEntity), m_curve, m_time);
			}
		}
	}

	public override void End()
	{
		base.End();
	}

	public override void OnReset()
	{
		base.OnReset();
		m_data = default;
		m_entity = null;
		m_cameraIndex = 0;
		m_time = 0;
		m_curve = null;
	}
}
