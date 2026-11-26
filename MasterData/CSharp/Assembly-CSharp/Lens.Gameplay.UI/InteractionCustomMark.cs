namespace Lens.Gameplay.UI;

public class InteractionCustomMark
{
	public int markId;

	public uint guid;

	public string icon;

	public string notes;

	public int type;

	public InteractionCustomMark()
	{
	}

	public InteractionCustomMark(int _markId, uint _guid, string _icon, string _notes, int _type)
	{
		markId = _markId;
		guid = _guid;
		icon = _icon;
		notes = _notes;
		type = _type;
	}
}
