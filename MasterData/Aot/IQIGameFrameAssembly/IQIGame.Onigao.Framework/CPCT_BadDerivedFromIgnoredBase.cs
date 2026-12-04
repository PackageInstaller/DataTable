namespace IQIGame.Onigao.Framework;

public class CPCT_BadDerivedFromIgnoredBase : CPCT_IgnoredBase
{
	public int DerivedValue;

	public override void OnReset()
	{
		base.OnReset();
	}
}
