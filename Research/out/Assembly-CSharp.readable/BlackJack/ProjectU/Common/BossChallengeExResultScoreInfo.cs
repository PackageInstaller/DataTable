using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class BossChallengeExResultScoreInfo
{
	[CompilerGenerated]
	private int _0024JAA;

	[CompilerGenerated]
	private int _0024kAA;

	[JsonIgnore]
	public int Score => (Difficulty << 16) | (65535 - (ushort)RoundCount);

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024JAA;
		}
		[CompilerGenerated]
		set
		{
			_0024JAA = value;
		}
	}

	public int RoundCount
	{
		[CompilerGenerated]
		get
		{
			return _0024kAA;
		}
		[CompilerGenerated]
		set
		{
			_0024kAA = value;
		}
	}

	public static BossChallengeExResultScoreInfo _0024qFb(int p1)
	{
		return new BossChallengeExResultScoreInfo
		{
			Difficulty = p1 >> 16,
			RoundCount = ((65535 - p1) & 0xFFFF)
		};
	}
}
