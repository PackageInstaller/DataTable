using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class PlayerSmartAimSystem : ExecuteSystemBase<Game>, IMonoUpdateSystem, ISystem, IInitializeSystem
{
	public PlayerSmartAimSystem(IMatcher matcher)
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
