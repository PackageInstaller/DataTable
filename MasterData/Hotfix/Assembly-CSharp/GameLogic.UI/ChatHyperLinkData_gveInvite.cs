using System;

namespace GameLogic.UI;

public class ChatHyperLinkData_gveInvite : ChatHyperLinkDataBase
{
	private ChatHyperLinkData_gveInvite()
	{
	}

	public static string GetSendString(long in_roomId, int in_actId)
	{
		return string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Empty + 3, "|"), in_roomId.ToString()), "|"), in_actId.ToString()), "|"), DateTime.Now.ToString());
	}

	public static void GetRoomInviteFromString(string in_str, out long ot_roomId, out int ot_actId, out string ot_date)
	{
		ot_roomId = 0L;
		ot_actId = 0;
		ot_date = string.Empty;
		if (string.IsNullOrEmpty(in_str))
		{
			return;
		}
		string[] array = in_str.Split('|');
		if (array != null)
		{
			if (array.Length >= 2)
			{
				long.TryParse(array[1], out ot_roomId);
			}
			if (array.Length >= 3)
			{
				int.TryParse(array[2], out ot_actId);
			}
			if (array.Length >= 4)
			{
				ot_date = array[3];
			}
		}
	}
}
