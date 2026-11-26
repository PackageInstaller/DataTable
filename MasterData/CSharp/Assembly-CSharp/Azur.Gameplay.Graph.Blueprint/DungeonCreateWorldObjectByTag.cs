using System.Collections.Generic;
using Azur.Gameplay.Dungeon;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("筛选满足tag条件的worldObj", 0)]
[Category("世界/副本")]
[Description("筛选满足tag条件的worldObj，如果是所有，则不筛选")]
public class DungeonCreateWorldObjectByTag : WorldFlowNode
{
	[Name("是否全部刷出", 0)]
	public BBParameter<bool> isAll;

	[Name("筛选tag", 0)]
	public BBParameter<List<int>> tags;

	private List<int> m_objIds;

	protected override void RegisterPorts()
	{
		FlowOutput _o = AddFlowOutput("Out");
		AddValueOutput("需要创建的列表", () => m_objIds);
		AddFlowInput("In", (Flow f) =>
		{
			status = Status.Running;
			IDungeonManager dungeonMgr = AzurWorld.DungeonMgr;
			m_objIds = new List<int>();
			if (isAll != null && isAll.value)
			{
				dungeonMgr.GetAllWorldObjectIds(ref m_objIds);
				status = Status.Success;
				_o.Call(f);
			}
			else if (tags != null && tags.value != null && tags.value.Count > 0)
			{
				dungeonMgr.FilterWorldObjectToTag(tags.value, ref m_objIds);
				status = Status.Success;
				_o.Call(f);
			}
			else
			{
				status = Status.Error;
				_o.Call(f);
			}
		});
	}
}
