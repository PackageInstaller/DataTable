using System.Collections.Generic;

namespace Azur.Gameplay.Task;

internal sealed class TraceWaypointClientState
{
	public int nodeId;

	public int currentWaypointId;

	public int pendingSyncWaypointId;

	public bool stopTraceOnSyncError;

	public readonly Dictionary<int, uint> showAreaUids = new Dictionary<int, uint>();

	public readonly HashSet<int> showAreaWaypointIds = new HashSet<int>();

	public readonly HashSet<int> suppressedWaypointIds = new HashSet<int>();

	public readonly List<TaskWaypointData> waypoints = new List<TaskWaypointData>();

	public int syncSessionVersion;

	public void Reset(int newNodeId)
	{
		syncSessionVersion++;
		nodeId = newNodeId;
		currentWaypointId = 0;
		pendingSyncWaypointId = 0;
		stopTraceOnSyncError = false;
		showAreaUids.Clear();
		showAreaWaypointIds.Clear();
		suppressedWaypointIds.Clear();
		waypoints.Clear();
	}
}
