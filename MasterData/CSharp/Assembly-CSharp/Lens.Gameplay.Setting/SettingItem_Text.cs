using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Setting;

public class SettingItem_Text : SettingItemOptionInt
{
	public override void ApplyCommon()
	{
		int num = value - 1;
		IReadOnlyList<string> readOnlyList = TDGameTable.GetData("option_language").stringListVal();
		string text = null;
		text = ((num < 0 || num >= readOnlyList.Count) ? "chs" : readOnlyList.get_Item(num));
		if (!(text == I18NManager.CurLanguageTag))
		{
			if (I18NConst.LanguageTag2Enum.TryGetValue(text, out var language))
			{
				PlayerPrefsUtility.SetInt(I18NConst.AudioLangPrefsKey_Region, (int)language);
				I18NManager.SetLanguage(language);
			}
			IReadOnlyList<string> readOnlyList2 = TDGameTable.GetData("option_language").stringListVal();
			string key = "chs";
			if (num < readOnlyList2.Count)
			{
				key = readOnlyList2.get_Item(num);
			}
			SettingConst.mailLanguage.TryGetValue(key, out var u);
			NetManager.SendMessage(CSProtoIDType.CSProtoSetLanguage, new CSUint32
			{
				u32 = (uint)u
			});
		}
	}

	public override void LoadSaveData(string uid)
	{
		base.LoadSaveData(uid);
	}
}
