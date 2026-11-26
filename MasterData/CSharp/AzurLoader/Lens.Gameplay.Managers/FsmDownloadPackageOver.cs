using Lens.Framework;

namespace Lens.Gameplay.Managers;

internal class FsmDownloadPackageOver : IStateNode
{
	protected StateMachine _machine;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		ProxyToNext();
	}

	void IStateNode.OnUpdate()
	{
	}

	void IStateNode.OnExit()
	{
	}

	protected virtual void ProxyToNext()
	{
		_machine.ChangeState<FsmImportFiles>();
	}
}
