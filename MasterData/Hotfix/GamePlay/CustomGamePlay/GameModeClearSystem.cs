using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class GameModeClearSystem : ReactiveSystemBase<Game>, IInitializeSystem, ISystem
{
	public void Initialize()
	{
		OnSubInitialize();
	}

	protected virtual void OnSubInitialize()
	{
	}

	protected override void OnCreate()
	{
		OnSubCreate();
	}

	protected virtual void OnSubCreate()
	{
		IAllOfMatcher matcher = Matcher.AllOfTags(11);
		monitors += GetContext<Singleton>().GetGroup(matcher).OnAdded(Process);
	}

	protected void Process(List<Entity> entities)
	{
		World world = GetWorld();
		OnSubProcess(world);
	}

	protected virtual void OnSubProcess(World world)
	{
	}
}
