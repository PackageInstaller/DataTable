using Azur.Gameplay.Log;

namespace Lens.Gameplay.Setting;

public abstract class SettingItemSliderInt : SettingItemValue<int>
{
	public override SettingValueType settingValueType => SettingValueType.SliderInt;

	protected override void ParseValue()
	{
		if (int.TryParse(saveStr, out var result))
		{
			value = result;
		}
		else
		{
			MJLog.LogError("SettingItemSliderInt ParseValue Failed{0}", saveStr);
		}
	}

	protected override void InternalSave()
	{
		saveStr = GameSettingUtil.InternNum(value);
	}

	protected override int ParseString(string v)
	{
		if (!int.TryParse(v, out var result))
		{
			MJLog.LogError("SettingItemSliderInt ParseString Failed {0}", v);
		}
		return result;
	}
}
