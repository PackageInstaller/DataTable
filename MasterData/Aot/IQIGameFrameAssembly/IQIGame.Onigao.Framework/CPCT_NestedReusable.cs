namespace IQIGame.Onigao.Framework;

public class CPCT_NestedReusable : IReusableClass
{
	public int Value;

	public uint MaxStore => 8u;

	public void OnReset()
	{
		Value = 0;
	}
}
