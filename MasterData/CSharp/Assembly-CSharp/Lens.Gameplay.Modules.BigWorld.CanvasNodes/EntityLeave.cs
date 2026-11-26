using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/技能")]
[Description("")]
[Name("单位离场", 0)]
[Icon("Skill", false, "")]
public class EntityLeave : ActionTask
{
	public enum TargetType
	{
		Entity = 2
	}

	[Name("离场目标", 0)]
	public TargetType targetType = TargetType.Entity;

	[ShowIf("targetType", 1, true)]
	public BBParameter<Vector3> position;

	[ShowIf("targetType", 2, true)]
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<EntityWrap> target;

	protected override void OnExecute()
	{
		base.OnExecute();
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			EndAction(success: false);
			return;
		}
		aliveEntity.state.ChangeState(EFsmStateType.Leave);
		aliveEntity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
		aliveEntity.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
		aliveEntity.data.SetFluentBehaviorType(EFluentBehaviorType.None);
		if (DeviceGradeHelper.IsLowMemoryDevice())
		{
			aliveEntity.ClearAllAnimClip();
			UnpreloadComponent.UnloadEffect(aliveEntity.data.entityId);
			UnpreloadComponent.UnloadTimeline(aliveEntity.data.entityId);
		}
		HeroLeaveEventArgs arg = new HeroLeaveEventArgs
		{
			isLeaveStart = false,
			entityId = aliveEntity.data.entityId,
			entityType = aliveEntity.data.entityType
		};
		ExternalManager.DispatchEvent(EExternalEventType.HeroLeave, arg);
		SwitchHeroFinishArgs switchHeroFinishArgs = ClassManager.Get<SwitchHeroFinishArgs>();
		switchHeroFinishArgs.isInBattle = true;
		switchHeroFinishArgs.isEnter = false;
		aliveEntity.Transmit(ETransmitType.SwitchHeroFinish, switchHeroFinishArgs);
		switchHeroFinishArgs.Free();
		EndAction(success: true);
		HeroEntity obj = aliveEntity as HeroEntity;
		obj?.ClearInheritElement();
		obj?.data.SetIsInSwitch(value: false);
		AzurWorld.playerMgr.OnPlayerSwitchHeroFinish(aliveEntity.data.UUID);
	}
}
