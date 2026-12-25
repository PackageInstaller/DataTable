namespace BlackJack.ProjectU.Common.Components.Base;

public class LBShowOperationalActivityBase : LBOperationalActivityBase, ILBShowOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly ShowOperationalActivityInfo _0024cob;

	public LBShowOperationalActivityBase(ShowOperationalActivityInfo p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		_0024cob = p1;
	}
}
