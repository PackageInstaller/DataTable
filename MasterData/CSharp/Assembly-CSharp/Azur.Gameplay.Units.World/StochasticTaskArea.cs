using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Units.World;

public class StochasticTaskArea : WorldUnit
{
	public override string ClassName => "StochasticTaskArea";

	protected override void OnCreate(VarList varlist)
	{
		base.OnCreate(varlist);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.StochasticTaskClear, OnClearStochasticTask);
	}

	protected override void OnDispose(VarList varlist = null)
	{
		base.OnDispose(varlist);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.StochasticTaskClear, OnClearStochasticTask);
	}

	private void OnClearStochasticTask(ETaskEvent eTaskEvent, VarList args)
	{
		WorldEntity instance = GetInstance<WorldEntity>();
		if (instance != null)
		{
			AzurWorld.InteractMgr.TryRemoveWorldInteractComponent(instance.BindHandle);
			AzurWorld.InteractMgr.TryAddWorldInteractComponent(instance.BindHandle);
		}
	}
}
