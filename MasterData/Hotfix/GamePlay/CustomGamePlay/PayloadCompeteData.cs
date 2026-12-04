using System.Collections.Generic;
using CSnap.Math;

namespace CustomGamePlay;

public class PayloadCompeteData
{
	public float StartTimeFromOpen = -1f;

	public float EndTimeFromOpen = -1f;

	public List<uint> StartInBoundaryPlayer = new List<uint>();

	public List<uint> EndInBoundaryPlayer = new List<uint>();

	public int StartRealPlayerNum;

	public int EndRealPlayerNum;

	public float3 BotPos;

	public int MoveDisCM;

	public uint StartOwnerTeam;

	public uint EndOwnerTeam;

	public int StartInOverTime;

	public int EndInOverTime;

	public HashSet<uint> EverEnterBoundaryPlayer = new HashSet<uint>();

	public HashSet<uint> EverEnterBoundaryRealPlayer = new HashSet<uint>();

	public int TotalEnterCount;

	public int TotalEnterCountRealPlayer;

	public HashSet<uint> EverDeadInBoundaryPlayer = new HashSet<uint>();

	public HashSet<uint> EverDeadInBoundaryRealPlayer = new HashSet<uint>();

	public int TotalDeadInBoundaryCount;

	public int TotalDeadInBoundaryCountRealPlayer;
}
