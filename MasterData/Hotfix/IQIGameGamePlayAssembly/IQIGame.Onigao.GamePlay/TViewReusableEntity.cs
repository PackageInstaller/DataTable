using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public abstract class TViewReusableEntity : TViewEntity, IReusableClass
{
	public abstract uint MaxStore { get; }

	public abstract void OnPoolReset();

	public virtual void OnReset()
	{
		DispatchDisposeEvent();
		DisposeComponents();
		OnPoolReset();
	}

	public virtual void Free()
	{
		ClassPool.PutAutoType(this);
	}

	protected override void OnDispose()
	{
	}
}
