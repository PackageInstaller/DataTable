namespace Lens.Gameplay.Home;

public struct HomeBlockEditor
{
	public uint BuildSelectGuid { get; set; }

	public int BlockId { get; set; }

	public void OnExitEditor()
	{
		BuildSelectGuid = 0u;
		BlockId = 0;
	}
}
