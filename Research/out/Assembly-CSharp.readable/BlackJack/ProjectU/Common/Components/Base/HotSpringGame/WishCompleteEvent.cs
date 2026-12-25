namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

public class WishCompleteEvent : Event
{
	public int m_charId;

	public HotSpringActor.WishData m_wishData;

	public bool m_isCombo;

	public int m_getScore;
}
