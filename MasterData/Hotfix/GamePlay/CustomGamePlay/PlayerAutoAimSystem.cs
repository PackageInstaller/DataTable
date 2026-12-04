using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class PlayerAutoAimSystem : ExecuteSystemBase<Game>, IMonoUpdateSystem, ISystem, IInitializeSystem
{
	public PlayerAutoAimSystem(IMatcher matcher)
		: base(matcher)
	{
	}

	public virtual void Initialize()
	{
	}

	public virtual void MonoUpdate(float deltaTime)
	{
	}
}
