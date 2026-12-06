using System.Collections.Generic;
using UnityEngine;

public class CardVoiceManger
{
	public static Dictionary<string, string> GetVoiceDetailBySkinId(int voiceId, int cardid, string target = null)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.set_Item("voice", string.Empty);
		dictionary.set_Item("voice_desc", string.Empty);
		Dictionary<string, string> dictionary2 = dictionary;
		if (!LogicCache.DicCardVoiceConfig.TryGetValue(cardid + string.Empty, out var value))
		{
			Debug.LogError("t_card_voice 表里没有卡牌,cardId:" + cardid);
			return dictionary2;
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = value.get_Item(voiceId - 1);
		CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(cardid);
		string key = "voice_" + cardByCardId.SkinId;
		string text = "voice_desc_" + cardByCardId.SkinId;
		if (!string.IsNullOrEmpty(target))
		{
			text = text + "_" + target;
		}
		if (readOnlyDictionary.ContainsKey(key))
		{
			if (string.IsNullOrEmpty(readOnlyDictionary.get_Item(key)))
			{
				dictionary2.set_Item("voice", (string)null);
			}
			else
			{
				dictionary2.set_Item("voice", readOnlyDictionary.get_Item(key));
			}
		}
		if (readOnlyDictionary.ContainsKey(text))
		{
			string empty = string.Empty;
			if (string.IsNullOrEmpty(readOnlyDictionary.get_Item(text)))
			{
				empty = readOnlyDictionary.get_Item("voice_desc_1");
			}
			else
			{
				string text2 = readOnlyDictionary.get_Item(text);
				string empty2 = string.Empty;
				empty2 = text2;
				IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicSpecialWordsConfig = LogicCache.DicSpecialWordsConfig;
				foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in dicSpecialWordsConfig)
				{
					string text3 = item.Value.get_Item("before");
					string newValue = item.Value.get_Item("after");
					if (text2.IndexOf(text3) != -1)
					{
						empty2 = text2.Replace(text3, newValue);
					}
				}
				empty = empty2;
			}
			dictionary2.set_Item("voice_desc", empty.Replace("#self", LocalPlayer.inst.model.nickname));
		}
		return dictionary2;
	}
}
