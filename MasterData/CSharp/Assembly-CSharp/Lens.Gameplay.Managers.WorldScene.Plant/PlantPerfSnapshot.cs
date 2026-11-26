namespace Lens.Gameplay.Managers.WorldScene.Plant;

public struct PlantPerfSnapshot
{
	public bool monitorEnabled;

	public int groupCount;

	public int totalInput;

	public uint totalVisible;

	public long totalFaces;

	public int totalCells;

	public string ToJson()
	{
		return string.Format("{{\"enabled\":{0},\"groupCount\":{1},\"totalInput\":{2},\"totalVisible\":{3},\"totalFaces\":{4},\"totalCells\":{5}}}", monitorEnabled ? "true" : "false", groupCount, totalInput, totalVisible, totalFaces, totalCells);
	}
}
