using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BusinessCard
{
	[CompilerGenerated]
	private UserSummary _0024TBA;

	[CompilerGenerated]
	private PlayerBusinessCardInfo _0024uBA;

	public UserSummary Summary
	{
		[CompilerGenerated]
		get
		{
			return _0024TBA;
		}
		[CompilerGenerated]
		set
		{
			_0024TBA = value;
		}
	}

	public PlayerBusinessCardInfo CardInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024uBA;
		}
		[CompilerGenerated]
		set
		{
			_0024uBA = value;
		}
	}
}
