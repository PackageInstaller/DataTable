using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BusinessCard
{
	[CompilerGenerated]
	private UserSummary _0024BBA;

	[CompilerGenerated]
	private PlayerBusinessCardInfo _0024cBA;

	public UserSummary Summary
	{
		[CompilerGenerated]
		get
		{
			return _0024BBA;
		}
		[CompilerGenerated]
		set
		{
			_0024BBA = value;
		}
	}

	public PlayerBusinessCardInfo CardInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024cBA;
		}
		[CompilerGenerated]
		set
		{
			_0024cBA = value;
		}
	}
}
