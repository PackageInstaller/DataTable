using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameAssistUserInfo
{
	[CompilerGenerated]
	private BotGameDisplayInfo _0024FBA;

	[CompilerGenerated]
	private int _0024gBA;

	[CompilerGenerated]
	private UserSummary _0024GBA;

	public BotGameDisplayInfo DisplayInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024FBA;
		}
		[CompilerGenerated]
		set
		{
			_0024FBA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024gBA;
		}
		[CompilerGenerated]
		set
		{
			_0024gBA = value;
		}
	}

	public UserSummary UserInfoRT
	{
		[CompilerGenerated]
		get
		{
			return _0024GBA;
		}
		[CompilerGenerated]
		set
		{
			_0024GBA = value;
		}
	}

	public string _0024egb()
	{
		if (DisplayInfo != null)
		{
			return DisplayInfo.UserId;
		}
		return "";
	}
}
