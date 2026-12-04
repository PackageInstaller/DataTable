using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class SetBDReliableMsg : BaseReliableMsg
{
	public uint playerEntityId;

	public uint roleEntityId;

	public int currentDragItemId;

	public List<int> BDGrooveList = new List<int>();

	public List<int> BDWarehouseList = new List<int>();

	public override void OnReset()
	{
		roleEntityId = 0u;
		playerEntityId = 0u;
		currentDragItemId = 0;
		BDGrooveList.Clear();
		BDWarehouseList.Clear();
	}
}
