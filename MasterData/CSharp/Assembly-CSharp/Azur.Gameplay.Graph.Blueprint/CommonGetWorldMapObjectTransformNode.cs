using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取物件位置+旋转", 0)]
[Category("世界/通用/副本")]
[Description("根据 worldGuid/sceneId 从 worldmap 表读取物件世界位置与欧拉角旋转，输出两个 Vector3")]
public class CommonGetWorldMapObjectTransformNode : WorldFlowNode
{
	private ValueInput<int> m_WorldGuid;

	private ValueInput<int> m_SceneId;

	protected override void RegisterPorts()
	{
		m_WorldGuid = AddValueInput<int>("worldGuid");
		m_SceneId = AddValueInput<int>("sceneId");
		AddValueOutput("Position", GetPosition);
		AddValueOutput("Rotation", GetRotation);
	}

	private Vector3 GetPosition()
	{
		TryResolveWorldMapTransform(m_WorldGuid.value, m_SceneId.value, out var result, out var _);
		return result;
	}

	private Vector3 GetRotation()
	{
		TryResolveWorldMapTransform(m_WorldGuid.value, m_SceneId.value, out var _, out var eulerRotation);
		return eulerRotation;
	}

	private static bool TryResolveWorldMapTransform(int worldGuid, int sceneId, out Vector3 position, out Vector3 eulerRotation)
	{
		position = Vector3.zero;
		eulerRotation = Vector3.zero;
		if (worldGuid == 0 || sceneId == 0)
		{
			return false;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldGuid, sceneId);
		if (data.rowOffset == 0)
		{
			return false;
		}
		position = data.Position;
		eulerRotation = data.Rotation.eulerAngles;
		return true;
	}
}
