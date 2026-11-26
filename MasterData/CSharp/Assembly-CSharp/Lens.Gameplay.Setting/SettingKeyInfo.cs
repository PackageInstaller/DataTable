namespace Lens.Gameplay.Setting;

public readonly struct SettingKeyInfo(string action, int index)
{
	public readonly string Action = action;

	public readonly int Index = index;
}
