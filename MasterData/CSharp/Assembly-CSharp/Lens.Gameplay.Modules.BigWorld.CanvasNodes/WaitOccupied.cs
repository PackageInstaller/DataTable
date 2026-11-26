using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("等待占领")]
[Name("等待占领", 0)]
public class WaitOccupied : WaitTriggerBase
{
	[Name("占领的阵营类型", 0)]
	public ECampType campType;

	protected override void OnRegister()
	{
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.KiBoDuelAreaOccupied, OnAreaOccupied);
	}

	protected override void OnUnregister()
	{
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.KiBoDuelAreaOccupied, OnAreaOccupied);
	}

	private void OnAreaOccupied(EBattleEvents id, VarList args)
	{
		if (campType == (ECampType)args.GetInt(0))
		{
			Trigger();
		}
	}
}
