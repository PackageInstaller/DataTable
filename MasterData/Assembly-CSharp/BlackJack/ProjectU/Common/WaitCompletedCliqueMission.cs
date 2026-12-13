using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class WaitCompletedCliqueMission
{
	[CompilerGenerated]
	private int _0024uDA;

	[CompilerGenerated]
	private ConfigDataCliqueMission _0024UDA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024uDA;
		}
		[CompilerGenerated]
		set
		{
			_0024uDA = value;
		}
	}

	public ConfigDataCliqueMission Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024UDA;
		}
		[CompilerGenerated]
		set
		{
			_0024UDA = value;
		}
	}

	public WaitCompletedCliqueMission(int _1, ConfigDataCliqueMission _1)
	{
		Id = _1;
		Conf = _1;
	}
}
