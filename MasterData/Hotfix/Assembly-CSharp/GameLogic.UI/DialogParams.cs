namespace GameLogic.UI;

public struct DialogParams(string portrait, bool isEnemy, string voice, string dialog, int width, int height, int x, int y, bool arrow, bool pin, bool reverse, PinDirection dir, UIAnchorPosition anchor)
{
	public string portrait = portrait;

	public bool isEnemy = isEnemy;

	public string voice = voice;

	public string dialog = dialog;

	public int width = width;

	public int height = height;

	public int x = x;

	public int y = y;

	public bool arrow = arrow;

	public bool pin = pin;

	public bool reverse = reverse;

	public PinDirection dir = dir;

	public UIAnchorPosition anchor = anchor;
}
