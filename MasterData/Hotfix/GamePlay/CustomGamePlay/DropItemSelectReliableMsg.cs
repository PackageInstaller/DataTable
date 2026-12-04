using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class DropItemSelectReliableMsg : BaseReliableMsg
{
	public uint HandlingCollectorId;

	public uint DropItemEntityId;

	public List<int> PickUpParam = new List<int>();

	public override void OnReset()
	{
		HandlingCollectorId = 0u;
		DropItemEntityId = 0u;
		PickUpParam?.Clear();
	}
}
