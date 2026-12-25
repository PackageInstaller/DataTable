using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class EmbedMissionInfoForClient
{
	[CompilerGenerated]
	private int _0024rlA;

	[CompilerGenerated]
	private int _0024RlA;

	[CompilerGenerated]
	private OperationalActivityMissionStatus _0024slA;

	public int Progress
	{
		[CompilerGenerated]
		get
		{
			return _0024rlA;
		}
		[CompilerGenerated]
		set
		{
			_0024rlA = value;
		}
	}

	public int MaxProgress
	{
		[CompilerGenerated]
		get
		{
			return _0024RlA;
		}
		[CompilerGenerated]
		set
		{
			_0024RlA = value;
		}
	}

	public OperationalActivityMissionStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024slA;
		}
		[CompilerGenerated]
		set
		{
			_0024slA = value;
		}
	}
}
