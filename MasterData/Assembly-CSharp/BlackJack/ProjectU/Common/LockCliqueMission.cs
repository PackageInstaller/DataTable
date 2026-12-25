using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class LockCliqueMission
{
	[CompilerGenerated]
	private int _0024oeA;

	[CompilerGenerated]
	private ConfigDataCliqueMission _0024OeA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024oeA;
		}
		[CompilerGenerated]
		set
		{
			_0024oeA = value;
		}
	}

	public ConfigDataCliqueMission Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024OeA;
		}
		[CompilerGenerated]
		set
		{
			_0024OeA = value;
		}
	}

	public LockCliqueMission(int p1, ConfigDataCliqueMission p2)
	{
		Id = p1;
		Conf = p2;
	}
}
