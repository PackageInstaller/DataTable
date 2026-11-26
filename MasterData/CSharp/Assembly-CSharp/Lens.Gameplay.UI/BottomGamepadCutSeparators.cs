namespace Lens.Gameplay.UI;

public static class BottomGamepadCutSeparators
{
	public static string ToChar(EBottomGamepadCutSeparator s)
	{
		if (s != EBottomGamepadCutSeparator.Plus)
		{
			return "/";
		}
		return "+";
	}
}
