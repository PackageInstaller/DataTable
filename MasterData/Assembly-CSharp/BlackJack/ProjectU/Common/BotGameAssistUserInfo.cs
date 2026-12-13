using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameAssistUserInfo
{
	[CompilerGenerated]
	private BotGameDisplayInfo _0024NbA;

	[CompilerGenerated]
	private int _0024obA;

	[CompilerGenerated]
	private UserSummary _0024ObA;

	public BotGameDisplayInfo DisplayInfo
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

	public int Rank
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

	public UserSummary UserInfoRT
	{
		[CompilerGenerated]
		get
		{
			return _0024ObA;
		}
		[CompilerGenerated]
		set
		{
			_0024ObA = value;
		}
	}

	public string _0024yfb()
	{
		if (DisplayInfo != null)
		{
			return DisplayInfo.UserId;
		}
		return "";
	}
}
