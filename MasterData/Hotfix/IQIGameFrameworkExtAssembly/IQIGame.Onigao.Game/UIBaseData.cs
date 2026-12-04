using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public abstract class UIBaseData : IReusableClass
{
	public virtual uint MaxStore => 2u;

	public void OnReset()
	{
		OnPoolReset();
	}

	public abstract void OnPoolReset();
}
