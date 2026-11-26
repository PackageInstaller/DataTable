namespace Lens.Gameplay.Modules.BigWorld.Simulators;

public struct SimulatorMapIdInfo
{
	public int id;

	public string name;

	public override string ToString()
	{
		if (string.IsNullOrEmpty(name))
		{
			return id.ToString();
		}
		return $"{id}-{name}";
	}
}
