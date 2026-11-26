using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("生成敌方Player")]
[Name("生成敌方Player", 0)]
public class KiBoEnemyPlayerCreate : ActionTask
{
	public BBParameter<object> enemyPlayer;

	protected override string info => "生成敌方Player";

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
		PlayerData playerData = ClassManager.Get<PlayerData>();
		playerData.SetEntityType(EEntityType.Player);
		playerData.SetEntityId(EntityManager.GenerateRandomEntityId());
		playerData.SetPlayerNetworkState(EPlayerNetworkState.LocalControlled);
		EntityManager.CreatePlayer(playerData, (EntityHandle playerEntityHandle) =>
		{
			PlayerEntity playerEntity = playerEntityHandle.GetEntity<PlayerEntity>();
			playerEntity.AddSystem(ClassManager.Get<AIUpdateSystem>());
			playerEntity.RemoveSystem<PlayerInputSystem>();
			enemyPlayer.value = playerEntityHandle;
			(entity.entity as KiBoFieldEntity).data.redPlayer = playerEntityHandle;
			playerEntity.data.SetPlayerCamp(KiboDuelDefine.EnemyCamp);
			playerEntity.RefreshShellNameWithCampType();
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.KiBoBattleInitPlayerTower);
			EndAction();
		});
	}

	protected override void OnStop()
	{
	}
}
