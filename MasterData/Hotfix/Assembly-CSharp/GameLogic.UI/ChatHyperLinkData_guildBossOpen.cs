namespace GameLogic.UI;

public class ChatHyperLinkData_guildBossOpen : ChatHyperLinkDataBase
{
	private ChatHyperLinkData_guildBossOpen()
	{
	}

	public static string GetSendString(int in_bossId)
	{
		return string.Concat(string.Concat(string.Empty + 4, "|"), in_bossId.ToString());
	}

	public static void GetGuildBossIdFromString(string in_str, out int out_bossId)
	{
		out_bossId = -1;
		if (!string.IsNullOrEmpty(in_str))
		{
			string[] array = in_str.Split('|');
			if (array != null && array.Length >= 2)
			{
				int.TryParse(array[1], out out_bossId);
			}
		}
	}
}
