using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticResourceDownload : IStatistic
{
	public string client_version;

	public int client_network;

	public string package_id;

	public string package;

	public int progress;

	public double download_speed;

	public int duration;

	public int download_type;

	public string download_ui;

	public string ClientVersion
	{
		set
		{
			client_version = value;
		}
	}

	public int Network
	{
		set
		{
			client_network = value;
		}
	}

	public string PackageId
	{
		set
		{
			package_id = value;
		}
	}

	public string Package
	{
		set
		{
			package = value;
		}
	}

	public int Progress
	{
		set
		{
			progress = value;
		}
	}

	public double DownloadSpeed
	{
		set
		{
			download_speed = value;
		}
	}

	public int Duration
	{
		set
		{
			duration = value;
		}
	}

	public int DownloadType
	{
		set
		{
			download_type = value;
		}
	}

	public string DownloadUI
	{
		set
		{
			download_ui = value;
		}
	}

	public void SetVarData(VarList vars)
	{
		client_version = vars.GetString(0);
		client_network = vars.GetInt(1);
		package_id = vars.GetString(2);
		package = vars.GetString(3);
		progress = vars.GetInt(4);
		download_speed = vars.GetDouble(5);
		duration = vars.GetInt(6);
		download_type = vars.GetInt(7);
		download_ui = vars.GetString(8);
	}

	public void Clear()
	{
		client_version = null;
		client_network = 0;
		package_id = null;
		package = null;
		progress = 0;
		download_speed = 0.0;
		duration = 0;
		download_type = 0;
		download_ui = null;
	}
}
