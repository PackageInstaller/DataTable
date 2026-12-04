using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class InstantFireManagerSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	public InstantFireManagerSystem(IMatcher matcher)
		: base(matcher)
	{
	}

	public InstantFireManagerSystem()
		: base((IMatcher)null)
	{
	}

	public void Initialize()
	{
		InstantFireBehaviorLibrary.InitInstantFireBehaviorLibrary();
	}

	public override void Execute()
	{
	}
}
