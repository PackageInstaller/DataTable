using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("播放最终击杀特效")]
[Name("播放最终击杀特效", 0)]
public class FinalKillEffectPlay : ActionTask
{
	[BlackboardOnly]
	[Name("获取最后死亡的EntityId", 0)]
	public BBParameter<int> overEnttiyId;

	protected override string info => "播放最终击杀特效";

	public override void OnGraphStarted()
	{
		if (isUserEnabled)
		{
			ownerSystem.entity.GetEntity<BattleFieldEntity>().performance.CreateSpecialEffectsItem(EntityManager.ControllingEntity, EntityManager.GetEntity(overEnttiyId.value));
		}
	}

	public override void OnGraphStoped()
	{
		ownerSystem.entity.GetEntity<BattleFieldEntity>().performance.DestorySpecialEffectsItem();
	}

	protected override void OnExecute()
	{
		_ = overEnttiyId.value;
		if (EntityManager.GetEntity(overEnttiyId.value) == null || AzurWorld.StoryMgr.IsPlaying)
		{
			EndAction();
			return;
		}
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.FinalKillTimeLineOver, OnFinalKillEnd);
		OnFinalKill(overEnttiyId.value);
	}

	protected override void OnUpdate()
	{
		_ = overEnttiyId.value;
		if (EntityManager.GetEntity(overEnttiyId.value) == null)
		{
			EndAction();
		}
	}

	public void OnFinalKill(int entityId)
	{
		BattleFieldEntity battleFieldEntity = ownerSystem.entity.GetEntity<BattleFieldEntity>();
		if (!(EntityManager.ControllingEntity?.entity is AliveEntity aliveEntity) || aliveEntity.data.aliveState != EEntityAliveState.Alive)
		{
			EndAction();
			return;
		}
		if (!(EntityManager.GetEntity(entityId)?.entity is AliveEntity aliveEntity2))
		{
			EndAction();
			return;
		}
		if (!(aliveEntity2.data is MonsterData { HasCorpseTimeOverride: not false }))
		{
			aliveEntity2.data.SetCorpseTime(aliveEntity2.data.unitConfig.corpseTime);
		}
		aliveEntity2.data.SetFinalKilled(finalKill: true);
		BattleManager.SetFinalKilled(finalKilled: true);
		bool flag = battleFieldEntity.performance.PlayFullScreenSpecialEffects(EntityManager.GetEntity(overEnttiyId.value));
		if (!CameraManager.IsBattleCamera(CameraManager.GetTactics().cameraType) || !flag)
		{
			EndAction();
			return;
		}
		NewCameraTacticsBase tactics = CameraManager.GetTactics();
		tactics?.AddOrGetCameraComponent<CameraShakeComponent>(tactics.cineMachineCamera).StopShake();
		MediaPackUtility.CustomMediaPackPlay(EntityManager.ControllingEntity, EMediaPackBattleEvent.FinalKill);
	}

	private void OnFinalKillEnd(EBattleEvents id, VarList args)
	{
		EndAction();
	}

	protected override void OnStop()
	{
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.FinalKillTimeLineOver, OnFinalKillEnd);
	}
}
