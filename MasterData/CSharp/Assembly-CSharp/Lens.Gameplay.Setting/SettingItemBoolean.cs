using Azur.Gameplay.Log;

namespace Lens.Gameplay.Setting;

public abstract class SettingItemBoolean : SettingItemValue<bool>
{
	public override SettingValueType settingValueType => SettingValueType.Boolean;

	protected override void ParseValue()
	{
		if (bool.TryParse(saveStr, out var result))
		{
			value = result;
		}
		else
		{
			MJLog.LogError("SettingItemBoolean ParseValue Failed{0},saveStr");
		}
	}

	protected override void InternalSave()
	{
		string text = ((!value) ? string.Intern("false") : string.Intern("true"));
		saveStr = text;
	}

	protected override bool ParseString(string v)
	{
		if (!bool.TryParse(v, out var result))
		{
			MJLog.LogError("SettingItemBoolean ParseString Failed {0}", v);
		}
		return result;
	}

	public override bool GetDefaultValue()
	{
		return Config.defaultPara == "2";
	}

	public override void SetValueByPage(bool v)
	{
		base.SetValueByPage(v);
	}
}
