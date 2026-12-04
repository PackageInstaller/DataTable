using System;

namespace CustomGamePlay;

[Serializable]
[Flags]
public enum EWaypointType
{
	None = 0,
	Open = 1,
	Cover = 2,
	Overlook = 4
}
