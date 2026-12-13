using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class LockCliqueMission
{
	[CompilerGenerated]
	private int _0024tDA;

	[CompilerGenerated]
	private ConfigDataCliqueMission _0024TDA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024tDA;
		}
		[CompilerGenerated]
		set
		{
			_0024tDA = value;
		}
	}

	public ConfigDataCliqueMission Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024TDA;
		}
		[CompilerGenerated]
		set
		{
			_0024TDA = value;
		}
	}

	public LockCliqueMission(int _1, ConfigDataCliqueMission _1)
	{
		Id = _1;
		Conf = _1;
	}
}
