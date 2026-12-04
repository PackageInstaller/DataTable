using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class S2CBDSlotUnlockReliableMsg : BaseReliableMsg
{
	public int unlockIndex;

	public List<int> bdList = new List<int>();

	public override void OnReset()
	{
		unlockIndex = 0;
		bdList.Clear();
	}
}
