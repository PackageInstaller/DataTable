using System.Collections.Generic;
using GameLogic.Helper;

namespace GameLogic.UI;

public abstract class ChatHyperLinkDataBase
{
	public static string HYPER_LINK_FLAG_BEGIN = "[#";

	public static string HYPER_LINK_FLAG_END = "]";

	public static EnumHyperLinkType GetType(string in_str)
	{
		if (!string.IsNullOrEmpty(in_str))
		{
			List<int> list = in_str.ParseIntFromStr_noCache();
			if (list.Count > 0)
			{
				switch (list.get_Item(0))
				{
				case 0:
					return EnumHyperLinkType.ShareItem;
				case 1:
					return EnumHyperLinkType.ShareBuddy;
				case 2:
					return EnumHyperLinkType.GuildInvite;
				case 3:
					return EnumHyperLinkType.GveInvite;
				case 4:
					return EnumHyperLinkType.GuildBossOpen;
				}
			}
		}
		return EnumHyperLinkType.END;
	}
}
