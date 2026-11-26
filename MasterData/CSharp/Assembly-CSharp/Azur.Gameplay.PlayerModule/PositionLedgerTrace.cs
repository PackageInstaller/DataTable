using System.Runtime.CompilerServices;

namespace Azur.Gameplay.PlayerModule;

internal static class PositionLedgerTrace
{
	internal static int Count => 0;

	internal static int StoreCount => 0;

	internal static PositionLedgerTraceEntry GetEntry(int index)
	{
		return default;
	}

	internal static PositionLedgerTraceSlot GetStoreSlot(int index)
	{
		return default;
	}

	internal static bool TryGetStoreSlot(EPosLedgerSource source, out PositionLedgerTraceSlot slot)
	{
		slot = default;
		return false;
	}

	internal static void RecordSet(EPosLedgerSource source, PositionSnapshot snapshot)
	{
	}

	internal static void RecordInvalidate(EPosLedgerSource mask)
	{
	}

	internal static void RecordTryGet(EPosLedgerSource mask, EPosLedgerUsage usage, bool hit, PositionSnapshot snapshot, [CallerMemberName] string callerMemberName = "", [CallerFilePath] string callerFilePath = "", [CallerLineNumber] int callerLineNumber = 0)
	{
	}
}
