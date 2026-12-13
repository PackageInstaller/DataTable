using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class EmbedMissionInfoForClient
{
	[CompilerGenerated]
	private int _0024yKA;

	[CompilerGenerated]
	private int _0024YKA;

	[CompilerGenerated]
	private OperationalActivityMissionStatus _0024zKA;

	public int Progress
	{
		[CompilerGenerated]
		get
		{
			return _0024yKA;
		}
		[CompilerGenerated]
		set
		{
			_0024yKA = value;
		}
	}

	public int MaxProgress
	{
		[CompilerGenerated]
		get
		{
			return _0024YKA;
		}
		[CompilerGenerated]
		set
		{
			_0024YKA = value;
		}
	}

	public OperationalActivityMissionStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024zKA;
		}
		[CompilerGenerated]
		set
		{
			_0024zKA = value;
		}
	}
}
