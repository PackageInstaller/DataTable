using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("和目标Entity的可视情况", 0)]
[Category("Entity/可视检测")]
public class CheckVisibleToEntity : ConditionTask
{
	[RequiredField]
	[BlackboardOnly]
	public BBParameter<EntityWrap> checkTarget;

	[Name("监测点偏移", 0)]
	public List<Vector3> checkOffsets = new List<Vector3>();

	[Name("可视阈值(0-always)", 0)]
	public int checkCount;

	[Name("NPC起始节点", 0)]
	public string startNode = "Neck";

	[Name("视线距离", 0)]
	public float visionDistance;

	private Transform m_StartTrans;

	private RaycastHit m_HitInfo;

	protected override string info => "能够看到 " + checkTarget;

	protected override bool OnCheck()
	{
		EntityHandle entityHandle = checkTarget.value.entity;
		if (entityHandle?.entity == null)
		{
			return false;
		}
		CapsuleCollider component = entityHandle.entity.transform.gameObject.GetComponent<CapsuleCollider>();
		if (component == null)
		{
			return false;
		}
		if (m_StartTrans == null)
		{
			ModelControl component2 = entity.entity.transform.gameObject.GetComponent<ModelControl>();
			if (component2 == null)
			{
				return false;
			}
			m_StartTrans = component2.GetTransByName(startNode);
			if (m_StartTrans == null)
			{
				return false;
			}
		}
		if (checkCount <= 0)
		{
			return true;
		}
		int num = 0;
		for (int i = 0; i < checkOffsets.Count; i++)
		{
			Vector3 vector = entityHandle.entity.transform.position + GetOffsetPos(component, checkOffsets.get_Item(i));
			if (Physics.Raycast(m_StartTrans.position, vector - m_StartTrans.position, out m_HitInfo, visionDistance))
			{
				if (m_HitInfo.collider.name == entityHandle.entity.transform.gameObject.name)
				{
					num++;
				}
				if (num >= checkCount)
				{
					return true;
				}
			}
		}
		return false;
	}

	private Vector3 GetOffsetPos(CapsuleCollider collider, Vector3 offset)
	{
		offset.x = ((offset.x >= 0f) ? Mathf.Min(collider.radius - 0.01f, offset.x) : Mathf.Max(0f - collider.radius + 0.01f, offset.x));
		offset.z = ((offset.z >= 0f) ? Mathf.Min(collider.radius - 0.01f, offset.z) : Mathf.Max(0f - collider.radius + 0.01f, offset.z));
		offset.y = ((offset.y >= 0f) ? Mathf.Min(collider.height / 2f - 0.01f, offset.y) : Mathf.Max((0f - collider.height) / 2f + 0.01f, offset.y));
		return collider.center + offset;
	}
}
