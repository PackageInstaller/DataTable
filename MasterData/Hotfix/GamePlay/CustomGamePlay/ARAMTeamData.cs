using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public struct ARAMTeamData
{
	public int TotalTurretCount = 0;

	public int KillTurretCount = 0;

	public bool HasBeDestoyMainBase = false;

	public Dictionary<uint, int> TurretEntityDic = new Dictionary<uint, int>();

	[DontSerialize]
	public List<int> BeKilledTurrentRecord = new List<int>();

	[DontSerialize]
	public Dictionary<int, uint> HasKillDragonRecord = new Dictionary<int, uint>();

	public ARAMTeamData()
	{
	}
}
