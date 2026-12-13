using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class LockCliqueCharacter
{
	[CompilerGenerated]
	private int _0024sDA;

	[CompilerGenerated]
	private ConfigDataCliqueCharacter _0024SDA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024sDA;
		}
		[CompilerGenerated]
		set
		{
			_0024sDA = value;
		}
	}

	public ConfigDataCliqueCharacter Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024SDA;
		}
		[CompilerGenerated]
		set
		{
			_0024SDA = value;
		}
	}

	public LockCliqueCharacter(int _1, ConfigDataCliqueCharacter _1)
	{
		Id = _1;
		Conf = _1;
	}
}
