using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Common/Action")]
[Description("设置战斗结果(广播)")]
[Name("设置战斗结果(广播)", 0)]
public class SetGameFinishType : ActionTask
{
	[Name("战斗结果", 0)]
	public EBattlerServerFinishType finishType;

	[Name("设置战斗结果（黑板）", 0)]
	public BBParameter<int> boradFinishType;

	protected override string info => "设置战斗结果";

	protected override void OnExecute()
	{
		boradFinishType.value = (int)finishType;
		VarList varList = VarList.Get();
		varList.AddInt((int)finishType);
		EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.BattleResult, varList);
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
