namespace Lens.Gameplay.UI;

public struct SocialRouletteWheelData(uint _id, uint _index)
{
	public uint id = _id;

	public uint index = _index;

	public void UpdateId(uint _id)
	{
		id = _id;
	}
}
