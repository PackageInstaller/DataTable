using CSnap.Math;

namespace CustomGamePlay;

public interface IPredict
{
	void ApplyPosition(float3 position);

	void AppendPosition(float3 position, float3 velocity);
}
