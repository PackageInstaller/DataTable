using System.Collections.Generic;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.I18NManager;

namespace Lens.Gameplay.Setting;

public class SettingItem_Language : SettingItemOptionInt
{
	public override void ApplyCommon()
	{
		SettingConst.audioLanguage.TryGetValue(value, out var audioLanguage);
		if (!string.IsNullOrEmpty(audioLanguage))
		{
			I18NManager.SetAudioLanguage(audioLanguage);
		}
	}

	public override int GetDefaultValue()
	{
		foreach (KeyValuePair<int, string> item in SettingConst.audioLanguage)
		{
			if (item.Value == AppConfigManager.Language)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public override void LoadSaveData(string uid)
	{
		int curLangIndex = GetCurLangIndex();
		value = curLangIndex;
		InternalSave();
	}

	public override void SaveToLocal()
	{
	}

	private int GetCurLangIndex()
	{
		foreach (KeyValuePair<int, string> item in SettingConst.audioLanguage)
		{
			if (item.Value == Define.audio_language)
			{
				return item.Key;
			}
		}
		return 1;
	}

	public override List<SettingUIOption> GetOptions()
	{
		List<SettingUIOption> options = base.GetOptions();
		for (int num = options.Count - 1; num >= 0; num--)
		{
			if (string.IsNullOrEmpty(options.get_Item(num).name))
			{
				options.RemoveAt(num);
			}
		}
		return options;
	}
}
