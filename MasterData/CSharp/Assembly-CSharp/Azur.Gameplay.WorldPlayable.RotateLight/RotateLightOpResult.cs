namespace Azur.Gameplay.WorldPlayable.RotateLight;

public struct RotateLightOpResult
{
	public int entityId;

	public int ballId;

	public int baseId;

	public int pointId;

	public int newResultIndex;

	public bool hasNewResult => newResultIndex >= 0;
}
