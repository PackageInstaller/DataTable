namespace Lens.Gameplay.Modules.BigWorld.Simulators;

public struct SimulatorDataEntry
{
	public int id;

	public string name;

	public string EntryStr;

	public bool IsValid => id >= 0;

	public SimulatorDataEntry(int id, string name)
	{
		this.id = id;
		this.name = name;
		EntryStr = (string.IsNullOrEmpty(name) ? id.ToString() : $"{id}-{name}");
	}
}
