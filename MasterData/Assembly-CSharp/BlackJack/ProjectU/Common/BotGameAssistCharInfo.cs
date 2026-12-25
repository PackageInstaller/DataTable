using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameAssistCharInfo
{
	[CompilerGenerated]
	private string _0024hBA;

	[CompilerGenerated]
	private CharInstanceInfo _0024HBA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024hBA;
		}
		[CompilerGenerated]
		set
		{
			_0024hBA = value;
		}
	}

	public CharInstanceInfo CharInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024HBA;
		}
		[CompilerGenerated]
		set
		{
			_0024HBA = value;
		}
	}

	public static bool _0024Egb(string p1, out string p2, out int p3)
	{
		p2 = "";
		p3 = 0;
		if (string.IsNullOrEmpty(p1))
		{
			return false;
		}
		string[] array = p1.Split('_');
		if (array.Length != 2)
		{
			return false;
		}
		p2 = array[0];
		if (string.IsNullOrEmpty(p2))
		{
			return false;
		}
		if (!int.TryParse(array[1], out p3) || p3 <= 0)
		{
			return false;
		}
		return true;
	}

	public string _0024fgb()
	{
		return $"{UserId}_{_0024Fgb()}";
	}

	public int _0024Fgb()
	{
		return CharInfo.m_charId;
	}
}
