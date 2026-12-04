namespace IQIGame.Onigao.Framework;

public class CPCT_BadNested : IReusableClass
{
	public CPCT_NestedReusable Inner = new CPCT_NestedReusable();

	public uint MaxStore => 8u;

	public void OnReset()
	{
	}
}
