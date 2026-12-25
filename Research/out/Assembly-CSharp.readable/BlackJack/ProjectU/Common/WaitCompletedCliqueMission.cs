using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class WaitCompletedCliqueMission
{
	[CompilerGenerated]
	private int _0024peA;

	[CompilerGenerated]
	private ConfigDataCliqueMission _0024PeA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024peA;
		}
		[CompilerGenerated]
		set
		{
			_0024peA = value;
		}
	}

	public ConfigDataCliqueMission Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024PeA;
		}
		[CompilerGenerated]
		set
		{
			_0024PeA = value;
		}
	}

	public WaitCompletedCliqueMission(int p1, ConfigDataCliqueMission p2)
	{
		Id = p1;
		Conf = p2;
	}
}
