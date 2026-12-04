using System.Collections.Generic;
using CSnap.Math;

namespace CustomGamePlay;

public class PayloadOwnedChangeData
{
	public float time;

	public HashSet<uint> InBoundaryPlayer = new HashSet<uint>();

	public int InBoundaryRealPlayerNum;

	public uint BeforeOwnedTeam;

	public uint AfterOwnedTeam;

	public int MoveDis;

	public float3 BotPos;

	public int InOverTime;
}
