namespace Lens.Gameplay.UI;

public struct NetCheckEntry
{
	private string name;

	private ENetCheckState state;

	private ENetCheckEntry entry;

	public string Name => name;

	public ENetCheckState State
	{
		get
		{
			return state;
		}
		set
		{
			state = value;
		}
	}

	public ENetCheckEntry Entry
	{
		get
		{
			return entry;
		}
		set
		{
			entry = value;
		}
	}

	public NetCheckEntry(string name, ENetCheckState state, ENetCheckEntry entry)
	{
		this.name = name;
		this.state = state;
		this.entry = entry;
	}

	public void Reset()
	{
		name = string.Empty;
		state = ENetCheckState.None;
	}
}
