using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("触发引导计数")]
[Name("触发引导计数", 0)]
public class CustomTriggerGuide : ActionTask
{
	[Name("阶段", 999)]
	public int stage;

	[Name("引导ID", 999)]
	public int id;

	[Name("需要执行次数", 999)]
	public int count;

	[Name("当前执行次数", 999)]
	public BBParameter<int> counter = new BBParameter<int>
	{
		useBlackboard = true
	};

	protected sealed override void OnExecute()
	{
		EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.DungeonConditionBattle, VarList.Get() < stage < id < count < counter.value);
		EndAction(success: true);
	}
}
