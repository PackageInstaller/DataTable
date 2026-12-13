using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameAssistCharInfo
{
	[CompilerGenerated]
	private string _0024pbA;

	[CompilerGenerated]
	private CharInstanceInfo _0024PbA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024pbA;
		}
		[CompilerGenerated]
		set
		{
			_0024pbA = value;
		}
	}

	public CharInstanceInfo CharInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024PbA;
		}
		[CompilerGenerated]
		set
		{
			_0024PbA = value;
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
