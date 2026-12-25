using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameAidBattleInfo
{
	[CompilerGenerated]
	private string _0024iBA;

	[CompilerGenerated]
	private CharInstanceInfo _0024IBA;

	[CompilerGenerated]
	private bool _0024jBA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024iBA;
		}
		[CompilerGenerated]
		set
		{
			_0024iBA = value;
		}
	}

	public CharInstanceInfo CharInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024IBA;
		}
		[CompilerGenerated]
		set
		{
			_0024IBA = value;
		}
	}

	public bool IsConfirm
	{
		[CompilerGenerated]
		get
		{
			return _0024jBA;
		}
		[CompilerGenerated]
		set
		{
			_0024jBA = value;
		}
	}

	public static bool _0024ggb(string p1, out string p2, out int p3)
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

	public string _0024Ggb()
	{
		return $"{UserId}_{_0024hgb()}";
	}

	public int _0024hgb()
	{
		return CharInfo.m_charId;
	}
}
