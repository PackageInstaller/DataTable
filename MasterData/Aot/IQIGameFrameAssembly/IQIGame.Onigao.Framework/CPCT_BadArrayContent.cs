namespace IQIGame.Onigao.Framework;

public class CPCT_BadArrayContent : IReusableClass
{
	public int[] Arr = new int[3];

	public uint MaxStore => 8u;

	public void OnReset()
	{
	}
}
