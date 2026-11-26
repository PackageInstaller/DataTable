namespace Lens.Framework.Managers;

public enum KcpBatchFlushReason
{
	KcpBoundary,
	Capacity,
	Oversized,
	ConvSwitch,
	Disconnect
}
