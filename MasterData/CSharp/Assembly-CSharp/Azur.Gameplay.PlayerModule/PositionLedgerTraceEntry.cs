namespace Azur.Gameplay.PlayerModule;

internal struct PositionLedgerTraceEntry
{
	internal EPositionLedgerTraceOperation operation;

	internal EPosLedgerSource source;

	internal EPosLedgerSource mask;

	internal EPosLedgerUsage usage;

	internal bool hit;

	internal PositionSnapshot snapshot;

	internal int frame;

	internal float timestamp;

	internal string callerInfo;
}
