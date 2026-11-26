using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.KiBoVersus.Ai;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("Kibo退出战斗")]
[Name("Kibo退出战斗", 0)]
public class KiBoExitBattle : ActionTask
{
	private EntityHandle _entity;

	protected override string info => "Kibo退出战斗";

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
		_entity = entity;
		KiBoFieldEntity kiBoFieldEntity = _entity.GetEntity<KiBoFieldEntity>();
		kiBoFieldEntity.data.bluePlayer.entity.RemoveSystem<KiBoPlayerSkillEffectSystem>();
		kiBoFieldEntity.OnExitBattle();
		if (AzurWorld.proxyCenter.curProxy.proxyType != EWorldType.NestCoop)
		{
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.KiBoBattleExit);
		}
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
		{
			KiboVersusAIUtility.IsPausePlayerAi(pause: true);
		}
		EndAction();
	}
}
