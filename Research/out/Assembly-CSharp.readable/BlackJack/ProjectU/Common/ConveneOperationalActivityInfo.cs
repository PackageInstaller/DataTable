using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class ConveneOperationalActivityInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private int _0024HLA;

	[CompilerGenerated]
	private int _0024iLA;

	public int ReceiveRewardIndexes
	{
		[CompilerGenerated]
		get
		{
			return _0024HLA;
		}
		[CompilerGenerated]
		set
		{
			_0024HLA = value;
		}
	}

	public int PlayerContribution
	{
		[CompilerGenerated]
		get
		{
			return _0024iLA;
		}
		[CompilerGenerated]
		set
		{
			_0024iLA = value;
		}
	}
}
