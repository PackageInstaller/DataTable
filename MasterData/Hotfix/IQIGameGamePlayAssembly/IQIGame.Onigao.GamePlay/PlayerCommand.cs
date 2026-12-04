using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public abstract class PlayerCommand : IReusableClass
{
	public abstract EPlayerCommandType type { get; }

	public uint MaxStore => 3u;

	public abstract void Execute(UnitView entity);

	public virtual void OnReset()
	{
	}

	public virtual void Free()
	{
		ClassPool.PutAutoType(this);
	}
}
