using Azur.Gameplay.Dungeon;
using Azur.Gameplay.Dungeon.MultipleComponent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class MultipleDungeonVoteSkipAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) > 1u)
		{
			return;
		}
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			return;
		}
		IMultipleDungeonPlayingManager dungeonPlayingManager = AzurWorld.MultipleDungeonMgr.GetDungeonPlayingManager();
		if (dungeonPlayingManager != null)
		{
			IMultipleDungeonPlaying multipleDungeonPlaying = dungeonPlayingManager.GetMultipleDungeonPlaying();
			if (multipleDungeonPlaying != null && multipleDungeonPlaying.GetDungeonComponent(EDungeonComponentType.MultipleVoteSkip) is MultipleVoteSkipStepComponent multipleVoteSkipStepComponent)
			{
				multipleVoteSkipStepComponent.Vote2SkipStep(worldEntity.worldData.worldMapId);
			}
		}
	}
}
