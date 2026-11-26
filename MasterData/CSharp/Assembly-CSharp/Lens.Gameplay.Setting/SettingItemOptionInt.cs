using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Setting;

public abstract class SettingItemOptionInt : SettingItemValue<int>
{
	public override SettingValueType settingValueType => SettingValueType.OptionInt;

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

	public virtual List<SettingUIOption> GetOptions()
	{
		return GetOptions(Config);
	}

	public static List<SettingUIOption> GetOptions(TDOptionData Config)
	{
		List<SettingUIOption> list = new List<SettingUIOption>();
		List<LangString> optionPara6ByPlatform = TDOptionDataTable.GetOptionPara6ByPlatform(Config);
		for (int i = 0; i < optionPara6ByPlatform.Count; i++)
		{
			list.Add(new SettingUIOption
			{
				index = i + 1,
				name = optionPara6ByPlatform.get_Item(i).value,
				lang = optionPara6ByPlatform.get_Item(i)
			});
		}
		return list;
	}
}
