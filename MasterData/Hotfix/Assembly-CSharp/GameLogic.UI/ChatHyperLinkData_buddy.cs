using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.UI;

public class ChatHyperLinkData_buddy : ChatHyperLinkDataBase
{
	private ChatHyperLinkData_buddy()
	{
	}

	public static string GetSendString(Buddy in_buddy, int in_level, int in_awaken, int in_attack, int in_life, int in_modelId, int in_cvAll, int in_cvNow)
	{
		string text = string.Empty;
		if (in_buddy != null)
		{
			text += 1;
			text += "|";
			text += in_buddy.ID;
			text += "|";
			text += in_level;
			text += "|";
			text += in_awaken;
			text += "|";
			text += in_attack;
			text += "|";
			text += in_life;
			text += "|";
			text += in_modelId;
			text += "|";
			text += in_cvAll;
			text += "|";
			text += in_cvNow;
		}
		return text;
	}

	public static void GetBuddyInfoFromString(string in_str, out int out_buddyId, out int out_lv, out int out_awaken, out int out_attack, out int out_life, out int out_modelId, out int out_cvAll, out int out_cvNow)
	{
		out_buddyId = -1;
		out_lv = 1;
		out_awaken = 1;
		out_attack = 1;
		out_life = 1;
		out_modelId = 0;
		out_cvAll = 0;
		out_cvNow = 0;
		if (!string.IsNullOrEmpty(in_str))
		{
			List<int> list = in_str.ParseIntFromStr_noCache();
			if (list.Count == 9)
			{
				out_buddyId = list.get_Item(1);
				out_lv = list.get_Item(2);
				out_awaken = list.get_Item(3);
				out_attack = list.get_Item(4);
				out_life = list.get_Item(5);
				out_modelId = list.get_Item(6);
				out_cvAll = list.get_Item(7);
				out_cvNow = list.get_Item(8);
			}
		}
	}
}
