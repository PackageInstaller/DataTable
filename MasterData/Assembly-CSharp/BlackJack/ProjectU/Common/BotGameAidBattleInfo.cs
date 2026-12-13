using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameAidBattleInfo
{
	[CompilerGenerated]
	private string _0024qbA;

	[CompilerGenerated]
	private CharInstanceInfo _0024QbA;

	[CompilerGenerated]
	private bool _0024rbA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024qbA;
		}
		[CompilerGenerated]
		set
		{
			_0024qbA = value;
		}
	}

	public CharInstanceInfo CharInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024QbA;
		}
		[CompilerGenerated]
		set
		{
			_0024QbA = value;
		}
	}

	public bool IsConfirm
	{
		[CompilerGenerated]
		get
		{
			return _0024rbA;
		}
		[CompilerGenerated]
		set
		{
			_0024rbA = value;
		}
	}

	public static bool _0024aFb(string _1, out string _1, out int _1)
	{
		_1 = "";
		_1 = 0;
		if (string.IsNullOrEmpty(_1))
		{
			return false;
		}
		string[] array = _1.Split('_');
		if (array.Length != 2)
		{
			return false;
		}
		_1 = array[0];
		if (string.IsNullOrEmpty(_1))
		{
			return false;
		}
		if (!int.TryParse(array[1], out _1) || _1 <= 0)
		{
			return false;
		}
		return true;
	}

	public string _0024AFb()
	{
		return $"{UserId}_{_0024bFb()}";
	}

	public int _0024bFb()
	{
		return CharInfo.m_charId;
	}
}
