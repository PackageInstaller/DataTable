namespace CustomGamePlay;

public struct VFXBaseSpawnDebugInfo
{
	public EVFXSpawnSource Source;

	public int HintID;

	public string GetDebugString()
	{
		return $"{Source.ToString()}|{HintID}";
	}
}
