namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

public class TeaCup
{
	public enum State
	{
		Init,
		Burning,
		Finished
	}

	public enum TeaType
	{
		Lemon,
		Green,
		Flower,
		Oolong
	}

	public State m_state;

	public TeaType m_teaType;
}
