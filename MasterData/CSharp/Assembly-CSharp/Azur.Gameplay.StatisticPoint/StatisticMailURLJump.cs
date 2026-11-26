using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticMailURLJump : IStatistic
{
	public int mail_id;

	public long mail_guid;

	public string mail_title;

	public string link;

	public string custom_data;

	public int MailId
	{
		set
		{
			mail_id = value;
		}
	}

	public long MailGuid
	{
		set
		{
			mail_guid = value;
		}
	}

	public string MailTitle
	{
		set
		{
			mail_title = value;
		}
	}

	public string Link
	{
		set
		{
			link = value;
		}
	}

	public string CustomData
	{
		set
		{
			custom_data = value;
		}
	}

	public void SetVarData(VarList vars)
	{
		mail_id = vars.GetInt(0);
		mail_guid = vars.GetLong(1);
		mail_title = vars.GetString(2);
		link = vars.GetString(3);
		custom_data = vars.GetString(4);
	}

	public void Clear()
	{
		mail_id = 0;
		mail_guid = 0L;
		mail_title = null;
		link = null;
		custom_data = null;
	}
}
