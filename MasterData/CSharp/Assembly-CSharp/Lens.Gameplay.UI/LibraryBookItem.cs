namespace Lens.Gameplay.UI;

public class LibraryBookItem
{
	private uint m_itemId;

	private uint m_bookState;

	public uint ItemId
	{
		get
		{
			return m_itemId;
		}
		set
		{
			m_itemId = value;
		}
	}

	public uint BookState
	{
		get
		{
			return m_bookState;
		}
		set
		{
			m_bookState = value;
		}
	}
}
