using GameLogic.Helper;
using HttpProto;

namespace GameLogic.UI;

public class ChatHyperLinkData_item : ChatHyperLinkDataBase
{
	private ChatHyperLinkData_item()
	{
	}

	public static string GetSendString(ProtoData_Item in_item)
	{
		string text = string.Empty;
		if (in_item != null)
		{
			text += 0;
			text += "|";
			text += in_item.cItemId;
			text += "|";
			text += in_item.itemNum;
			text += "|";
			text += in_item.level;
			text += "|";
			text += in_item.curexp;
			text += "|";
		}
		return text;
	}

	public static ProtoData_Item GetItemFromString(string in_str)
	{
		if (!string.IsNullOrEmpty(in_str))
		{
			_ = in_str.ParseIntFromStr_noCache().Count;
			_ = 10;
		}
		return null;
	}
}
