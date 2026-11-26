using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("是否在战斗中", 0)]
[Category("世界/通用/战斗")]
[Description("判断目标Entity是否在战斗中，未传入Entity时默认判断蓝图自身Entity")]
public class GameStateIsBattle : WorldFlowNode
{
	private FlowInput _in;

	private ValueInput<EntityHandle> m_Entity;

	private FlowOutput m_becameTrue;

	private FlowOutput m_becameFalse;

	protected override void RegisterPorts()
	{
		_in = AddFlowInput("In", OnInput);
		m_Entity = AddValueInput<EntityHandle>("Entity");
		m_becameTrue = AddFlowOutput("True");
		m_becameFalse = AddFlowOutput("False");
	}

	private void OnInput(Flow f)
	{
		if (Check())
		{
			m_becameTrue.Call(default);
		}
		else
		{
			m_becameFalse.Call(default);
		}
	}

	public bool Check()
	{
		return BattleManager.IsInBattle(m_Entity?.GetValue() ?? entity);
	}
}
