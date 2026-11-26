using Cinemachine;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class GroupCameraTacticsManager : NewCameraTacticsBase
{
	public string myPath;

	private const string GroupLookNode = "GroupLookNode";

	private CinemachineTargetGroup m_targetGroup;

	private GameObject m_groupLookNode;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		m_groupLookNode = GameObject.Find("GroupLookNode");
		if (m_groupLookNode == null)
		{
			m_groupLookNode = new GameObject("GroupLookNode");
			m_groupLookNode.transform.SetParent(parent.transform);
		}
		Entity entity = EntityManager.ControllingEntity.GetEntity<Entity>();
		if (entity != null)
		{
			m_groupLookNode.transform.position = entity.transform.position;
		}
		m_targetGroup = m_groupLookNode.GetComponent<CinemachineTargetGroup>();
		if (m_targetGroup == null)
		{
			m_targetGroup = m_groupLookNode.AddComponent<CinemachineTargetGroup>();
		}
		RemoveAllLookAtEntity();
		cineMachineCamera.LookAt = m_groupLookNode.transform;
		cineMachineCamera.Follow = m_groupLookNode.transform;
		transposer.m_GroupFramingMode = CinemachineFramingTransposer.FramingMode.HorizontalAndVertical;
		transposer.m_AdjustmentMode = CinemachineFramingTransposer.AdjustmentMode.ZoomOnly;
		transposer.m_GroupFramingSize = 0.001f;
		transposer.m_MinimumFOV = 3f;
		transposer.m_MaximumFOV = 75f;
	}

	public override void Update()
	{
		base.Update();
		Entity entity = EntityManager.ControllingEntity.GetEntity<Entity>();
		if (entity != null)
		{
			m_groupLookNode.transform.position = entity.transform.position;
		}
	}

	public void RemoveAllLookAtEntity()
	{
		CinemachineTargetGroup.Target[] targets = m_targetGroup.m_Targets;
		for (int i = 0; i < targets.Length; i++)
		{
			CinemachineTargetGroup.Target target = targets[i];
			m_targetGroup.RemoveMember(target.target);
		}
		m_targetGroup.DoUpdate();
	}

	public void RemoveLookAtEntity(Transform target)
	{
		m_targetGroup.RemoveMember(target);
		m_targetGroup.DoUpdate();
	}

	public void AddLookAtEntity(Transform target, float weight, float radius)
	{
		m_targetGroup.AddMember(target, weight, radius);
		m_targetGroup.DoUpdate();
	}
}
