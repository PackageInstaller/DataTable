using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SixXuanXuLevelRecordInfo
{
	[CompilerGenerated]
	private int _0024nRA;

	[CompilerGenerated]
	private bool _0024NRA;

	[CompilerGenerated]
	private SixXuanXuChallengeRecordInfo _0024oRA;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024nRA;
		}
		[CompilerGenerated]
		set
		{
			_0024nRA = value;
		}
	}

	public bool Completed
	{
		[CompilerGenerated]
		get
		{
			return _0024NRA;
		}
		[CompilerGenerated]
		set
		{
			_0024NRA = value;
		}
	}

	public SixXuanXuChallengeRecordInfo ChallengeRecord
	{
		[CompilerGenerated]
		get
		{
			return _0024oRA;
		}
		[CompilerGenerated]
		set
		{
			_0024oRA = value;
		}
	}
}
