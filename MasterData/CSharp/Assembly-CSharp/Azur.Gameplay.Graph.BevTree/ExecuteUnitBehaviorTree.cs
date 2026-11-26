using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Category("WorldUnit")]
[Name("执行WorldUnit行为树", 0)]
[Description("在WorldUnit执行对应路径的行为树")]
public class ExecuteUnitBehaviorTree : OneBaseActionTask
{
	[Name("行为树配置id", 0)]
	public BBParameter<int> behaviorTreeConfigId;

	protected override bool OnPlay()
	{
		return InitBehaviorTree();
	}

	private bool InitBehaviorTree()
	{
		string value = string.Empty;
		TDWorldAi data = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(behaviorTreeConfigId.value);
		if (data != null)
		{
			value = data.GetPath();
		}
		WorldUnit worldUnit = null;
		worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		if (string.IsNullOrEmpty(value) || worldUnit == null)
		{
			return false;
		}
		GraphComponent component = worldUnit.GetComponent<GraphComponent>();
		if (component == null)
		{
			return false;
		}
		component.SwitchAI(behaviorTreeConfigId.value);
		return true;
	}
}
