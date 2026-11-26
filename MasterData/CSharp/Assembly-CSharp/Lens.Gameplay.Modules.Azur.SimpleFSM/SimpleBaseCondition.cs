using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur.SimpleFSM;

public abstract class SimpleBaseCondition : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
	}

	public virtual bool Check(SimpleBlackBoard blackBoard)
	{
		return true;
	}
}
