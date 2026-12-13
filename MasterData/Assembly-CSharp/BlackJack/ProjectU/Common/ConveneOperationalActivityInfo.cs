using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class ConveneOperationalActivityInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private int _0024OlA;

	[CompilerGenerated]
	private int _0024plA;

	public int ReceiveRewardIndexes
	{
		[CompilerGenerated]
		get
		{
			return _0024OlA;
		}
		[CompilerGenerated]
		set
		{
			_0024OlA = value;
		}
	}

	public int PlayerContribution
	{
		[CompilerGenerated]
		get
		{
			return _0024plA;
		}
		[CompilerGenerated]
		set
		{
			_0024plA = value;
		}
	}
}
