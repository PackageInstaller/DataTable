namespace IQIGame.Onigao.Framework;

public class CPCT_BaseClass : IReusableClass
{
	public int Base;

	public uint MaxStore => 8u;

	public virtual void OnReset()
	{
	}
}
