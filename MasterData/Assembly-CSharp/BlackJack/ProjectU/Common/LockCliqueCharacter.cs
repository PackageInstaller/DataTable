using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class LockCliqueCharacter
{
	[CompilerGenerated]
	private int _0024vDA;

	[CompilerGenerated]
	private ConfigDataCliqueCharacter _0024VDA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024vDA;
		}
		[CompilerGenerated]
		set
		{
			_0024vDA = value;
		}
	}

	public ConfigDataCliqueCharacter Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024VDA;
		}
		[CompilerGenerated]
		set
		{
			_0024VDA = value;
		}
	}

	public LockCliqueCharacter(int _1, ConfigDataCliqueCharacter _1)
	{
		Id = _1;
		Conf = _1;
	}
}
