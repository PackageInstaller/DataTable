using Lens.Framework;

namespace Gameplay.World.MonoUpdateHostManager.MonoUpdateHosts;

public abstract class MonoUpdateDelegateDataBase<TComp> : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract void OnReset();

	public abstract void InitData(TComp comp);
}
