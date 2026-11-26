using Azur.Gameplay.Flows;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class DirectSendMessageAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		TDWords data = TDWordsTable.GetData(Data.overrideParam.Split(',')[0]);
		if (!string.IsNullOrEmpty(data.title))
		{
			Data.SetLangString(data.words);
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (GameFlow.inLoading)
		{
			return false;
		}
		if (Data == null || Host == null)
		{
			return false;
		}
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null || worldEntity.worldData == null)
		{
			return false;
		}
		int worldMapId = worldEntity.worldData.worldMapId;
		if (worldMapId > 0 && AzurWorld.service.map.IsObjectComplete(worldMapId))
		{
			return false;
		}
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (!GameFlow.inLoading && (uint)(reason - 1) <= 1u)
		{
			WorldEntity worldEntity = Host.GetWorldEntity();
			if (worldEntity != null && worldEntity.worldData.worldMapId > 0)
			{
				AzurWorld.service.map.TryInteractObject(worldEntity.worldData.worldMapId);
			}
		}
	}
}
