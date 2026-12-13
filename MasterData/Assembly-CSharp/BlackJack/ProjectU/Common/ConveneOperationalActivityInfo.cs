using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class ConveneOperationalActivityInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private int _0024eKA;

	[CompilerGenerated]
	private int _0024EKA;

	public int ReceiveRewardIndexes
	{
		[CompilerGenerated]
		get
		{
			return _0024eKA;
		}
		[CompilerGenerated]
		set
		{
			_0024eKA = value;
		}
	}

	public int PlayerContribution
	{
		[CompilerGenerated]
		get
		{
			return _0024EKA;
		}
		[CompilerGenerated]
		set
		{
			_0024EKA = value;
		}
	}
}
