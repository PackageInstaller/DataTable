using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class EmbedMissionInfoForClient
{
	[CompilerGenerated]
	private int _0024NkA;

	[CompilerGenerated]
	private int _0024okA;

	[CompilerGenerated]
	private OperationalActivityMissionStatus _0024OkA;

	public int Progress
	{
		[CompilerGenerated]
		get
		{
			return _0024NkA;
		}
		[CompilerGenerated]
		set
		{
			_0024NkA = value;
		}
	}

	public int MaxProgress
	{
		[CompilerGenerated]
		get
		{
			return _0024okA;
		}
		[CompilerGenerated]
		set
		{
			_0024okA = value;
		}
	}

	public OperationalActivityMissionStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024OkA;
		}
		[CompilerGenerated]
		set
		{
			_0024OkA = value;
		}
	}
}
