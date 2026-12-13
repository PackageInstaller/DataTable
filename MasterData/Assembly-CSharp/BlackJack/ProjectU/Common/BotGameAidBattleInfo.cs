using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameAidBattleInfo
{
	[CompilerGenerated]
	private string _0024nbA;

	[CompilerGenerated]
	private CharInstanceInfo _0024NbA;

	[CompilerGenerated]
	private bool _0024obA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024nbA;
		}
		[CompilerGenerated]
		set
		{
			_0024nbA = value;
		}
	}

	public CharInstanceInfo CharInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024NbA;
		}
		[CompilerGenerated]
		set
		{
			_0024NbA = value;
		}
	}

	public bool IsConfirm
	{
		[CompilerGenerated]
		get
		{
			return _0024obA;
		}
		[CompilerGenerated]
		set
		{
			_0024obA = value;
		}
	}

	public static bool _0024Yfb(string _1, out string _1, out int _1)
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

	public string _0024zfb()
	{
		return $"{UserId}_{_0024Zfb()}";
	}

	public int _0024Zfb()
	{
		return CharInfo.m_charId;
	}
}
