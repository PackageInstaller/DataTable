using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum TrackTargetExecutionEnvironment
{
	LocalClient = 1,
	RemoteClient = 2,
	AllClient = LocalClient | RemoteClient,
	AIBanned = 5
}
