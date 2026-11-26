using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("【物体寻路】 动态路点导航器", 0)]
[Category("世界/通用/entity")]
[Description("【物体寻路】 动态路点导航器")]
public class PolyLineNavigatorData : WorldFlowNode
{
	[Name("路点数量", 0)]
	[GatherPortsCallback]
	public float wayPointsNum;

	[Name("开启Navmesh", 0)]
	public bool useNavmesh;

	private List<ValueInput<EntityHandle>> m_Entitys = new List<ValueInput<EntityHandle>>();

	private List<ValueInput<Vector3>> m_Positions = new List<ValueInput<Vector3>>();

	protected override void RegisterPorts()
	{
		AddValueOutput("out", GetData);
		for (int i = 0; (float)i < wayPointsNum; i++)
		{
			m_Entitys.Add(AddValueInput<EntityHandle>("路点坐标系_{0}".SafeFormat(i)));
			m_Positions.Add(AddValueInput<Vector3>("路点坐标_{0}".SafeFormat(i)));
		}
	}

	private ItemMoveNode.NavigatorInputData GetData()
	{
		List<PolyLinePoint> list = new List<PolyLinePoint>();
		for (int i = 0; (float)i < wayPointsNum; i++)
		{
			EntityHandle value = m_Entitys.get_Item(i).value;
			Vector3 value2 = m_Positions.get_Item(i).value;
			list.Add(new PolyLinePoint
			{
				Target = value?.entity.transform.GetRawTransform(),
				LocalPosition = value2
			});
		}
		return new ItemMoveNode.NavigatorInputData
		{
			type = (useNavmesh ? ItemMoveConst.EMoveNavigatorType.PolyLineWithNavMesh : ItemMoveConst.EMoveNavigatorType.PolyLine),
			data = new PolyLineNavigatorInitData
			{
				WayPointList = list
			}
		};
	}
}
