namespace Lens.Gameplay.Setting;

public abstract class SettingItemString : SettingItemValue<string>
{
	public override SettingValueType settingValueType => SettingValueType.String;

	protected override void ParseValue()
	{
		value = saveStr;
	}

	protected override void InternalSave()
	{
		saveStr = value;
	}

	protected override string ParseString(string v)
	{
		return v;
	}
}
