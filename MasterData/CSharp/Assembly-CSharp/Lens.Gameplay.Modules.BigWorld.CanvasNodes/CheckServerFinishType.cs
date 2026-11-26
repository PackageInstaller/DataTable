using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("检查服务器结果数据状态", 0)]
[Category("Battle/MonsterBattle/Condition")]
public class CheckServerFinishType : ConditionTask
{
	[Name("(get)服务器数据结果", 0)]
	public BBParameter<int> boardFinishType;

	[Name("通过条件", 0)]
	public EBattlerServerFinishType finishType;

	protected override string info => "检查服务器结果数据状态";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
	}

	protected override bool OnCheck()
	{
		return finishType == (EBattlerServerFinishType)boardFinishType.value;
	}
}
