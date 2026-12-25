namespace BlackJack.ProjectU.Common;

public static class CharInstanceSourceFromHelper
{
	private static int _0024Rgb(CharInstanceSourceFrom p1)
	{
		if (p1 == CharInstanceSourceFrom.SourceFrom_PVPPlusBox || p1 == CharInstanceSourceFrom.SourceFrom_PVPPlusPublic || p1 == CharInstanceSourceFrom.SourceFrom_PVPOldWorldBox)
		{
			return 0;
		}
		return (int)p1;
	}

	public static bool _0024sgb(this CharInstanceSourceFrom p1, CharInstanceSourceFrom p2)
	{
		return _0024Rgb(p1) == _0024Rgb(p2);
	}
}
