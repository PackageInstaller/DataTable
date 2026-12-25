using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class LockCliqueCharacter
{
	[CompilerGenerated]
	private int _0024neA;

	[CompilerGenerated]
	private ConfigDataCliqueCharacter _0024NeA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024neA;
		}
		[CompilerGenerated]
		set
		{
			_0024neA = value;
		}
	}

	public ConfigDataCliqueCharacter Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024NeA;
		}
		[CompilerGenerated]
		set
		{
			_0024NeA = value;
		}
	}

	public LockCliqueCharacter(int p1, ConfigDataCliqueCharacter p2)
	{
		Id = p1;
		Conf = p2;
	}
}
