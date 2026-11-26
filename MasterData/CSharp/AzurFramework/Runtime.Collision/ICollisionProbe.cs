using Unity.Mathematics;

namespace Runtime.Collision;

public interface ICollisionProbe : ICollisionComponent
{
	bool Enabled => true;

	float4 GetProbe();
}
