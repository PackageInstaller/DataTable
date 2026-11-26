using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置单位不可被索敌", 0)]
[Category("世界/通用/战斗")]
[Description("当勾选为True时，该Item不会被技能索敌。\n注：不影响伤害判定，即该物件仍旧能被攻击打中，只是玩家不会转像该物件")]
public class EntityLockable : WorldFlowNode
{
	private FlowInput _in;

	private FlowOutput _out;

	private ValueInput<bool> _isCannotLocked;

	protected override void RegisterPorts()
	{
		_in = AddFlowInput(" ", OnInput);
		_out = AddFlowOutput(" ");
		_isCannotLocked = AddValueInput<bool>("是否不能被索敌");
	}

	private void OnInput(Flow f)
	{
		if (_isCannotLocked.value)
		{
			aliveEntity.data.banishProperty.SetCanBeSelected(b: false);
		}
		else
		{
			aliveEntity.data.banishProperty.SetCanBeSelected(b: true);
		}
		_out.Call(f);
	}
}
