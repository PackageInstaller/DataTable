using Azur.Core.MMap;
using Lens.Gameplay.Utility.LookAt.FinalIK;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class IKInfoBehavior : SkillBehaviorBase
{
	private EntityHandle m_entity;

	private ConfigIKInfoBehaviorData m_data;

	private LookAtIK m_lookAtIk;

	private LookAtController m_lookAtController;

	private Transform m_target;

	private float m_lookAtAngelLimit;

	private float m_maxRootAngel;

	private float m_targetSwitchSmoothTime;

	private float m_weightSmoothTime;

	private Transform m_oriTarget;

	private LookAtController.SolverTargetOverrideHandle m_solverTargetOverride;

	private bool m_hasAppliedInfo;

	private float m_rotateAngelLimit;

	public override string behaviorName { get; set; } = "IKInfoBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_data = data.ReadAs<ConfigIKInfoBehaviorData>();
	}

	private void ResetInfo()
	{
		if (m_hasAppliedInfo)
		{
			m_hasAppliedInfo = false;
			if (m_solverTargetOverride.HasValue)
			{
				LookAtController.SolverTargetOverrideHandle solverTargetOverride = m_solverTargetOverride;
				m_solverTargetOverride = default;
				solverTargetOverride.End();
			}
			else if (m_lookAtIk != null)
			{
				m_lookAtIk.solver.target = m_oriTarget;
			}
			if (m_lookAtController != null)
			{
				m_lookAtController.maxRootAngle = m_maxRootAngel;
				m_lookAtController.weightSmoothTime = m_weightSmoothTime;
				m_lookAtController.targetSwitchSmoothTime = m_targetSwitchSmoothTime;
				m_lookAtController.lookAtAngleLimit = m_lookAtAngelLimit;
				m_lookAtController.rotateAngleLimit = m_rotateAngelLimit;
			}
		}
	}

	public override void Start()
	{
		base.Start();
		ResetInfo();
		if (m_lookAtIk == null)
		{
			m_lookAtIk = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.lookAtIK;
		}
		if (m_lookAtController == null)
		{
			m_lookAtController = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.lookAtController;
		}
		m_hasAppliedInfo = true;
		if (m_lookAtIk != null)
		{
			if (m_target == null)
			{
				m_target = m_entity.GetEntity<AliveEntity>().transform.gameObject.transform.Find(m_data.target);
			}
			if (m_lookAtController != null)
			{
				m_solverTargetOverride = m_lookAtController.BeginSolverTargetOverride(m_target);
			}
			else
			{
				m_oriTarget = m_lookAtIk.solver.target;
				m_lookAtIk.solver.target = m_target;
			}
		}
		if (m_lookAtController != null)
		{
			m_lookAtAngelLimit = m_lookAtController.lookAtAngleLimit;
			m_rotateAngelLimit = m_lookAtController.rotateAngleLimit;
			m_maxRootAngel = m_lookAtController.maxRootAngle;
			m_targetSwitchSmoothTime = m_lookAtController.targetSwitchSmoothTime;
			m_weightSmoothTime = m_lookAtController.weightSmoothTime;
			m_lookAtController.rotateAngleLimit = m_data.maxRootAngel;
			m_lookAtController.weightSmoothTime = m_data.weightSmoothTime;
			m_lookAtController.targetSwitchSmoothTime = m_data.targetSwitchSmoothTime;
			m_lookAtController.lookAtAngleLimit = m_data.lookAtAngelLimit;
		}
	}

	public override void End()
	{
		base.End();
		ResetInfo();
	}

	public override void OnReset()
	{
		base.OnReset();
		ResetInfo();
		m_entity = null;
		m_data = default;
		m_lookAtIk = null;
		m_lookAtController = null;
		m_target = null;
		m_oriTarget = null;
	}
}
