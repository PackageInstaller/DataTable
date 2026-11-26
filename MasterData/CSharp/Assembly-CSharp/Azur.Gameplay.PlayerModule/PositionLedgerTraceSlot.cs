using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

internal struct PositionLedgerTraceSlot
{
	internal EPosLedgerSource source { get; }

	internal Vector3 position { get; }

	internal Quaternion rotation { get; }

	internal bool isValid { get; }

	internal int frame { get; }

	internal float timestamp { get; }

	internal PositionLedgerTraceSlot(EPosLedgerSource source, Vector3 position, Quaternion rotation, bool isValid, int frame, float timestamp)
	{
		this.source = source;
		this.position = position;
		this.rotation = rotation;
		this.isValid = isValid;
		this.frame = frame;
		this.timestamp = timestamp;
	}
}
