using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameAssistUserInfo
{
	[CompilerGenerated]
	private BotGameDisplayInfo _0024KbA;

	[CompilerGenerated]
	private int _0024lbA;

	[CompilerGenerated]
	private UserSummary _0024LbA;

	public BotGameDisplayInfo DisplayInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024KbA;
		}
		[CompilerGenerated]
		set
		{
			_0024KbA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024lbA;
		}
		[CompilerGenerated]
		set
		{
			_0024lbA = value;
		}
	}

	public UserSummary UserInfoRT
	{
		[CompilerGenerated]
		get
		{
			return _0024LbA;
		}
		[CompilerGenerated]
		set
		{
			_0024LbA = value;
		}
	}

	public string _0024Wfb()
	{
		if (DisplayInfo != null)
		{
			return DisplayInfo.UserId;
		}
		return "";
	}
}
