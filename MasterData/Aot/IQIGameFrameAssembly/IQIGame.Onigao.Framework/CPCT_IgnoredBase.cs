namespace IQIGame.Onigao.Framework;

[ClassPoolCheckIgnore]
public class CPCT_IgnoredBase : IReusableClass
{
	public int BaseValue;

	public uint MaxStore => 8u;

	public virtual void OnReset()
	{
	}
}
