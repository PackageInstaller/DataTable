using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("触发位置变化", 0)]
[Category("世界/通用/entity")]
[Description("将Entity的位置，传送到指定的位置上去，指定的位置应当是")]
public class SetEntityPosition : WorldFlowNode
{
	private FlowOutput m_success;

	private FlowOutput m_failed;

	private FlowOutput m_other;

	private ValueInput<Vector3> m_targetPos;

	private ValueInput<float> m_distance;

	private EntityInput<EntityHandle> m_targetEntity;

	private EntityInput<EntityHandle> m_entity;

	private int m_nowCount;

	private Flow m_flow;

	private Quaternion m_lookPos;

	[GatherPortsCallback]
	[Name("使用Vector3 表示位置", 0)]
	public bool m_isVector3;

	[GatherPortsCallback]
	[Name("强制关闭Loading界面（默认为false）", 0)]
	public bool m_isHideLoading;

	protected override void RegisterPorts()
	{
		AddFlowInput("PosChange", OnInputAdd);
		m_success = AddFlowOutput("Success");
		m_failed = AddFlowOutput("Failed");
		m_other = AddFlowOutput("Other");
		m_distance = AddValueInput<float>("Default Distance");
		if (m_isVector3)
		{
			m_targetPos = AddValueInput<Vector3>("TargetPos");
		}
		else
		{
			m_targetEntity = AddEntityInput<EntityHandle>("TargetEntity");
		}
		m_entity = AddEntityInput<EntityHandle>("ChangeEntity");
	}

	private void OnInputAdd(Flow f)
	{
		m_flow = f;
		Vector3 zero = Vector3.zero;
		zero = ((!m_isVector3) ? m_targetEntity.value.entity.transform.position : m_targetPos.value);
		BaseData.CollisionProperty collisionProperty = m_entity.value.entity.data.collisionProperty;
		FindPointCheckParam findPointCheckParam = null;
		float value = m_distance.value;
		Vector3 vector = new Vector3(value, 2f, value);
		if (collisionProperty.colliders.Count <= 0)
		{
			findPointCheckParam = FindPointUtility.CreateFindPointParam(zero, zero + vector, Vector3.zero, 2f, 1f);
		}
		else
		{
			BaseData.CollisionProperty.Collider collider = collisionProperty.colliders.get_Item(0);
			findPointCheckParam = FindPointUtility.CreateFindPointParam(zero, zero + vector, collider.center, collider.height, collider.radius);
		}
		findPointCheckParam.SetCheckHeightDifferenceInfo(zero, 2f);
		FindPointManager.FindPointResult result = FindPointManager.StartFindPoint(findPointCheckParam);
		m_lookPos = Quaternion.LookRotation(zero);
		OnPointFindOver(result);
	}

	private void OnPointFindOver(FindPointManager.FindPointResult result)
	{
		if (result.status == FindPointManager.FindPointStatus.Failed)
		{
			m_failed.Call(m_flow);
		}
		else if (result.status == FindPointManager.FindPointStatus.Succeed)
		{
			AzurWorld.positionMgr.ClientTransferStartFlow(result.point, m_lookPos.eulerAngles, ETranslateLoadingType.UIBlack);
		}
		else
		{
			m_other.Call(m_flow);
		}
	}

	private void TransferOver()
	{
		m_success.Call(m_flow);
	}
}
