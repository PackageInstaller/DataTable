namespace BlackJack.ProjectU.UI;

public interface IToggleHandler
{
	UIToggleGroup toggleGroup { get; set; }

	void SetToggle(bool p1, bool p2);
}
