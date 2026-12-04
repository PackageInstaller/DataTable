using CSnap.Core;

namespace CustomGamePlay;

public class StoreLevelRefreshS2CReliableMsg : BaseReliableMsg
{
	public int oldExp;

	public int curExp;

	public int curLv;

	public override void OnReset()
	{
		oldExp = 0;
		curExp = 0;
		curLv = 0;
	}
}
