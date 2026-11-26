using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("(通用)获取当前副本的数据", 0)]
[Category("世界/通用/副本")]
[Description("获取当前副本的数据")]
public class CommonGetCurrentDungeonDataNode : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddValueOutput("当前场景id", GetCurrentDungeonSceneId);
	}

	private int GetCurrentDungeonSceneId()
	{
		return AzurWorld.Instance.CurWorldId;
	}
}
