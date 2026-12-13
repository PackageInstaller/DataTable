using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class LockCliqueMission
{
	[CompilerGenerated]
	private int _0024wDA;

	[CompilerGenerated]
	private ConfigDataCliqueMission _0024WDA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024wDA;
		}
		[CompilerGenerated]
		set
		{
			_0024wDA = value;
		}
	}

	public ConfigDataCliqueMission Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024WDA;
		}
		[CompilerGenerated]
		set
		{
			_0024WDA = value;
		}
	}

	public LockCliqueMission(int _1, ConfigDataCliqueMission _1)
	{
		Id = _1;
		Conf = _1;
	}
}
