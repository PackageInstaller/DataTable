using System;

namespace CSnap.Server;

[Serializable]
public enum EPatrolPhase
{
	None,
	MoveToSpline,
	PatrolSpline
}
