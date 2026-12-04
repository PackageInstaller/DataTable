namespace IQIGame.Onigao.Framework;

public class CPCT_CycleSelf : IReusableClass
{
	public CPCT_CycleSelf Self;

	public uint MaxStore => 8u;

	public CPCT_CycleSelf()
	{
		Self = this;
	}

	public void OnReset()
	{
		Self = this;
	}
}
