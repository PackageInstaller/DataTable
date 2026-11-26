using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class GuideTriggerAction : WorldInteractActionBase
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
		WorldInteractData data = Data;
		if ((uint)(reason - 1) > 1u)
		{
			_ = 3;
			return;
		}
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			List<int> list = AzurCollectionPool<List<int>, int>.Get();
			data.overrideParam.ToListInt(list);
			if (list.Count < 3)
			{
				AzurCollectionPool<List<int>, int>.Release(list);
				return;
			}
			worldEntity = EntityManager.GetEntity(list.get_Item(2))?.GetEntity<WorldEntity>();
			AzurCollectionPool<List<int>, int>.Release(list);
		}
		if (worldEntity != null)
		{
			int spawnerId = worldEntity.worldData.spawnerId;
			TriggerGuideParamEventArgs e = ClassManager.Get<TriggerGuideParamEventArgs>();
			e.guideParams.Add(new GuideParam
			{
				type = 1002,
				param = spawnerId.ToString()
			});
			ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
			ClassManager.Free(e);
		}
	}
}
