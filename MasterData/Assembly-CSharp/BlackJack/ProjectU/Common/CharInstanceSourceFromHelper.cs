namespace BlackJack.ProjectU.Common;

public static class CharInstanceSourceFromHelper
{
	private static int _0024kFb(CharInstanceSourceFrom _1)
	{
		if (_1 == CharInstanceSourceFrom.SourceFrom_PVPPlusBox || _1 == CharInstanceSourceFrom.SourceFrom_PVPPlusPublic || _1 == CharInstanceSourceFrom.SourceFrom_PVPOldWorldBox)
		{
			return 0;
		}
		return (int)_1;
	}

	public static bool _0024KFb(this CharInstanceSourceFrom _1, CharInstanceSourceFrom _1)
	{
		return _0024kFb(_1) == _0024kFb(_1);
	}
}
