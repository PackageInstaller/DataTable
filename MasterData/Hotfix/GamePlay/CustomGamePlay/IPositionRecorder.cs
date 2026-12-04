using CSnap.Math;

namespace CustomGamePlay;

public interface IPositionRecorder
{
	FRecordPositionOffset[] PastPositionOffset { get; }

	void InitPositionRecorder(float recordLength = 2f, float recordTick = 0.1f);

	float3 GetPastPosition(int pastDelta);
}
