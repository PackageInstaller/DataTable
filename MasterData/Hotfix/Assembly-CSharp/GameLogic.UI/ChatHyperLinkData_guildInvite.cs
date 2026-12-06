namespace GameLogic.UI;

public class ChatHyperLinkData_guildInvite : ChatHyperLinkDataBase
{
	private ChatHyperLinkData_guildInvite()
	{
	}

	public static string GetSendString(int in_guildId, string in_guildName, int in_guildLvl)
	{
		return string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Empty + 2, "|"), in_guildId.ToString()), "|"), in_guildName), "|"), in_guildLvl.ToString());
	}

	public static void GetGuildInviteFromString(string in_str, out int out_guildId, out string out_guildName, out int out_guildLvl)
	{
		out_guildId = -1;
		out_guildName = string.Empty;
		out_guildLvl = 0;
		if (string.IsNullOrEmpty(in_str))
		{
			return;
		}
		string[] array = in_str.Split('|');
		if (array != null)
		{
			if (array.Length >= 2)
			{
				int.TryParse(array[1], out out_guildId);
			}
			if (array.Length >= 3)
			{
				out_guildName = array[2];
			}
			if (array.Length >= 4)
			{
				int.TryParse(array[3], out out_guildLvl);
			}
		}
	}
}
