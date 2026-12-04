using CSnap.Math;

namespace CustomGamePlay;

public interface ISocketActor
{
	bool TryGetSocketPosition(string socketName, out float3 position, bool debugError = true);

	bool TryGetSocketRotation(string socketName, out quaternion rot);

	void RegisterLockSocket(string socketName, string socketNameB);
}
