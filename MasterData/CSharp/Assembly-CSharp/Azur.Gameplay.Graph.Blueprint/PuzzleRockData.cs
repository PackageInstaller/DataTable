using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

public class PuzzleRockData
{
	public int playableId;

	public int entityId;

	public int triggerOnce;

	public string tag;

	public Vector3 originPos;

	public Vector3 dowmPos;

	public PuzzleRockType rockType;

	public int transmitBindPlayableId = -1;

	public HashSet<int> neighborEntityIds = new HashSet<int>();

	public void Reset()
	{
		playableId = 0;
		entityId = 0;
		triggerOnce = 0;
		tag = "";
		transmitBindPlayableId = -1;
		neighborEntityIds?.Clear();
	}

	public bool IsActiveRock()
	{
		if (IsCommonRock() || IsEntryRock())
		{
			return triggerOnce == 1;
		}
		if (IsDoubleRock())
		{
			return triggerOnce == 2;
		}
		return false;
	}

	public bool IsNeighborRock(int entityId)
	{
		if (neighborEntityIds != null)
		{
			return neighborEntityIds.Contains(entityId);
		}
		return false;
	}

	public bool IsEntryRock()
	{
		return rockType == PuzzleRockType.EntryActive;
	}

	public bool IsTransmitRock()
	{
		return rockType == PuzzleRockType.TransmitActive;
	}

	public bool IsDoubleRock()
	{
		return rockType == PuzzleRockType.DoubleActive;
	}

	public bool IsCommonRock()
	{
		return rockType == PuzzleRockType.CommonActive;
	}

	public bool HasTransmitBind()
	{
		return transmitBindPlayableId >= 0;
	}
}
