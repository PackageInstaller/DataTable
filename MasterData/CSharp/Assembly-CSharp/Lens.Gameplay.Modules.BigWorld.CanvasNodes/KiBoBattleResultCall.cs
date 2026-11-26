using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("Kibo对战结果广播")]
[Name("Kibo对战结果广播", 0)]
public class KiBoBattleResultCall : ActionTask
{
	private EntityHandle _entity;

	public BBParameter<int> finishType;

	private EBattlerServerFinishType _finishType;

	protected override string info => "Kibo对战结果广播";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	public override void OnCreate(ITaskSystem ownerSystem)
	{
		base.OnCreate(ownerSystem);
	}

	protected override void OnExecute()
	{
		_finishType = (EBattlerServerFinishType)finishType.value;
		BattleResultCallArgs battleResultCallArgs = ClassManager.Get<BattleResultCallArgs>();
		battleResultCallArgs.battleFieldType = EBattleFieldType.PetFightBatle;
		battleResultCallArgs.finishType = _finishType;
		battleResultCallArgs.entityId = entity.entity.data.entityId;
		ExternalManager.DispatchEvent(EExternalEventType.BattleResultCall, battleResultCallArgs);
		EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.KiBoBattleResultCall, VarList.Get() < (int)_finishType);
		ClassManager.Free(battleResultCallArgs);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPrePageOpen, OnPageOpenOrClose);
	}

	private void OnPageOpenOrClose(EWorldEvent id, VarList args)
	{
		if (args.GetString(0) == "pagePetFinishDuel" || args.GetString(0) == "PageFailureKiboDuel")
		{
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPrePageOpen, OnPageOpenOrClose);
			EndAction();
		}
	}
}
