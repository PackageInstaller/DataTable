namespace Lens.Framework.Managers;

public interface IKcpBatchFlushSink
{
	void OnBatchFlush(KcpBatchStateMachine state, KcpBatchFlushReason reason, int packetCount, int payloadBytes, long flushTicks, long[] arrivalTicks, int[] packetLengths);
}
