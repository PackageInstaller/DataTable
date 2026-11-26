using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取大世界场景对象(World)", 0)]
[Category("世界/通用/entity")]
[Description("返回场景当中存在的实际单位")]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class WorldNpcVariable : WorldFlowNode
{
	[Name("单位的NPCID", 0)]
	[SerializeField]
	[ExposeField]
	protected BBParameter<long> m_getNpc;

	protected override void RegisterPorts()
	{
		AddValueOutput("WorldEntity", () => GetAliveEntity());
	}

	public EntityHandle GetAliveEntity()
	{
		EntityHandle entityHandle = AzurWorld.WorldMapMgr.TryGetEntity((int)m_getNpc.value);
		if (entityHandle == null || entityHandle.entity == null)
		{
			return null;
		}
		return entityHandle;
	}
}
