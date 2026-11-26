using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class QueryAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		string[] array = Data.overrideParam.Split(',');
		if (array.Length != 0)
		{
			TDWords data = TDWordsTable.GetData(array[0]);
			if (data != null)
			{
				Data.SetLangString(data.words);
			}
		}
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u)
		{
			WorldEntity worldEntity = Host.GetWorldEntity();
			if (worldEntity != null)
			{
				ProcessUtil.InteractQuery(worldEntity, Data.overrideParam);
			}
		}
	}
}
