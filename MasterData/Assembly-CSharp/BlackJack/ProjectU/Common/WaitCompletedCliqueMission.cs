using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class WaitCompletedCliqueMission
{
	[CompilerGenerated]
	private int _0024xDA;

	[CompilerGenerated]
	private ConfigDataCliqueMission _0024XDA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024xDA;
		}
		[CompilerGenerated]
		set
		{
			_0024xDA = value;
		}
	}

	public ConfigDataCliqueMission Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024XDA;
		}
		[CompilerGenerated]
		set
		{
			_0024XDA = value;
		}
	}

	public WaitCompletedCliqueMission(int _1, ConfigDataCliqueMission _1)
	{
		Id = _1;
		Conf = _1;
	}
}
