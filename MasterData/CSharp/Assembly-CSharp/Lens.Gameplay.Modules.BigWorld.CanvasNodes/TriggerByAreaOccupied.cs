using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("监听召唤区域被占领事件", 0)]
[Category("Battle/KiBoPVE/Condition")]
public class TriggerByAreaOccupied : ConditionTask
{
	private bool isSuccess;

	[Name("占领的阵营类型", 0)]
	public ECampType campType;

	protected override void OnEnable()
	{
		base.OnEnable();
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.KiBoDuelAreaOccupied, OnAreaOccupied);
	}

	private void OnAreaOccupied(EBattleEvents id, VarList args)
	{
		isSuccess = campType == (ECampType)args.GetInt(0);
	}

	protected override bool OnCheck()
	{
		return isSuccess;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.KiBoDuelAreaOccupied, OnAreaOccupied);
	}
}
