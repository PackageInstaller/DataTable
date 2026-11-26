using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

public abstract class BaseConditionTask : ConditionTask
{
	protected sealed override string OnInit()
	{
		base.OnInit();
		return OnInitialization();
	}

	protected sealed override void OnEnable()
	{
		OnReset();
		OnStart();
	}

	protected sealed override void OnDisable()
	{
		OnStop();
		OnReset();
	}

	protected sealed override bool OnCheck()
	{
		return OnCondition();
	}

	protected abstract bool OnCondition();

	protected virtual string OnInitialization()
	{
		return null;
	}

	protected virtual void OnStop()
	{
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnReset()
	{
	}
}
